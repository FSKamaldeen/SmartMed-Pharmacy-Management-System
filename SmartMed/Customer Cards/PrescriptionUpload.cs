using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMed.Customer_Cards
{
    public partial class PrescriptionUpload : UserControl
    {
        private string connectionString;
        private List<OrderItemData> orderItems;
        private byte[] selectedImageBytes = null;
        private int currentUserId;

        public PrescriptionUpload(List<OrderItemData> items)
        {
            InitializeComponent();

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            var cs = ConfigurationManager.ConnectionStrings["DBConnectionString"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
            {
                MessageBox.Show("Missing 'DBConnectionString' in App.config", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Enabled = false;
                return;
            }
            connectionString = cs.ConnectionString;
            this.orderItems = items;
            this.currentUserId = SessionManager.CurrentUserId;

            LoadProductList();
        }

        #region Load Product List
        private void LoadProductList()
        {
            try
            {
                if (orderItems == null || orderItems.Count == 0)
                    return;

                string productList = "";
                foreach (var item in orderItems)
                {
                    productList += $"- {item.ProductName} x {item.Quantity}\n";
                }
                product_list_lbl.Text = productList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        private void browse_btn_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select Prescription Image";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All Files|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        image_picbox.Image = Image.FromFile(openFileDialog.FileName);
                        image_picbox.SizeMode = PictureBoxSizeMode.Zoom;
                        selectedImageBytes = ImageToByteArray(image_picbox.Image);
                        upload_status_lbl.Text = "Image loaded. Ready to upload.";
                        upload_status_lbl.ForeColor = Color.Green;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        #region Upload Prescription
        private void upload_btn_Click(object sender, EventArgs e)
        {
            if (selectedImageBytes == null || selectedImageBytes.Length == 0)
            {
                MessageBox.Show("Please select a prescription image to upload.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int customerId = GetCustomerId();

                if (customerId == 0)
                {
                    MessageBox.Show("Unable to identify your customer account.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Save prescription image to file
                string fileName = $"prescription_{customerId}_{DateTime.Now.Ticks}.png";
                string filePath = Path.Combine(Application.StartupPath, "Prescriptions", fileName);

                string directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                File.WriteAllBytes(filePath, selectedImageBytes);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            int existingOrderId = 0;
                            int attemptCount = 0;

                            string getOrderQuery = @"
                                SELECT TOP 1 order_id, ISNULL(prescription_attempt, 0) AS attempt
                                FROM [Order] 
                                WHERE customer_id = @customerId 
                                AND order_status IN ('awaiting_prescription', 'under_review')
                                AND prescription_id IS NULL
                                ORDER BY order_date DESC";

                            using (SqlCommand cmd = new SqlCommand(getOrderQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@customerId", customerId);
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        existingOrderId = Convert.ToInt32(reader["order_id"]);
                                        attemptCount = Convert.ToInt32(reader["attempt"]);
                                    }
                                }
                            }

                            // If no existing order, create a new one
                            if (existingOrderId == 0)
                            {
                                if (orderItems == null || orderItems.Count == 0)
                                {
                                    MessageBox.Show("No products found for this prescription request.", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    transaction.Rollback();
                                    return;
                                }

                                // Get product details from the productIds list
                                decimal totalAmount = 0;
                                foreach (var item in orderItems)
                                {
                                    totalAmount += item.UnitPrice * item.Quantity;
                                }

                                string insertOrderQuery = @"
                                    INSERT INTO [Order] 
                                    (customer_id, order_date, total_amount, order_status, payment_status, prescription_attempt) 
                                    VALUES 
                                    (@customerId, GETDATE(), @totalAmount, 'awaiting_prescription', 'unpaid', 0);
                                    SELECT SCOPE_IDENTITY();";

                                using (SqlCommand cmd = new SqlCommand(insertOrderQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@customerId", customerId);
                                    cmd.Parameters.AddWithValue("@totalAmount", totalAmount);
                                    existingOrderId = Convert.ToInt32(cmd.ExecuteScalar());
                                    attemptCount = 0;
                                }

                                // Insert order items
                                foreach (var item in orderItems)
                                {
                                    string insertOrderItemQuery = @"
                                        INSERT INTO OrderItem 
                                        (order_id, product_id, quantity, price_at_time, discount_applied) 
                                        VALUES 
                                        (@orderId, @productId, @quantity, @priceAtTime, @discountApplied)";

                                    using (SqlCommand cmd = new SqlCommand(insertOrderItemQuery, conn, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@orderId", existingOrderId);
                                        cmd.Parameters.AddWithValue("@productId", item.ProductId);
                                        cmd.Parameters.AddWithValue("@quantity", item.Quantity);
                                        cmd.Parameters.AddWithValue("@priceAtTime", item.UnitPrice);
                                        cmd.Parameters.AddWithValue("@discountApplied", item.DiscountApplied);
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }
                            else
                            {
                                // Existing order found - check attempt count
                                if (attemptCount >= 3)
                                {
                                    MessageBox.Show("You have reached the maximum number of prescription upload attempts (3).\n\n" +
                                        "Your order has been cancelled.\n" +
                                        "If you think this is an error, please contact support.",
                                        "Max Attempts Reached",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);

                                    // Update order status to cancelled
                                    string cancelOrderQuery = @"
                                        UPDATE [Order] 
                                        SET order_status = 'cancelled', 
                                            cancelled_at = GETDATE(), 
                                            cancelled_by = 'system' 
                                        WHERE order_id = @orderId";

                                    using (SqlCommand cmd = new SqlCommand(cancelOrderQuery, conn, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@orderId", existingOrderId);
                                        cmd.ExecuteNonQuery();
                                    }

                                    transaction.Commit();
                                    ClosePrescriptionUpload();
                                    return;
                                }

                                // Increment attempt count
                                attemptCount += 1;
                            }

                            // Insert the prescription
                            string insertPrescriptionQuery = @"
                                INSERT INTO Prescription 
                                (customer_id, file_path, status, uploaded_at) 
                                VALUES 
                                (@customerId, @filePath, 'uploaded', GETDATE());
                                SELECT SCOPE_IDENTITY();";

                            int prescriptionId = 0;
                            using (SqlCommand cmd = new SqlCommand(insertPrescriptionQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@customerId", customerId);
                                cmd.Parameters.AddWithValue("@filePath", filePath);
                                prescriptionId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // Update order with prescription ID and attempt count
                            string updateOrderQuery = @"
                                UPDATE [Order] 
                                SET 
                                    prescription_id = @prescriptionId,
                                    prescription_attempt = @attemptCount,
                                    order_status = 'under_review'
                                WHERE order_id = @orderId";

                            using (SqlCommand cmd = new SqlCommand(updateOrderQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@prescriptionId", prescriptionId);
                                cmd.Parameters.AddWithValue("@attemptCount", attemptCount);
                                cmd.Parameters.AddWithValue("@orderId", existingOrderId);
                                cmd.ExecuteNonQuery();
                            }

                            // Send notification to pharmacists
                            string getPharmacistsQuery = "SELECT user_id FROM [Users] WHERE role = 'pharmacist' AND is_active = 1";
                            List<int> pharmacistIds = new List<int>();
                            using (SqlCommand cmd = new SqlCommand(getPharmacistsQuery, conn, transaction))
                            {
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        pharmacistIds.Add(Convert.ToInt32(reader["user_id"]));
                                    }
                                }
                            }

                            string insertNotification = @"
                                INSERT INTO Notification 
                                (sender_id, receiver_id, type, title, message, reference_id, reference_type, is_read, created_at) 
                                VALUES 
                                (@senderId, @receiverId, @type, @title, @message, @referenceId, @referenceType, 0, GETDATE())";

                            foreach (int pharmacistId in pharmacistIds)
                            {
                                using (SqlCommand cmd = new SqlCommand(insertNotification, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@senderId", currentUserId);
                                    cmd.Parameters.AddWithValue("@receiverId", pharmacistId);
                                    cmd.Parameters.AddWithValue("@type", "prescription_review");
                                    cmd.Parameters.AddWithValue("@title", "Prescription Review");
                                    cmd.Parameters.AddWithValue("@message", $"A customer has uploaded a prescription.\n\nAttempt {attemptCount} of 3.\nOrder ID: #{existingOrderId}");
                                    cmd.Parameters.AddWithValue("@referenceId", prescriptionId);
                                    cmd.Parameters.AddWithValue("@referenceType", "Prescription");
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();

                            string successMessage = $"Prescription uploaded successfully!\n\n" +
                                $"Attempt {attemptCount} of 3.\n" +
                                $"A pharmacist will review your prescription shortly.";

                            MessageBox.Show(successMessage, "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ClearParentOrderPanel();
                            ClosePrescriptionUpload();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error uploading prescription: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetCustomerId()
        {
            try
            {
                string query = "SELECT customer_id FROM Customer WHERE user_id = @userId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", currentUserId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting customer ID: {ex.Message}");
            }
            return 0;
        }

        private byte[] ImageToByteArray(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void ClearParentOrderPanel()
        {
            if (this.Parent != null)
            {
                try
                {
                    Control parent = this.Parent;
                    while (parent != null)
                    {
                        if (parent is Customer_Panels.CustomerCart cart)
                        {
                            cart.ClearOrderPanelOnly();
                            break;
                        }
                        parent = parent.Parent;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error clearing parent order panel: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Parent is null!", "DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion

        private void close_btn_Click(object sender, EventArgs e)
        {
            ClosePrescriptionUpload();
        }

        private void ClosePrescriptionUpload()
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }
    }
}
