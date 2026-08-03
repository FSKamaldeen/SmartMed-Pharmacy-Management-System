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
    public partial class AdminDash : Form
    {
        private string connectionString;
        private int currentUserId;
        private System.Windows.Forms.Timer refreshTimer;

        public AdminDash(int userId)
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
            currentUserId = userId;

            // Setup refresh timer
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 60000;
            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();

            LoadDashboard();
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void notification_btn_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is NotificationsPanel)
                {
                    this.Controls.Remove(control);
                    control.Dispose();
                    return;
                }
            }

            NotificationsPanel notificationsPanel = new NotificationsPanel(currentUserId);
            notificationsPanel.Location = new Point(
                (this.ClientSize.Width - 600) / 2,
                (this.ClientSize.Height - 500) / 2
            );
            this.Controls.Add(notificationsPanel);
            notificationsPanel.BringToFront();
            notificationsPanel.Visible = true;
            notificationsPanel.Focus();
        }

        private void LoadDashboard()
        {
            LoadSummaryCards();
            LoadStockMonitoring();
            LoadRecentOrders();
            LoadReportsSection();
        }

        #region Summary Cards
        private void LoadSummaryCards()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Total Sales (completed orders)
                    string salesQuery = "SELECT ISNULL(SUM(total_amount), 0) FROM [Order] WHERE order_status IN ('delivered', 'ready_for_pickup') AND payment_status = 'paid'";
                    using (SqlCommand cmd = new SqlCommand(salesQuery, conn))
                    {
                        decimal totalSales = Convert.ToDecimal(cmd.ExecuteScalar());
                        totalSales_lbl.Text = $"{totalSales:N2}";
                    }

                    // Total Products in Stock
                    string stockQuery = "SELECT ISNULL(SUM(stock_quantity), 0) FROM Product WHERE is_active = 1";
                    using (SqlCommand cmd = new SqlCommand(stockQuery, conn))
                    {
                        int totalStock = Convert.ToInt32(cmd.ExecuteScalar());
                        totalStock_lbl.Text = totalStock.ToString("N0");
                    }

                    // Active Orders
                    string ordersQuery = "SELECT COUNT(*) FROM [Order] WHERE order_status NOT IN ('delivered', 'cancelled')";
                    using (SqlCommand cmd = new SqlCommand(ordersQuery, conn))
                    {
                        int activeOrders = Convert.ToInt32(cmd.ExecuteScalar());
                        activeOrders_lbl.Text = activeOrders.ToString("N0");
                    }

                    // Low Stock Products
                    string lowStockQuery = "SELECT COUNT(*) FROM Product WHERE stock_quantity <= low_stock_limit AND is_active = 1";
                    using (SqlCommand cmd = new SqlCommand(lowStockQuery, conn))
                    {
                        int lowStock = Convert.ToInt32(cmd.ExecuteScalar());
                        lowStock_lbl.Text = lowStock.ToString("N0");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading summary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Stock Monitoring
        private void LoadStockMonitoring()
        {
            LoadInStockProducts();
            LoadOutOfStockProducts();
            LoadExpiringProducts();
            LoadDiscountedProducts();
        }

        private void LoadInStockProducts()
        {
            string query = @"
                SELECT TOP 10 
                    product_id, 
                    name, 
                    stock_quantity, 
                    low_stock_limit,
                    expiry_date
                FROM Product 
                WHERE stock_quantity > 0 AND is_active = 1
                ORDER BY stock_quantity DESC";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    inStock_grid.DataSource = dt;
                    inStock_grid.AutoResizeColumns();

                    foreach (DataGridViewRow row in inStock_grid.Rows)
                    {
                        if (row.Cells["stock_quantity"] != null)
                        {
                            int stock = Convert.ToInt32(row.Cells["stock_quantity"].Value);
                            int limit = Convert.ToInt32(row.Cells["low_stock_limit"].Value);

                            if (stock <= limit)
                            {
                                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
                            }
                            else if (stock > limit * 2)
                            {
                                row.DefaultCellStyle.BackColor = Color.FromArgb(205, 243, 205);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading in-stock products: {ex.Message}");
            }
        }

        private void LoadOutOfStockProducts()
        {
            string query = @"
                SELECT 
                    product_id, 
                    name, 
                    stock_quantity, 
                    expiry_date
                FROM Product 
                WHERE stock_quantity = 0 AND is_active = 1
                ORDER BY name";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    outOfStock_grid.DataSource = dt;

                    foreach (DataGridViewRow row in outOfStock_grid.Rows)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 204, 203);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading out-of-stock products: {ex.Message}");
            }
        }

        private void LoadExpiringProducts()
        {
            string query = @"
                SELECT 
                    product_id, 
                    name, 
                    stock_quantity, 
                    expiry_date,
                    DATEDIFF(day, GETDATE(), expiry_date) AS days_until_expiry
                FROM Product 
                WHERE expiry_date <= DATEADD(month, 3, GETDATE()) 
                AND expiry_date > GETDATE()
                AND is_active = 1
                ORDER BY expiry_date ASC";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    expiring_grid.DataSource = dt;

                    foreach (DataGridViewRow row in expiring_grid.Rows)
                    {
                        if (row.Cells["days_until_expiry"] != null)
                        {
                            int days = Convert.ToInt32(row.Cells["days_until_expiry"].Value);

                            if (days <= 30)
                            {
                                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 204, 203);
                            }
                            else if (days <= 60)
                            {
                                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
                            }
                            else if (days <= 90)
                            {
                                row.DefaultCellStyle.BackColor = Color.FromArgb(205, 243, 243);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading expiring products: {ex.Message}");
            }
        }

        private void LoadDiscountedProducts()
        {
            string query = @"
                SELECT 
                    ISNULL(p.product_id, 0) AS product_id,
                    ISNULL(p.name, 'Unknown Product') AS name,
                    ISNULL(p.price, 0) AS price,
                    ISNULL(d.discount_percentage, 0) AS discount_percentage,
                    ISNULL(p.price * (1 - ISNULL(d.discount_percentage, 0) / 100), p.price) AS discounted_price,
                    d.end_date,
                    DATEDIFF(day, GETDATE(), ISNULL(d.end_date, GETDATE())) AS days_remaining
                FROM Product p
                LEFT JOIN Discount d ON p.product_id = d.product_id
                WHERE p.is_active = 1
                AND (d.end_date >= GETDATE() OR d.end_date IS NULL)
                ORDER BY ISNULL(d.discount_percentage, 0) DESC";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DataTable filteredDt = new DataTable();
                    filteredDt = dt.Clone();

                    foreach (DataRow row in dt.Rows)
                    {
                        decimal discount = Convert.ToDecimal(row["discount_percentage"]);
                        if (discount > 0)
                        {
                            filteredDt.ImportRow(row);
                        }
                    }

                    discounted_grid.DataSource = filteredDt;

                    if (filteredDt.Rows.Count == 0)
                    {
                        // If no discounted products, show a messages
                        discounted_grid.Rows.Clear();
                        discounted_grid.Columns.Clear();
                        discounted_grid.Columns.Add("Message", "Message");
                        discounted_grid.Rows.Add("No products with active discounts found.");
                        discounted_grid.Columns[0].Width = 300;
                    }
                    else
                    {
                        // Format the grid
                        if (discounted_grid.Columns["product_id"] != null)
                            discounted_grid.Columns["product_id"].Visible = false;
                        if (discounted_grid.Columns["name"] != null)
                            discounted_grid.Columns["name"].HeaderText = "Product";
                        if (discounted_grid.Columns["price"] != null)
                        {
                            discounted_grid.Columns["price"].HeaderText = "Original Price";
                            discounted_grid.Columns["price"].DefaultCellStyle.Format = "F2";
                        }
                        if (discounted_grid.Columns["discount_percentage"] != null)
                        {
                            discounted_grid.Columns["discount_percentage"].HeaderText = "Discount %";
                            discounted_grid.Columns["discount_percentage"].DefaultCellStyle.Format = "0.##'%'";
                        }
                        if (discounted_grid.Columns["discounted_price"] != null)
                        {
                            discounted_grid.Columns["discounted_price"].HeaderText = "Discounted Price";
                            discounted_grid.Columns["discounted_price"].DefaultCellStyle.Format = "F2";
                        }
                        if (discounted_grid.Columns["end_date"] != null)
                            discounted_grid.Columns["end_date"].HeaderText = "End Date";
                        if (discounted_grid.Columns["days_remaining"] != null)
                            discounted_grid.Columns["days_remaining"].HeaderText = "Days Left";

                        foreach (DataGridViewRow row in discounted_grid.Rows)
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(205, 243, 243);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading discounted products: {ex.Message}");
            }
        }
        #endregion

        #region Recent Orders
        private void LoadRecentOrders()
        {
            try
            {
                string fallbackQuery = @"
                SELECT TOP 10
                    order_id,
                    CAST(customer_id AS VARCHAR) AS customer_name,
                    order_date,
                    total_amount,
                    order_status,
                    payment_status
                FROM [Order]
                ORDER BY order_date DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(fallbackQuery, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    recent_orders_grid.DataSource = dt;
                    FormatOrdersGrid();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading recent orders: {ex.Message}");
            }
        }

        private void FormatOrdersGrid()
        {
            try
            {
                if (recent_orders_grid.Columns.Count == 0) return;

                if (recent_orders_grid.Columns["order_id"] != null)
                    recent_orders_grid.Columns["order_id"].HeaderText = "Order ID";
                if (recent_orders_grid.Columns["customer_name"] != null)
                    recent_orders_grid.Columns["customer_name"].HeaderText = "Customer";
                if (recent_orders_grid.Columns["order_date"] != null)
                    recent_orders_grid.Columns["order_date"].HeaderText = "Date";
                if (recent_orders_grid.Columns["total_amount"] != null)
                {
                    recent_orders_grid.Columns["total_amount"].HeaderText = "Total";
                    recent_orders_grid.Columns["total_amount"].DefaultCellStyle.Format = "F2";
                }
                if (recent_orders_grid.Columns["order_status"] != null)
                    recent_orders_grid.Columns["order_status"].HeaderText = "Status";
                if (recent_orders_grid.Columns["payment_status"] != null)
                    recent_orders_grid.Columns["payment_status"].HeaderText = "Payment";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error formatting orders grid: {ex.Message}");
            }
        }
        #endregion

        #region Reports
        private void LoadReportsSection()
        {
            LoadSalesReport();
            LoadStockReport();
        }

        private void LoadSalesReport()
        {
            string query = @"
                SELECT 
                    YEAR(order_date) AS Year,
                    MONTH(order_date) AS Month,
                    COUNT(*) AS TotalOrders,
                    ISNULL(SUM(total_amount), 0) AS TotalSales
                FROM [Order]
                WHERE order_status IN ('delivered', 'ready_for_pickup') 
                AND payment_status = 'paid'
                GROUP BY YEAR(order_date), MONTH(order_date)
                ORDER BY Year DESC, Month DESC";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    sales_grid.DataSource = dt;

                    foreach (DataGridViewRow row in sales_grid.Rows)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading sales report: {ex.Message}");
            }
        }

        private void LoadStockReport()
        {
            string query = @"
                SELECT 
                    category_name,
                    COUNT(*) AS ProductCount,
                    ISNULL(SUM(stock_quantity), 0) AS TotalStock,
                    ISNULL(SUM(CASE WHEN stock_quantity <= low_stock_limit THEN 1 ELSE 0 END), 0) AS LowStockItems
                FROM Product p
                INNER JOIN Category c ON p.category_id = c.category_id
                WHERE p.is_active = 1
                GROUP BY category_name
                ORDER BY category_name";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    stock_report_grid.DataSource = dt;

                    foreach (DataGridViewRow row in stock_report_grid.Rows)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(240, 248, 240);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading stock report: {ex.Message}");
            }
        }

        private void exportSalesReportBtn_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv|Excel files (*.xlsx)|*.xlsx";
                saveFileDialog.Title = "Export Sales Report";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportDataGridViewToCSV(sales_grid, saveFileDialog.FileName);
                    MessageBox.Show("Sales report exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting sales report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exportStockReportBtn_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv|Excel files (*.xlsx)|*.xlsx";
                saveFileDialog.Title = "Export Stock Report";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportDataGridViewToCSV(stock_report_grid, saveFileDialog.FileName);
                    MessageBox.Show("Stock report exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting stock report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exportOrdersBtn_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv|Excel files (*.xlsx)|*.xlsx";
                saveFileDialog.Title = "Export Orders";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportDataGridViewToCSV(recent_orders_grid, saveFileDialog.FileName);
                    MessageBox.Show("Orders exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting orders: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportDataGridViewToCSV(DataGridView dgv, string filePath)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            // Add headers
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                sb.Append(dgv.Columns[i].HeaderText);
                if (i < dgv.Columns.Count - 1)
                    sb.Append(",");
            }
            sb.AppendLine();

            // Add rows
            foreach (DataGridViewRow row in dgv.Rows)
            {
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    string cellValue = row.Cells[i].Value?.ToString() ?? "";
                    cellValue = cellValue.Replace(",", ";");
                    sb.Append(cellValue);
                    if (i < dgv.Columns.Count - 1)
                        sb.Append(",");
                }
                sb.AppendLine();
            }

            System.IO.File.WriteAllText(filePath, sb.ToString());
        }
        #endregion

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (refreshTimer != null)
            {
                refreshTimer.Stop();
                refreshTimer.Dispose();
            }
        }

        private void refresh_btn_Click(object sender, EventArgs e)
        {
            refresh_btn.Enabled = false;
            LoadDashboard();

            System.Windows.Forms.Timer tempTimer = new System.Windows.Forms.Timer();
            tempTimer.Interval = 2000;
            tempTimer.Tick += (s, ev) =>
            {
                refresh_btn.Enabled = true;
                tempTimer.Stop();
                tempTimer.Dispose();
            };
            tempTimer.Start();
        }
    }
}