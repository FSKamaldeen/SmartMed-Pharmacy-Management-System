using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMed.Customer_Cards
{
    public partial class Payment : UserControl
    {
        private string connectionString;
        private int currentUserId;
        private decimal totalAmount;
        private List<OrderItemData> orderItems;

        public Payment(List<OrderItemData> items, decimal total)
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
            this.totalAmount = total;
            this.currentUserId = SessionManager.CurrentUserId;

            // Wire up events
            this.cash_radio.CheckedChanged += PaymentMethod_CheckedChanged;
            this.card_radio.CheckedChanged += PaymentMethod_CheckedChanged;
            this.insurance_radio.CheckedChanged += PaymentMethod_CheckedChanged;

            LoadPaymentDetails();
        }

        private void LoadPaymentDetails()
        {
            total_amount_lbl.Text = totalAmount.ToString("F2");

            // Display order items
            string orderSummary = "";
            foreach (var item in orderItems)
            {
                orderSummary += $"{item.ProductName} x {item.Quantity} - {item.TotalPrice.ToString("F2")}\n";
            }
            order_summary_lbl.Text = orderSummary;

            // Show prescription required warning if any
            bool hasPrescription = orderItems.Any(x => x.PrescriptionRequired);
            if (hasPrescription)
            {
                prescription_warning_lbl.Visible = true;
                prescription_warning_lbl.Text = "This order contains prescription items. Please ensure you have uploaded your prescription.";
                prescription_warning_lbl.ForeColor = Color.OrangeRed;
            }
            else
            {
                prescription_warning_lbl.Visible = false;
            }

            // Default to Cash
            cash_radio.Checked = true;
            card_panel.Visible = false;
            insurance_panel.Visible = false;
        }

        private void PaymentMethod_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = sender as RadioButton;
            if (radio == null || !radio.Checked) return;

            // Hide all payment panels
            card_panel.Visible = false;
            insurance_panel.Visible = false;

            // Show the selected payment method panel
            if (radio == card_radio)
            {
                card_panel.Visible = true;
            }
            else if (radio == insurance_radio)
            {
                insurance_panel.Visible = true;
            }
        }

        private void confirm_payment_btn_Click(object sender, EventArgs e)
        {
            // Validate payment method selection
            if (!cash_radio.Checked && !card_radio.Checked && !insurance_radio.Checked)
            {
                MessageBox.Show("Please select a payment method.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate card details if card selected
            if (card_radio.Checked)
            {
                if (string.IsNullOrWhiteSpace(card_number_txt.Text))
                {
                    MessageBox.Show("Please enter your card number.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    card_number_txt.Focus();
                    return;
                }

                if (card_number_txt.Text.Length < 16)
                {
                    MessageBox.Show("Please enter a valid 16-digit card number.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    card_number_txt.Focus();
                    card_number_txt.SelectAll();
                    return;
                }

                if (string.IsNullOrWhiteSpace(cvv_txt.Text))
                {
                    MessageBox.Show("Please enter your CVV.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cvv_txt.Focus();
                    return;
                }

                if (cvv_txt.Text.Length < 3)
                {
                    MessageBox.Show("Please enter a valid 3-digit CVV.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cvv_txt.Focus();
                    cvv_txt.SelectAll();
                    return;
                }

                if (expiry_datepicker.Value <= DateTime.Now)
                {
                    MessageBox.Show("Please select a valid expiry date (future date).", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    expiry_datepicker.Focus();
                    return;
                }
            }

            // Validate insurance details if insurance selected
            if (insurance_radio.Checked)
            {
                if (string.IsNullOrWhiteSpace(provider_txt.Text))
                {
                    MessageBox.Show("Please enter your insurance provider.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    provider_txt.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(policy_txt.Text))
                {
                    MessageBox.Show("Please enter your policy number.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    policy_txt.Focus();
                    return;
                }
            }

            // Ask for confirmation
            string paymentMethod = cash_radio.Checked ? "Cash" : card_radio.Checked ? "Card" : "Insurance";
            DialogResult confirm = MessageBox.Show(
                $"Confirm payment of {totalAmount.ToString("F2")} via {paymentMethod}?",
                "Confirm Payment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                ProcessOrder(paymentMethod);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing payment: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProcessOrder(string paymentMethod)
        {
            try
            {
                int customerId = GetCustomerId();

                if (customerId == 0)
                {
                    MessageBox.Show("Unable to identify your customer account.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Check if any prescription items need prescription
                            bool hasPrescription = orderItems.Any(x => x.PrescriptionRequired);

                            // Get prescription ID if needed
                            int? prescriptionId = null;
                            if (hasPrescription)
                            {
                                string getPrescriptionQuery = @"
                                    SELECT TOP 1 prescription_id 
                                    FROM Prescription 
                                    WHERE customer_id = @customerId 
                                    AND status = 'uploaded'
                                    ORDER BY uploaded_at DESC";

                                using (SqlCommand cmd = new SqlCommand(getPrescriptionQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@customerId", customerId);
                                    object result = cmd.ExecuteScalar();
                                    if (result != null && result != DBNull.Value)
                                    {
                                        prescriptionId = Convert.ToInt32(result);
                                    }
                                }

                                // If no prescription found, set status to awaiting_prescription
                                if (prescriptionId == null)
                                {
                                    // Insert order with awaiting_prescription status
                                    string orderStatus = "awaiting_prescription";
                                    int newOrderId = InsertOrder(conn, transaction, customerId, null, orderStatus, paymentMethod);

                                    transaction.Commit();
                                    MessageBox.Show("Order placed successfully! Please upload your prescription for verification.",
                                        "Prescription Required",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    ClosePayment();
                                    return;
                                }
                            }

                            // Insert order
                            string newOrderStatus = hasPrescription ? "awaiting_prescription" : "pending";
                            int orderId = InsertOrder(conn, transaction, customerId, prescriptionId, newOrderStatus, paymentMethod);

                            // Insert order items
                            foreach (var item in orderItems)
                            {
                                string insertOrderItemQuery = @"
                                    INSERT INTO OrderItem 
                                    (order_id, product_id, quantity, price_at_time, discount_applied) 
                                    VALUES 
                                    (@orderId, @productId, @quantity, @price, 0)";

                                using (SqlCommand cmd = new SqlCommand(insertOrderItemQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@orderId", orderId);
                                    cmd.Parameters.AddWithValue("@productId", item.ProductId);
                                    cmd.Parameters.AddWithValue("@quantity", item.Quantity);
                                    cmd.Parameters.AddWithValue("@price", item.TotalPrice);
                                    cmd.ExecuteNonQuery();
                                }

                                // Update stock
                                string updateStockQuery = "UPDATE Product SET stock_quantity = stock_quantity - @quantity WHERE product_id = @productId";
                                using (SqlCommand cmd = new SqlCommand(updateStockQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@quantity", item.Quantity);
                                    cmd.Parameters.AddWithValue("@productId", item.ProductId);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Delete cart items
                            string deleteCartQuery = @"
                                DELETE FROM CartItem 
                                WHERE cart_id = (SELECT cart_id FROM Cart WHERE customer_id = @customerId)";

                            using (SqlCommand cmd = new SqlCommand(deleteCartQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@customerId", customerId);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            // Show success message
                            string message = "Order placed successfully!";
                            if (hasPrescription && prescriptionId != null)
                            {
                                message = "Order placed successfully! Your prescription is being reviewed by a pharmacist.";
                            }
                            else if (hasPrescription && prescriptionId == null)
                            {
                                message = "Order placed successfully! Please upload your prescription for verification.";
                            }

                            MessageBox.Show(message, "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ClosePayment();
                            RefreshParentCart();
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
                MessageBox.Show($"Error processing order: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshParentCart()
        {
            if (this.Parent != null)
            {
                Control parent = this.Parent;
                while (parent != null)
                {
                    if (parent is Customer_Panels.CustomerCart cart)
                    {
                        // Call LoadCart using reflection since it's private
                        var method = cart.GetType().GetMethod("LoadCart", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (method != null)
                        {
                            method.Invoke(cart, null);
                        }
                        break;
                    }
                    parent = parent.Parent;
                }
            }
        }

        private int InsertOrder(SqlConnection conn, SqlTransaction transaction, int customerId, int? prescriptionId, string orderStatus, string paymentMethod)
        {
            string insertOrderQuery = @"
                INSERT INTO [Order] 
                (customer_id, prescription_id, order_date, total_amount, order_status, payment_status, payment_method, shipping_address, notes) 
                VALUES 
                (@customerId, @prescriptionId, GETDATE(), @totalAmount, @orderStatus, 'unpaid', @paymentMethod, @shippingAddress, @notes);
                SELECT SCOPE_IDENTITY();";

            int orderId = 0;
            using (SqlCommand cmd = new SqlCommand(insertOrderQuery, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@prescriptionId", (object)prescriptionId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@totalAmount", totalAmount);
                cmd.Parameters.AddWithValue("@orderStatus", orderStatus);
                cmd.Parameters.AddWithValue("@paymentMethod", paymentMethod);
                cmd.Parameters.AddWithValue("@shippingAddress", "To be updated"); // You can add address selection
                cmd.Parameters.AddWithValue("@notes", "");

                orderId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            return orderId;
        }

        private void InsertOrderItems(SqlConnection conn, SqlTransaction transaction, int orderId)
        {
            foreach (var item in orderItems)
            {
               decimal discountApplied = GetProductDiscount(item.ProductId);

                string insertOrderItemQuery = @"
            INSERT INTO OrderItem 
            (order_id, product_id, quantity, price_at_time, discount_applied) 
            VALUES 
            (@orderId, @productId, @quantity, @priceAtTime, @discountApplied)";

                using (SqlCommand cmd = new SqlCommand(insertOrderItemQuery, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    cmd.Parameters.AddWithValue("@productId", item.ProductId);
                    cmd.Parameters.AddWithValue("@quantity", item.Quantity);
                    cmd.Parameters.AddWithValue("@priceAtTime", item.UnitPrice);
                    cmd.Parameters.AddWithValue("@discountApplied", discountApplied);
                    cmd.ExecuteNonQuery();
                }

                // Update stock
                string updateStockQuery = "UPDATE Product SET stock_quantity = stock_quantity - @quantity WHERE product_id = @productId";
                using (SqlCommand cmd = new SqlCommand(updateStockQuery, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@quantity", item.Quantity);
                    cmd.Parameters.AddWithValue("@productId", item.ProductId);
                    cmd.ExecuteNonQuery();
                }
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

        private decimal GetProductDiscount(int productId)
        {
            try
            {
                string query = @"
            SELECT ISNULL(discount_percentage, 0)
            FROM Discount 
            WHERE product_id = @productId 
            AND GETDATE() BETWEEN start_date AND end_date";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", productId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToDecimal(result);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting discount: {ex.Message}");
            }
            return 0;
        }

        private void close_btn_Click(object sender, EventArgs e)
        {
            ClosePayment();
        }

        private void ClosePayment()
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }
    }
}
