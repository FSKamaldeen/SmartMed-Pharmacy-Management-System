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
    public partial class CustomerHome : Form
    {
        private string connectionString;
        private int currentUserId;

        public CustomerHome()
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

            LoadCategories();
            LoadProducts();
        }

        #region Load Categories
        private void LoadCategories()
        {
            try
            {
                string query = "SELECT category_name FROM Category ORDER BY category_name";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    filter_combobox.Items.Clear();
                    filter_combobox.Items.Add("All Categories");
                    while (reader.Read())
                    {
                        filter_combobox.Items.Add(reader["category_name"].ToString());
                    }
                    reader.Close();

                    filter_combobox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading categories: {ex.Message}");
            }
        }
        #endregion

        #region Load Products
        public void LoadProducts()
        {
            try
            {
                string query = @"
                    SELECT 
                        p.product_id,
                        p.name,
                        p.price,
                        p.image,
                        p.stock_quantity,
                        p.details,
                        ISNULL(d.discount_percentage, 0) AS discount_percentage
                    FROM Product p
                    LEFT JOIN Discount d ON p.product_id = d.product_id AND d.end_date >= GETDATE()
                    WHERE p.is_active = 1
                    AND p.stock_quantity > 0
                    ORDER BY p.name";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    product_panel.Controls.Clear();

                    if (!reader.HasRows)
                    {
                        Label noProducts = new Label();
                        noProducts.Text = "No products available at the moment.";
                        noProducts.Font = new Font("Segoe UI", 12F);
                        noProducts.ForeColor = Color.Gray;
                        noProducts.Dock = DockStyle.Fill;
                        noProducts.TextAlign = ContentAlignment.MiddleCenter;
                        product_panel.Controls.Add(noProducts);
                        reader.Close();
                        return;
                    }

                    while (reader.Read())
                    {
                        int productId = Convert.ToInt32(reader["product_id"]);
                        string name = reader["name"].ToString();
                        decimal price = Convert.ToDecimal(reader["price"]);
                        byte[] imageData = reader["image"] != DBNull.Value ? (byte[])reader["image"] : null;
                        string details = reader["details"].ToString();
                        decimal discount = reader["discount_percentage"] != DBNull.Value ? Convert.ToDecimal(reader["discount_percentage"]) : 0;

                        // Create product card
                        Product productCard = new Product();
                        productCard.SetProductData(name, price, imageData, details, productId, discount);
                        productCard.Margin = new Padding(10, 10, 10, 10);

                        // Add click event to open product details
                        productCard.Click += (s, ev) => OpenProductDetails(productId);
                        product_panel.Controls.Add(productCard);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenProductDetails(int productId)
        {
            ProductDetails productDetails = new ProductDetails(productId);
            OpenUserControl(productDetails);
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
                        p.price,
                        p.image,
                        p.stock_quantity,
                        p.details
                    FROM Product p
                    LEFT JOIN Category c ON p.category_id = c.category_id
                    WHERE p.is_active = 1
                    AND p.stock_quantity > 0";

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
                if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "All Categories")
                {
                    query += " AND c.category_name = @category";
                    parameters.Add(new SqlParameter("@category", selectedCategory));
                }

                query += " ORDER BY p.name";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    product_panel.Controls.Clear();

                    if (!reader.HasRows)
                    {
                        Label noProducts = new Label();
                        noProducts.Text = "No products found matching your search.";
                        noProducts.Font = new Font("Segoe UI", 12F);
                        noProducts.ForeColor = Color.Gray;
                        noProducts.Dock = DockStyle.Fill;
                        noProducts.TextAlign = ContentAlignment.MiddleCenter;
                        product_panel.Controls.Add(noProducts);
                        reader.Close();
                        return;
                    }

                    while (reader.Read())
                    {
                        int productId = Convert.ToInt32(reader["product_id"]);
                        string name = reader["name"].ToString();
                        decimal price = Convert.ToDecimal(reader["price"]);
                        byte[] imageData = reader["image"] != DBNull.Value ? (byte[])reader["image"] : null;
                        string details = reader["details"].ToString();

                        Product productCard = new Product();
                        productCard.SetProductData(name, price, imageData, details, productId);
                        productCard.Margin = new Padding(10, 10, 10, 10);

                        productCard.Click += (s, ev) => OpenProductDetails(productId);

                        product_panel.Controls.Add(productCard);
                    }

                    reader.Close();

                    // Show result count
                    int count = product_panel.Controls.Count;
                    if (count == 0)
                    {
                        MessageBox.Show("No products found matching your search.", "Search Results",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching products: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clear_btn_Click(object sender, EventArgs e)
        {
            search_textbox.Text = "";
            filter_combobox.SelectedIndex = 0;
            LoadProducts();
        }
        #endregion

        #region Open User Controls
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

        private void notification_btn_Click(object sender, EventArgs e)
        {
            CustomerNotificationsPanel customerNotificationsPanel = new CustomerNotificationsPanel(currentUserId);
            OpenUserControl(customerNotificationsPanel);
        }

        private void product_request_btn_Click(object sender, EventArgs e)
        {
            ProductRequest productRequest = new ProductRequest();
            OpenUserControl(productRequest);
        }

        private void prescription_decode_btn_Click(object sender, EventArgs e)
        {
            PrescriptionDecodeRequest prescriptionDecodeRequest = new PrescriptionDecodeRequest();
            OpenUserControl(prescriptionDecodeRequest);
        }
        #endregion
    }
}