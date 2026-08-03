using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SmartMed.Customer_Cards
{
    public partial class CustomerMessage : UserControl
    {
        private string connectionString;
        private int notificationId;
        private string messageType;
        private int referenceId;
        private string referenceType;

        public CustomerMessage()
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

            this.Click += CustomerMessage_Click;
        }

        public void SetMessageData(int id, string title, string date, string type, int referenceId, string referenceType)
        {
            this.notificationId = id;
            this.messageType = type;
            this.referenceId = referenceId;
            this.referenceType = referenceType;

            msg_title.Text = title;
            msg_date.Text = date;

            // Set unread status (green indicator)
            read_status.BackColor = Color.FromArgb(34, 155, 145);
            read_status.ForeColor = Color.FromArgb(34, 155, 145);
        }

        public void MarkAsRead()
        {
            read_status.BackColor = Color.FromArgb(35, 105, 110);
            read_status.ForeColor = Color.FromArgb(35, 105, 110);
        }

        private void CustomerMessage_Click(object sender, EventArgs e)
        {
            MarkAsRead();
            MarkNotificationAsRead();

            // Handle based on message type
            switch (messageType.ToLower())
            {
                case "prescription_decoded":
                    HandlePrescriptionDecoded();
                    break;
                case "product_request_acknowledged":
                    HandleProductRequestAcknowledged();
                    break;
                case "prescription_rejected":
                    HandlePrescriptionRejected();
                    break;
                case "prescription_verified":
                    HandlePrescriptionVerified();
                    break;
                default:
                    MessageBox.Show("Message type not recognized.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private void MarkNotificationAsRead()
        {
            try
            {
                string query = "UPDATE Notification SET is_read = 1, read_at = GETDATE() WHERE notification_id = @id";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", notificationId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error marking notification as read: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Prescription Decoded
        private void HandlePrescriptionDecoded()
        {
            try
            {
                string query = @"
                    SELECT 
                        prescription_details,
                        first_name + ' ' + last_name AS pharmacist_name
                    FROM Prescription p
                    LEFT JOIN [Users] u ON p.pharmacist_id = u.user_id
                    WHERE p.prescription_id = @prescriptionId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@prescriptionId", referenceId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string details = reader["prescription_details"]?.ToString() ?? "No details provided";
                        string pharmacistName = reader["pharmacist_name"]?.ToString() ?? "Pharmacist";

                        string message = $"PRESCRIPTION DECODED\n";
                        message += $"━━━━━━━━━━━━━━━━━━━━━━━\n\n";
                        message += $"Pharmacist: {pharmacistName}\n\n";
                        message += $"Details:\n{details}";

                        MessageBox.Show(message, "Prescription Decoded",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading prescription details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Product Request Acknowledged
        private void HandleProductRequestAcknowledged()
        {
            try
            {
                string query = @"
                    SELECT 
                        product_name,
                        notes,
                        first_name + ' ' + last_name AS admin_name
                    FROM ProductRequest pr
                    LEFT JOIN [Users] u ON pr.acknowledged_by = u.user_id
                    WHERE pr.request_id = @requestId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@requestId", referenceId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string productName = reader["product_name"].ToString();
                        string notes = reader["notes"]?.ToString() ?? "No additional notes";
                        string adminName = reader["admin_name"]?.ToString() ?? "Admin";

                        string message = $"PRODUCT REQUEST ACKNOWLEDGED\n";
                        message += $"━━━━━━━━━━━━━━━━━━━━━━━\n\n";
                        message += $"Product: {productName}\n";
                        message += $"Acknowledged By: {adminName}\n\n";
                        message += $"Notes:\n{notes}";

                        MessageBox.Show(message, "Product Request Acknowledged",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading request details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Prescription Rejected
        private void HandlePrescriptionRejected()
        {
            try
            {
                int orderId = 0;
                string getOrderQuery = "SELECT order_id FROM [Order] WHERE prescription_id = @prescriptionId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(getOrderQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@prescriptionId", referenceId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        orderId = Convert.ToInt32(result);
                    }
                }

                string query = @"
                    SELECT 
                        ISNULL(p.rejection_reason, 'No reason provided') AS rejection_reason,
                        ISNULL(first_name + ' ' + last_name, 'Pharmacist') AS pharmacist_name,
                        ISNULL(o.prescription_attempt, 0) AS prescription_attempt
                    FROM Prescription p
                    LEFT JOIN [Users] u ON p.pharmacist_id = u.user_id
                    LEFT JOIN [Order] o ON p.prescription_id = o.prescription_id
                    WHERE p.prescription_id = @prescriptionId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@prescriptionId", referenceId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    int attemptCount = 0;
                    string pharmacistName = "";
                    string rejectionReason = "";

                    if (reader.Read())
                    {
                        rejectionReason = reader["rejection_reason"]?.ToString() ?? "No reason provided";
                        pharmacistName = reader["pharmacist_name"]?.ToString() ?? "Pharmacist";
                        attemptCount = Convert.ToInt32(reader["prescription_attempt"]);
                    }
                    reader.Close();

                    string message = $"PRESCRIPTION REJECTED\n";
                    message += $"━━━━━━━━━━━━━━━━━━━━━━━\n\n";
                    message += $"Pharmacist: {pharmacistName}\n";
                    message += $"Reason: {rejectionReason}\n\n";
                    message += $"Prescription upload attempt: {attemptCount} of 3\n\n";

                    // Check if can re-upload
                    if (attemptCount < 3)
                    {
                        message += "You can upload a new prescription.\n";
                        message += "Would you like to upload a new prescription now?";

                        DialogResult result = MessageBox.Show(message, "Prescription Rejected",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                        if (result == DialogResult.Yes)
                        {
                            // Redirect to prescription upload
                            OpenPrescriptionUpload(orderId);
                        }
                    }
                    else
                    {
                        message += "You have exceeded the maximum number of attempts (3).\n";
                        message += "Please contact support for assistance.";
                        MessageBox.Show(message, "Prescription Rejected - Max Attempts",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading rejection details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenPrescriptionUpload(int orderId)
        {
            try
            {
                // Get the order items from the order
                string query = @"
                    SELECT 
                        oi.product_id,
                        p.name AS product_name,
                        oi.quantity,
                        oi.price_at_time,
                        oi.discount_applied
                    FROM OrderItem oi
                    INNER JOIN Product p ON oi.product_id = p.product_id
                    WHERE oi.order_id = @orderId";

                List<OrderItemData> orderItems = new List<OrderItemData>();

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        orderItems.Add(new OrderItemData
                        {
                            ProductId = Convert.ToInt32(reader["product_id"]),
                            ProductName = reader["product_name"].ToString(),
                            Quantity = Convert.ToInt32(reader["quantity"]),
                            UnitPrice = Convert.ToDecimal(reader["price_at_time"]),
                            DiscountApplied = reader["discount_applied"] != DBNull.Value ? Convert.ToDecimal(reader["discount_applied"]) : 0,
                            TotalPrice = Convert.ToDecimal(reader["price_at_time"]) * Convert.ToInt32(reader["quantity"]),
                            PrescriptionRequired = true
                        });
                    }
                    reader.Close();
                }

                if (orderItems.Count == 0)
                {
                    MessageBox.Show("No products found for this order.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Find parent form
                Control parent = this.Parent;
                Form parentForm = null;
                while (parent != null)
                {
                    if (parent is Form form)
                    {
                        parentForm = form;
                        break;
                    }
                    parent = parent.Parent;
                }

                if (parentForm != null)
                {
                    PrescriptionUpload prescriptionUpload = new PrescriptionUpload(orderItems);
                    prescriptionUpload.Location = new Point(
                        (parentForm.ClientSize.Width - prescriptionUpload.Width) / 2,
                        (parentForm.ClientSize.Height - prescriptionUpload.Height) / 2
                    );
                    parentForm.Controls.Add(prescriptionUpload);
                    prescriptionUpload.BringToFront();
                    prescriptionUpload.Visible = true;
                    prescriptionUpload.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening prescription upload: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Prescription Verified
        private void HandlePrescriptionVerified()
        {
            try
            {
                string query = @"
                    SELECT 
                        o.order_id,
                        o.total_amount,
                        first_name + ' ' + last_name AS pharmacist_name
                    FROM Prescription p
                    INNER JOIN [Order] o ON p.prescription_id = o.prescription_id
                    LEFT JOIN [Users] u ON p.pharmacist_id = u.user_id
                    WHERE p.prescription_id = @prescriptionId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@prescriptionId", referenceId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    int orderId = 0;
                    decimal totalAmount = 0;
                    string pharmacistName = "";

                    if (reader.Read())
                    {
                        orderId = Convert.ToInt32(reader["order_id"]);
                        totalAmount = Convert.ToDecimal(reader["total_amount"]);
                        pharmacistName = reader["pharmacist_name"]?.ToString() ?? "Pharmacist";
                    }
                    reader.Close();

                    if (orderId == 0)
                    {
                        MessageBox.Show("Order not found for this prescription.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string message = $"Prescription Verified\n\n";
                    message += $"━━━━━━━━━━━━━━━━━━━━━━━\n\n";
                    message += $"Pharmacist: {pharmacistName}\n";
                    message += $"Order ID: {orderId}\n";
                    message += $"Total Amount: {totalAmount:C2}\n\n";
                    message += "Your prescription has been verified.\n";
                    message += "You can now proceed to payment.";

                    DialogResult result = MessageBox.Show(message, "Prescription Verified",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                    if (result == DialogResult.OK)
                    {
                        OpenPayment(orderId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading prescription details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenPayment(int orderId)
        {
            try
            {
                // Get order items
                List<OrderItemData> items = new List<OrderItemData>();
                decimal total = 0;

                string query = @"
                    SELECT 
                        oi.product_id,
                        p.name AS product_name,
                        oi.quantity,
                        oi.price_at_time AS price,
                        ISNULL(p.prescription_required, 0) AS prescription_required,
                        oi.discount_applied
                    FROM OrderItem oi
                    INNER JOIN Product p ON oi.product_id = p.product_id
                    WHERE oi.order_id = @orderId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        decimal price = Convert.ToDecimal(reader["price"]);
                        int quantity = Convert.ToInt32(reader["quantity"]);
                        decimal discount = 0;

                        if (reader["discount_applied"] != DBNull.Value)
                        {
                            discount = Convert.ToDecimal(reader["discount_applied"]);
                        }

                        int presRequired = Convert.ToInt32(reader["prescription_required"]);

                        items.Add(new OrderItemData
                        {
                            ProductId = Convert.ToInt32(reader["product_id"]),
                            ProductName = reader["product_name"].ToString(),
                            Quantity = quantity,
                            UnitPrice = price,
                            DiscountApplied = discount,
                            TotalPrice = price * quantity,
                            PrescriptionRequired = presRequired == 1
                        });
                        total += price * quantity;
                    }
                    reader.Close();
                }

                // Find parent form
                Control parent = this.Parent;
                Form parentForm = null;
                while (parent != null)
                {
                    if (parent is Form form)
                    {
                        parentForm = form;
                        break;
                    }
                    parent = parent.Parent;
                }

                if (parentForm != null)
                {
                    Payment payment = new Payment(items, total);
                    payment.Location = new Point(
                        (parentForm.ClientSize.Width - payment.Width) / 2,
                        (parentForm.ClientSize.Height - payment.Height) / 2
                    );
                    parentForm.Controls.Add(payment);
                    payment.BringToFront();
                    payment.Visible = true;
                    payment.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening payment: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}
