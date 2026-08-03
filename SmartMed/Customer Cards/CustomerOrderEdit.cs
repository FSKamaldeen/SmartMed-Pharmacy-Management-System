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
    public partial class CustomerOrderEdit : UserControl
    {
        private string connectionString;
        private int orderId;
        private int currentUserId;

        public CustomerOrderEdit()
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
            this.currentUserId = SessionManager.CurrentUserId;

            this.orderid_combobox.SelectedIndexChanged += orderid_combobox_SelectedIndexChanged;

            LoadOrderIds();
        }

        public void SetOrderId(int orderId)
        {
            this.orderId = orderId;

            // Select the order in the combobox
            for (int i = 0; i < orderid_combobox.Items.Count; i++)
            {
                string item = orderid_combobox.Items[i].ToString();
                if (item.StartsWith(orderId.ToString()))
                {
                    orderid_combobox.SelectedIndex = i;
                    break;
                }
            }

            LoadOrderDetails();
            LoadOrderItems();
        }

        #region Load Order IDs
        private void LoadOrderIds()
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

                string query = @"
                    SELECT order_id 
                    FROM [Order]
                    WHERE customer_id = @customerId
                    ORDER BY order_date DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", customerId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    orderid_combobox.Items.Clear();
                    while (reader.Read())
                    {
                        int orderId = Convert.ToInt32(reader["order_id"]);
                        orderid_combobox.Items.Add($"Order #{orderId}");
                    }
                    reader.Close();

                    if (orderid_combobox.Items.Count > 0)
                    {
                        orderid_combobox.SelectedIndex = 0;
                    }
                    else
                    {
                        MessageBox.Show("No orders found.", "Information",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading order IDs: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void orderid_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (orderid_combobox.SelectedIndex < 0)
                return;

            string selectedItem = orderid_combobox.SelectedItem.ToString();
            string[] parts = selectedItem.Split('#');
            if (parts.Length > 1 && int.TryParse(parts[1], out int orderId))
            {
                this.orderId = orderId;
                LoadOrderDetails();
                LoadOrderItems();
            }
        }
        #endregion

        #region Load Order Details
        private void LoadOrderDetails()
        {
            try
            {
                if (orderId == 0) return;

                string query = @"
                    SELECT 
                        order_id,
                        order_date,
                        total_amount,
                        order_status,
                        payment_status,
                        payment_method,
                        ISNULL(shipping_address, 'N/A') AS shipping_address,
                        ISNULL(notes, 'No notes') AS notes
                    FROM [Order]
                    WHERE order_id = @orderId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        order_date_lbl.Text = Convert.ToDateTime(reader["order_date"]).ToString("dd/MM/yyyy HH:mm");
                        total_amount_lbl.Text = Convert.ToDecimal(reader["total_amount"]).ToString("C2");
                        order_status_lbl.Text = reader["order_status"].ToString();
                        payment_status_lbl.Text = reader["payment_status"].ToString();
                        payment_method_lbl.Text = reader["payment_method"]?.ToString() ?? "N/A";
                        shipping_address_lbl.Text = reader["shipping_address"]?.ToString() ?? "N/A";
                        notes_lbl.Text = reader["notes"]?.ToString() ?? "No notes";

                        // Set status color
                        string status = order_status_lbl.Text.ToLower();
                        switch (status)
                        {
                            case "pending":
                                order_status_lbl.ForeColor = Color.Orange;
                                break;
                            case "delivered":
                                order_status_lbl.ForeColor = Color.Green;
                                break;
                            case "cancelled":
                                order_status_lbl.ForeColor = Color.Red;
                                cancel_order_btn.Enabled = false;
                                cancel_order_btn.Text = "Cancelled";
                                cancel_order_btn.BackColor = Color.Gray;
                                break;
                            default:
                                order_status_lbl.ForeColor = Color.Blue;
                                break;
                        }

                        // If order is delivered, enable feedback
                        if (status == "delivered")
                        {
                            feedback_panel.Visible = true;
                            cancel_order_btn.Visible = false;
                        }
                        else
                        {
                            feedback_panel.Visible = false;
                            cancel_order_btn.Visible = true;
                        }
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading order details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrderItems()
        {
            try
            {
                string query = @"
                    SELECT 
                        oi.orderitem_id,
                        p.name AS product_name,
                        ISNULL(oi.quantity, 0) AS quantity,
                        ISNULL(oi.price_at_time, 0) AS price,
                        (ISNULL(oi.quantity, 0) * ISNULL(oi.price_at_time, 0)) AS total
                    FROM OrderItem oi
                    INNER JOIN Product p ON oi.product_id = p.product_id
                    WHERE oi.order_id = @orderId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    order_items_grid.DataSource = dt;
                    FormatOrderItemsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading order items: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatOrderItemsGrid()
        {
            if (order_items_grid.Columns.Count > 0)
            {
                if (order_items_grid.Columns["orderitem_id"] != null)
                    order_items_grid.Columns["orderitem_id"].Visible = false;
                if (order_items_grid.Columns["product_name"] != null)
                    order_items_grid.Columns["product_name"].HeaderText = "Product";
                if (order_items_grid.Columns["quantity"] != null)
                    order_items_grid.Columns["quantity"].HeaderText = "Qty";
                if (order_items_grid.Columns["price"] != null)
                {
                    order_items_grid.Columns["price"].HeaderText = "Price";
                    order_items_grid.Columns["price"].DefaultCellStyle.Format = "F2";
                }
                if (order_items_grid.Columns["total"] != null)
                {
                    order_items_grid.Columns["total"].HeaderText = "Total";
                    order_items_grid.Columns["total"].DefaultCellStyle.Format = "F2";
                }
            }
        }
        #endregion

        #region Cancel Order
        private void cancel_order_btn_Click(object sender, EventArgs e)
        {
            if (orderId == 0)
            {
                MessageBox.Show("Please select an order.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = order_status_lbl.Text.ToLower();
            if (status == "delivered" || status == "cancelled")
            {
                MessageBox.Show("This order cannot be cancelled as it has already been delivered or cancelled.",
                    "Cannot Cancel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel this order?\n\n" +
                "This action cannot be undone and stock will be restored.",
                "Cancel Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Get order items to restore stock
                            string getItemsQuery = "SELECT product_id, quantity FROM OrderItem WHERE order_id = @orderId";
                            List<(int productId, int quantity)> items = new List<(int, int)>();
                            using (SqlCommand cmd = new SqlCommand(getItemsQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@orderId", orderId);
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        int productId = Convert.ToInt32(reader["product_id"]);
                                        int quantity = Convert.ToInt32(reader["quantity"]);
                                        if (quantity > 0)
                                        {
                                            items.Add((productId, quantity));
                                        }
                                    }
                                }
                            }

                            // Restore stock
                            foreach (var item in items)
                            {
                                string updateStockQuery = "UPDATE Product SET stock_quantity = stock_quantity + @quantity WHERE product_id = @productId";
                                using (SqlCommand cmd = new SqlCommand(updateStockQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@quantity", item.quantity);
                                    cmd.Parameters.AddWithValue("@productId", item.productId);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Update order status
                            string updateOrderQuery = @"
                                UPDATE [Order] 
                                SET 
                                    order_status = 'cancelled',
                                    cancelled_at = GETDATE(),
                                    cancelled_by = 'customer'
                                WHERE order_id = @orderId";

                            using (SqlCommand cmd = new SqlCommand(updateOrderQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@orderId", orderId);
                                int rowsAffected = cmd.ExecuteNonQuery();

                                if (rowsAffected == 0)
                                {
                                    MessageBox.Show("Order not found or already cancelled.", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    transaction.Rollback();
                                    return;
                                }
                            }

                            transaction.Commit();

                            MessageBox.Show("Order cancelled successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            CloseOrderEdit();
                            LoadOrderDetails();
                            LoadOrderItems();
                            LoadOrderIds();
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
                MessageBox.Show($"Error cancelling order: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Submit Feedback
        private void submit_feedback_btn_Click(object sender, EventArgs e)
        {
            // Get selected product from grid
            if (order_items_grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to review.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderItemId = Convert.ToInt32(order_items_grid.SelectedRows[0].Cells["orderitem_id"].Value);
            string productName = order_items_grid.SelectedRows[0].Cells["product_name"].Value.ToString();

            // Get rating from rating control
            int rating = GetSelectedRating();

            if (rating == 0)
            {
                MessageBox.Show("Please select a rating (1-5 stars).", "No Rating",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(feedback_textbox.Text))
            {
                MessageBox.Show("Please enter your feedback comment.", "No Comment",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                feedback_textbox.Focus();
                return;
            }

            try
            {
                // Get product ID from order item
                string getProductQuery = "SELECT product_id FROM OrderItem WHERE order_item_id = @orderItemId";
                int productId = 0;
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(getProductQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@orderItemId", orderItemId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        productId = Convert.ToInt32(result);
                    }
                }

                if (productId == 0)
                {
                    MessageBox.Show("Unable to find the product.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int customerId = GetCustomerId();

                string insertQuery = @"
                    INSERT INTO Feedback 
                    (customer_id, product_id, rating, comment, created_at) 
                    VALUES 
                    (@customerId, @productId, @rating, @comment, GETDATE())";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", customerId);
                    cmd.Parameters.AddWithValue("@productId", productId);
                    cmd.Parameters.AddWithValue("@rating", rating);
                    cmd.Parameters.AddWithValue("@comment", feedback_textbox.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Feedback submitted successfully! Thank you for your review.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                feedback_textbox.Text = "";
                rating_1.Checked = false;
                rating_2.Checked = false;
                rating_3.Checked = false;
                rating_4.Checked = false;
                rating_5.Checked = false;

                // Disable feedback for this product
                submit_feedback_btn.Enabled = false;
                submit_feedback_btn.Text = "Feedback Submitted";
                submit_feedback_btn.BackColor = Color.Gray;
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting feedback: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetSelectedRating()
        {
            if (rating_1.Checked) return 1;
            if (rating_2.Checked) return 2;
            if (rating_3.Checked) return 3;
            if (rating_4.Checked) return 4;
            if (rating_5.Checked) return 5;
            return 0;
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
        #endregion

        #region Close
        private void close_btn_Click(object sender, EventArgs e)
        {
            CloseOrderEdit();
        }

        private void CloseOrderEdit()
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }
        #endregion
    }
}