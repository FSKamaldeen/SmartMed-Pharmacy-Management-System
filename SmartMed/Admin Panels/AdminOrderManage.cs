using SmartMed.Cards;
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

namespace SmartMed.Admin_Panels
{
    public partial class AdminOrderManage : Form
    {
        private string connectionString;

        public AdminOrderManage()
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

            LoadOrders();
        }

        #region Load Orders
        public void LoadOrders()
        {
            try
            {
                string query = @"
                    SELECT 
                        o.order_id,
                        ISNULL(u.first_name + ' ' + u.last_name, 'Unknown Customer') AS customer_name,
                        o.order_date,
                        o.total_amount,
                        o.order_status,
                        o.payment_status,
                        o.payment_method,
                        o.shipping_address
                    FROM [Order] o
                    LEFT JOIN Customer c ON o.customer_id = c.customer_id
                    LEFT JOIN [Users] u ON c.user_id = u.user_id
                    ORDER BY o.order_date DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    order_management_table.DataSource = dt;
                    FormatDataGridView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView()
        {
            if (order_management_table.Columns.Count > 0)
            {
                // Set column headers
                if (order_management_table.Columns["order_id"] != null)
                    order_management_table.Columns["order_id"].HeaderText = "Order ID";
                if (order_management_table.Columns["customer_name"] != null)
                    order_management_table.Columns["customer_name"].HeaderText = "Customer";
                if (order_management_table.Columns["order_date"] != null)
                    order_management_table.Columns["order_date"].HeaderText = "Order Date";
                if (order_management_table.Columns["total_amount"] != null)
                {
                    order_management_table.Columns["total_amount"].HeaderText = "Total Amount";
                    order_management_table.Columns["total_amount"].DefaultCellStyle.Format = "F2";
                }
                if (order_management_table.Columns["order_status"] != null)
                    order_management_table.Columns["order_status"].HeaderText = "Order Status";
                if (order_management_table.Columns["payment_status"] != null)
                    order_management_table.Columns["payment_status"].HeaderText = "Payment Status";
                if (order_management_table.Columns["payment_method"] != null)
                    order_management_table.Columns["payment_method"].HeaderText = "Payment Method";
                if (order_management_table.Columns["shipping_address"] != null)
                    order_management_table.Columns["shipping_address"].HeaderText = "Shipping Address";
            }
        }
        #endregion

        #region Search and Filter
        private void search_btn_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = search_textbox.Text.Trim();
                string selectedStatus = filter_combobox.SelectedItem?.ToString() ?? "";

                string query = @"
                    SELECT 
                        o.order_id,
                        ISNULL(u.first_name + ' ' + u.last_name, 'Unknown Customer') AS customer_name,
                        o.order_date,
                        o.total_amount,
                        o.order_status,
                        o.payment_status,
                        o.payment_method,
                        o.shipping_address
                    FROM [Order] o
                    LEFT JOIN Customer c ON o.customer_id = c.customer_id
                    LEFT JOIN [Users] u ON c.user_id = u.user_id
                    WHERE 1=1";

                List<SqlParameter> parameters = new List<SqlParameter>();

                // Add search condition
                if (!string.IsNullOrEmpty(searchText))
                {
                    query += @" AND (
                        CAST(o.order_id AS VARCHAR) LIKE @search 
                        OR u.first_name LIKE @search 
                        OR u.last_name LIKE @search 
                        OR o.shipping_address LIKE @search
                    )";
                    parameters.Add(new SqlParameter("@search", $"%{searchText}%"));
                }

                // Add filter condition (order status)
                if (!string.IsNullOrEmpty(selectedStatus))
                {
                    query += " AND o.order_status = @status";
                    parameters.Add(new SqlParameter("@status", selectedStatus));
                }

                query += " ORDER BY o.order_date DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    order_management_table.DataSource = dt;
                    FormatDataGridView();

                    // Show result count
                    int count = dt.Rows.Count;
                    if (count == 0)
                    {
                        MessageBox.Show("No orders found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching orders: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        #region Edit Order
        private void OpenUserControl(UserControl control)
        {
            // Check if control already exists and remove it
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is UserControl && ctrl != top_panel && ctrl != search_panel)
                {
                    this.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }
            }

            control.Location = new Point(
                (this.ClientSize.Width - control.Width) / 2,
                (this.ClientSize.Height - control.Height) / 2
            );
            this.Controls.Add(control);
            control.BringToFront();
            control.Visible = true;
            control.Focus();
        }

        private void edit_btn_Click(object sender, EventArgs e)
        {
            OrderEdit orderEdit = new OrderEdit();
            OpenUserControl(orderEdit);
        }
        #endregion

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            // Refresh the table when returning to this form
            if (!this.Controls.ContainsKey("OrderEdit"))
            {
                LoadOrders();
            }
        }
    }
}
