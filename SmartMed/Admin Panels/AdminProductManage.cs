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
    public partial class AdminProductManage : Form
    {
        private string connectionString;

        public AdminProductManage()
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

            LoadProducts();
        }

        #region Load Products
        public void LoadProducts()
        {
            try
            {
                string query = @"
                    SELECT 
                        p.product_id,
                        p.name,
                        p.generic_name,
                        ISNULL(c.category_name, 'No Category') AS category_name,
                        p.price,
                        p.stock_quantity,
                        p.low_stock_limit,
                        p.prescription_required,
                        p.expiry_date,
                        p.is_active,
                        p.created_at,
                        CASE 
                            WHEN d.discount_id IS NOT NULL AND d.end_date >= GETDATE() THEN 'Yes'
                            ELSE 'No'
                        END AS has_discount
                    FROM Product p
                    LEFT JOIN Category c ON p.category_id = c.category_id
                    LEFT JOIN Discount d ON p.product_id = d.product_id AND d.end_date >= GETDATE()
                    ORDER BY p.product_id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    product_management_table.DataSource = dt;
                    FormatDataGridView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView()
        {
            if (product_management_table.Columns.Count > 0)
            {
                if (product_management_table.Columns["product_id"] != null)
                    product_management_table.Columns["product_id"].HeaderText = "ID";
                if (product_management_table.Columns["name"] != null)
                    product_management_table.Columns["name"].HeaderText = "Name";
                if (product_management_table.Columns["generic_name"] != null)
                    product_management_table.Columns["generic_name"].HeaderText = "Generic Name";
                if (product_management_table.Columns["category_name"] != null)
                    product_management_table.Columns["category_name"].HeaderText = "Category";
                if (product_management_table.Columns["price"] != null)
                    product_management_table.Columns["price"].HeaderText = "Price";
                if (product_management_table.Columns["stock_quantity"] != null)
                    product_management_table.Columns["stock_quantity"].HeaderText = "Stock";
                if (product_management_table.Columns["low_stock_limit"] != null)
                    product_management_table.Columns["low_stock_limit"].HeaderText = "Low Stock Limit";
                if (product_management_table.Columns["prescription_required"] != null)
                    product_management_table.Columns["prescription_required"].HeaderText = "Prescription";
                if (product_management_table.Columns["expiry_date"] != null)
                    product_management_table.Columns["expiry_date"].HeaderText = "Expiry Date";
                if (product_management_table.Columns["is_active"] != null)
                    product_management_table.Columns["is_active"].HeaderText = "Active";
                if (product_management_table.Columns["created_at"] != null)
                    product_management_table.Columns["created_at"].HeaderText = "Created At";
                if (product_management_table.Columns["has_discount"] != null)
                    product_management_table.Columns["has_discount"].HeaderText = "Discount";

                // Format price column
                if (product_management_table.Columns["price"] != null)
                {
                    product_management_table.Columns["price"].DefaultCellStyle.Format = "C2";
                }

                // Format expiry date
                if (product_management_table.Columns["expiry_date"] != null)
                {
                    product_management_table.Columns["expiry_date"].DefaultCellStyle.Format = "dd-MM-yyyy";
                }

                // Convert prescription_required boolean to Yes/No
                if (product_management_table.Columns["prescription_required"] != null)
                {
                    foreach (DataGridViewRow row in product_management_table.Rows)
                    {
                        if (row.Cells["prescription_required"].Value != null && row.Cells["prescription_required"].Value != DBNull.Value)
                        {
                            try
                            {
                                int presValue = Convert.ToInt32(row.Cells["prescription_required"].Value);
                                row.Cells["prescription_required"].Value = presValue == 1 ? "Yes" : "No";
                            }
                            catch
                            {
                                try
                                {
                                    bool isPrescription = Convert.ToBoolean(row.Cells["prescription_required"].Value);
                                    row.Cells["prescription_required"].Value = isPrescription ? "Yes" : "No";
                                }
                                catch
                                {
                                    // If all fails, leave as is
                                }
                            }
                        }
                    }
                }

                // Convert is_active boolean to Yes/No
                if (product_management_table.Columns["is_active"] != null)
                {
                    foreach (DataGridViewRow row in product_management_table.Rows)
                    {
                        if (row.Cells["is_active"].Value != null && row.Cells["is_active"].Value != DBNull.Value)
                        {
                            try
                            {
                                int activeValue = Convert.ToInt32(row.Cells["is_active"].Value);
                                row.Cells["is_active"].Value = activeValue == 1 ? "Yes" : "No";
                            }
                            catch
                            {
                                try
                                {
                                    bool isActive = Convert.ToBoolean(row.Cells["is_active"].Value);
                                    row.Cells["is_active"].Value = isActive ? "Yes" : "No";
                                }
                                catch
                                {
                                    // If all fails, leave as is
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region Search and Filter
        private void search_btn_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = search_textbox.Text.Trim();
                string selectedCategory = filter_combobox.SelectedItem?.ToString() ?? "";

                string query = @"
                    SELECT 
                        p.product_id,
                        p.name,
                        p.generic_name,
                        c.category_name,
                        p.price,
                        p.stock_quantity,
                        p.low_stock_limit,
                        p.prescription_required,
                        p.expiry_date,
                        p.is_active,
                        p.created_at,
                        CASE 
                            WHEN d.discount_id IS NOT NULL AND d.end_date >= GETDATE() THEN 'Yes'
                            ELSE 'No'
                        END AS has_discount
                    FROM Product p
                    LEFT JOIN Category c ON p.category_id = c.category_id
                    LEFT JOIN Discount d ON p.product_id = d.product_id AND d.end_date >= GETDATE()
                    WHERE p.is_active = 1";

                List<SqlParameter> parameters = new List<SqlParameter>();

                // Add search condition
                if (!string.IsNullOrEmpty(searchText))
                {
                    query += @" AND (
                        p.name LIKE @search 
                        OR p.generic_name LIKE @search 
                        OR p.details LIKE @search
                    )";
                    parameters.Add(new SqlParameter("@search", $"%{searchText}%"));
                }

                // Add filter condition
                if (!string.IsNullOrEmpty(selectedCategory))
                {
                    query += " AND c.category_name = @category";
                    parameters.Add(new SqlParameter("@category", selectedCategory));
                }

                query += " ORDER BY p.product_id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    product_management_table.DataSource = dt;
                    FormatDataGridView();

                    // Show result count
                    int count = dt.Rows.Count;
                    if (count == 0)
                    {
                        MessageBox.Show("No products found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clear_btn_Click(object sender, EventArgs e)
        {
            search_textbox.Text = "";
            filter_combobox.SelectedIndex = -1;
            LoadProducts();
        }
        #endregion

        #region Add and Edit Products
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

        private void add_btn_Click(object sender, EventArgs e)
        {
            ProductAdd productAdd = new ProductAdd();
            OpenUserControl(productAdd);
        }

        private void edit_btn_Click(object sender, EventArgs e)
        {
           ProductEdit productEdit = new ProductEdit();
           OpenUserControl(productEdit);
        }
        #endregion

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            // Refresh the table when returning to this form
            if (!this.Controls.ContainsKey("ProductAdd") && !this.Controls.ContainsKey("ProductEdit"))
            {
                LoadProducts();
            }
        }
    }
}
