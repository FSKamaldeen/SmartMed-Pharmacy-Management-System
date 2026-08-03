using SmartMed.Cards;
using SmartMed.Customer_Cards;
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

namespace SmartMed.Customer_Panels
{
    public partial class CustomerOrder : Form
    {
        private string connectionString;
        private int currentUserId;

        public CustomerOrder()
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
            currentUserId = SessionManager.CurrentUserId;
            
            this.filter_combobox.SelectedIndexChanged += filter_combobox_SelectedIndexChanged;

            LoadOrders();
        }

        #region Load Orders
        private void LoadOrders()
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
                    SELECT 
                        order_id,
                        order_date,
                        total_amount,
                        order_status,
                        payment_status,
                        payment_method
                    FROM [Order]
                    WHERE customer_id = @customerId
                    ORDER BY order_date DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", customerId);
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    order_table.DataSource = dt;
                    FormatOrderTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatOrderTable()
        {
            if (order_table.Columns.Count > 0)
            {
                // Set headers
                if (order_table.Columns["order_id"] != null)
                    order_table.Columns["order_id"].HeaderText = "Order ID";
                if (order_table.Columns["order_date"] != null)
                    order_table.Columns["order_date"].HeaderText = "Date";
                if (order_table.Columns["total_amount"] != null)
                {
                    order_table.Columns["total_amount"].HeaderText = "Total";
                    order_table.Columns["total_amount"].DefaultCellStyle.Format = "C2";
                }
                if (order_table.Columns["order_status"] != null)
                    order_table.Columns["order_status"].HeaderText = "Status";
                if (order_table.Columns["payment_status"] != null)
                    order_table.Columns["payment_status"].HeaderText = "Payment";
                if (order_table.Columns["payment_method"] != null)
                    order_table.Columns["payment_method"].HeaderText = "Payment Method";
            }
        }
        #endregion

        #region Search and Filter
        private void search_btn_Click(object sender, EventArgs e)
        {
            try
            {
                int customerId = GetCustomerId();
                if (customerId == 0) return;

                string searchText = search_textbox.Text.Trim();
                string selectedStatus = filter_combobox.SelectedItem?.ToString() ?? "";

                string query = @"
                    SELECT 
                        order_id,
                        order_date,
                        total_amount,
                        order_status,
                        payment_status,
                        payment_method
                    FROM [Order]
                    WHERE customer_id = @customerId";

                List<SqlParameter> parameters = new List<SqlParameter>();
                parameters.Add(new SqlParameter("@customerId", customerId));

                if (!string.IsNullOrEmpty(searchText))
                {
                    query += " AND (CAST(order_id AS VARCHAR) LIKE @search)";
                    parameters.Add(new SqlParameter("@search", $"%{searchText}%"));
                }

                if (!string.IsNullOrEmpty(selectedStatus))
                {
                    query += " AND order_status = @status";
                    parameters.Add(new SqlParameter("@status", selectedStatus));
                }

                query += " ORDER BY order_date DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    order_table.DataSource = dt;
                    FormatOrderTable();

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No orders found matching your search.", "Search Results",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching orders: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clear_btn_Click(object sender, EventArgs e)
        {
            search_textbox.Text = "";
            filter_combobox.SelectedIndex = -1;
            LoadOrders();
        }

        private void filter_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            search_btn_Click(sender, e);
        }
        #endregion

        #region Get Customer ID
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

        #region Order Edit Button
        private void order_edit_btn_Click(object sender, EventArgs e)
        {
            CustomerOrderEdit orderEdit = new CustomerOrderEdit();
            orderEdit.Location = new Point(
                (this.ClientSize.Width - orderEdit.Width) / 2,
                (this.ClientSize.Height - orderEdit.Height) / 2
            );
            this.Controls.Add(orderEdit);
            orderEdit.BringToFront();
            orderEdit.Visible = true;
            orderEdit.Focus();
        }
        #endregion

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            LoadOrders();
        }
    }
}