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

namespace SmartMed.Cards
{
    public partial class OrderEdit : UserControl
    {
        private string connectionString;
        private int selectedOrderId;
        private int currentAdminId;

        public OrderEdit()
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
            currentAdminId = SessionManager.CurrentUserId;

            this.orderid_combobox.SelectedIndexChanged += orderid_combobox_SelectedIndexChanged;

            LoadOrderIds();
        }

        public void SetOrderId(int orderId)
        {
            selectedOrderId = orderId;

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

            LoadOrderData(orderId);
        }

        private void close_btn_Click(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }

        #region Load Orders
        private void LoadOrderIds()
        {
            try
            {
                string query = @"
                    SELECT order_id 
                    FROM [Order] 
                    ORDER BY order_id DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    orderid_combobox.Items.Clear();
                    while (reader.Read())
                    {
                        int orderId = Convert.ToInt32(reader["order_id"]);
                        string displayText = $"{orderId}";
                        orderid_combobox.Items.Add(displayText);
                    }
                    reader.Close();

                    if (orderid_combobox.Items.Count > 0)
                    {
                        orderid_combobox.SelectedIndex = 0;
                    }
                    else
                    {
                        MessageBox.Show("No orders found in the system.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void orderid_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (orderid_combobox.SelectedIndex < 0)
                return;

            string selectedItem = orderid_combobox.SelectedItem.ToString();
            if (int.TryParse(selectedItem, out int orderId))
            {
                selectedOrderId = orderId;
                LoadOrderData(orderId);
            }
        }

        private void LoadOrderData(int orderId)
        {
            try
            {
                string query = @"
                    SELECT 
                        order_date,
                        total_amount,
                        order_status,
                        payment_status,
                        payment_method,
                        shipping_address,
                        notes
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
                        orderdate_datepicker.Value = Convert.ToDateTime(reader["order_date"]);
                        total_textbox.Text = Convert.ToDecimal(reader["total_amount"]).ToString("F2");
                        address_textbox.Text = reader["shipping_address"].ToString();

                        // Set order status
                        string orderStatus = reader["order_status"].ToString();
                        int statusIndex = order_status_combobox.FindStringExact(orderStatus);
                        if (statusIndex >= 0)
                        {
                            order_status_combobox.SelectedIndex = statusIndex;
                        }

                        // Set payment status
                        string paymentStatus = reader["payment_status"].ToString();
                        int paymentIndex = payment_status_combobox.FindStringExact(paymentStatus);
                        if (paymentIndex >= 0)
                        {
                            payment_status_combobox.SelectedIndex = paymentIndex;
                        }

                        payment_method_textbox.Text = reader["payment_method"].ToString();
                        notes_textbox.Text = reader["notes"]?.ToString() ?? "";
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading order data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Update Order
        private void update_btn_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == 0)
            {
                MessageBox.Show("Please select an order to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate inputs
            if (string.IsNullOrWhiteSpace(total_textbox.Text))
            {
                MessageBox.Show("Please enter a total amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                total_textbox.Focus();
                return;
            }

            if (!decimal.TryParse(total_textbox.Text, out decimal total))
            {
                MessageBox.Show("Please enter a valid total amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                total_textbox.Focus();
                total_textbox.SelectAll();
                return;
            }

            if (total < 0)
            {
                MessageBox.Show("Total amount cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                total_textbox.Focus();
                total_textbox.SelectAll();
                return;
            }

            if (order_status_combobox.SelectedItem == null)
            {
                MessageBox.Show("Please select an order status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                order_status_combobox.Focus();
                return;
            }

            if (payment_status_combobox.SelectedItem == null)
            {
                MessageBox.Show("Please select a payment status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                payment_status_combobox.Focus();
                return;
            }

            try
            {
                string updateQuery = @"
                    UPDATE [Order] 
                    SET 
                        order_date = @orderDate,
                        total_amount = @total,
                        order_status = @orderStatus,
                        payment_status = @paymentStatus,
                        payment_method = @paymentMethod,
                        shipping_address = @shippingAddress,
                        notes = @notes
                    WHERE order_id = @orderId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@orderDate", orderdate_datepicker.Value);
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.Parameters.AddWithValue("@orderStatus", order_status_combobox.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@paymentStatus", payment_status_combobox.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@paymentMethod", payment_method_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@shippingAddress", address_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@notes", notes_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@orderId", selectedOrderId);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Order updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        RefreshParentTable();
                        LoadOrderData(selectedOrderId);

                        if (this.Parent != null)
                        {
                            this.Parent.Controls.Remove(this);
                            this.Dispose();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Failed to update order. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Delete Order
        private void delete_btn_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == 0)
            {
                MessageBox.Show("Please select an order to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to permanently delete this order?\n\nOrder ID: {selectedOrderId}\n\nThis action cannot be undone!",
                "Confirm Delete",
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
                            // Delete order items
                            string deleteOrderItemsQuery = "DELETE FROM OrderItem WHERE order_id = @orderId";
                            using (SqlCommand cmd = new SqlCommand(deleteOrderItemsQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@orderId", selectedOrderId);
                                cmd.ExecuteNonQuery();
                            }

                            // Delete the order
                            string deleteOrderQuery = "DELETE FROM [Order] WHERE order_id = @orderId";
                            using (SqlCommand cmd = new SqlCommand(deleteOrderQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@orderId", selectedOrderId);
                                int rowsAffected = cmd.ExecuteNonQuery();

                                if (rowsAffected == 0)
                                {
                                    MessageBox.Show("Order not found. It may have been already deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    transaction.Rollback();
                                    return;
                                }
                            }

                            transaction.Commit();

                            MessageBox.Show("Order deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            RefreshParentTable();

                            if (this.Parent != null)
                            {
                                this.Parent.Controls.Remove(this);
                                this.Dispose();
                            }
                        }
                        catch (SqlException ex)
                        {
                            transaction.Rollback();
                            if (ex.Number == 547)
                            {
                                MessageBox.Show("Cannot delete this order because it has related records.\n\nPlease remove all references first.",
                                    "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                throw;
                            }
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
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        private void RefreshParentTable()
        {
            Control parent = this.Parent;
            while (parent != null)
            {
                if (parent is Admin_Panels.AdminOrderManage adminOrderManage)
                {
                    var method = adminOrderManage.GetType().GetMethod("LoadOrders");
                    if (method != null)
                    {
                        method.Invoke(adminOrderManage, null);
                    }
                    break;
                }
                parent = parent.Parent;
            }
        }
    }
}
