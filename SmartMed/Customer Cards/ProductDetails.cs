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
    public partial class ProductDetails : UserControl
    {
        private string connectionString;
        private int productId;
        private int currentUserId;
        private decimal discountPercentage = 0;

        public ProductDetails(int productId)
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
            this.productId = productId;
            this.currentUserId = SessionManager.CurrentUserId;

            LoadProductDetails();
            LoadReviews();
        }

        #region Load Product Details
        private void LoadProductDetails()
        {
            try
            {
                string query = @"
                    SELECT 
                        p.name,
                        p.generic_name,
                        p.dosage,
                        p.price,
                        p.details,
                        p.image,
                        c.category_name,
                        d.discount_percentage,
                        d.end_date
                    FROM Product p
                    LEFT JOIN Category c ON p.category_id = c.category_id
                    LEFT JOIN Discount d ON p.product_id = d.product_id AND d.end_date >= GETDATE()
                    WHERE p.product_id = @productId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", productId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        title_lbl.Text = reader["name"].ToString();
                        generic_name.Text = reader["generic_name"]?.ToString() ?? "N/A";
                        dosage.Text = reader["dosage"]?.ToString() ?? "N/A";
                        details_textbox.Text = reader["details"]?.ToString() ?? "";

                        decimal originalPrice = Convert.ToDecimal(reader["price"]);

                        // Check for discount
                        if (reader["discount_percentage"] != DBNull.Value)
                        {
                            discountPercentage = Convert.ToDecimal(reader["discount_percentage"]);
                            DateTime endDate = Convert.ToDateTime(reader["end_date"]);

                            // Only apply discount if end date is in the future
                            if (endDate >= DateTime.Now)
                            {
                                decimal discountedPrice = originalPrice - (originalPrice * (discountPercentage / 100));
                                price.Text = discountedPrice.ToString("F2");
                                price.ForeColor = Color.DarkRed;
                            }
                            else
                            {
                                price.Text = originalPrice.ToString("F2");
                                price.ForeColor = Color.Black;
                            }
                        }
                        else
                        {
                            price.Text = originalPrice.ToString("F2");
                            price.ForeColor = Color.Black;
                        }

                        // Load image
                        if (reader["image"] != DBNull.Value)
                        {
                            try
                            {
                                byte[] imageData = (byte[])reader["image"];
                                using (MemoryStream ms = new MemoryStream(imageData))
                                {
                                    product_image.Image = Image.FromStream(ms);
                                    product_image.SizeMode = PictureBoxSizeMode.Zoom;
                                }
                            }
                            catch
                            {
                                product_image.Image = null;
                                product_image.BackColor = Color.LightGray;
                            }
                        }
                        else
                        {
                            product_image.Image = null;
                            product_image.BackColor = Color.LightGray;
                        }
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading product details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Load Reviews
        private void LoadReviews()
        {
            try
            {
                string query = @"
                    SELECT 
                        f.rating,
                        f.comment,
                        f.created_at,
                        u.first_name + ' ' + u.last_name AS customer_name
                    FROM Feedback f
                    LEFT JOIN Customer c ON f.customer_id = c.customer_id
                    LEFT JOIN [Users] u ON c.user_id = u.user_id
                    WHERE f.product_id = @productId
                    ORDER BY f.created_at DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", productId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    review_panel.Controls.Clear();

                    if (!reader.HasRows)
                    {
                        Label noReviews = new Label();
                        noReviews.Text = "No reviews yet. Be the first to review!";
                        noReviews.Font = new Font("Segoe UI", 10F);
                        noReviews.ForeColor = Color.Gray;
                        noReviews.Dock = DockStyle.Fill;
                        noReviews.TextAlign = ContentAlignment.MiddleCenter;
                        review_panel.Controls.Add(noReviews);
                        reader.Close();
                        return;
                    }

                    int yPosition = 5;

                    while (reader.Read())
                    {
                        int rating = Convert.ToInt32(reader["rating"]);
                        string comment = reader["comment"]?.ToString() ?? "";
                        DateTime createdAt = Convert.ToDateTime(reader["created_at"]);
                        string customerName = reader["customer_name"].ToString();

                        Review reviewCard = new Review();
                        reviewCard.SetReviewData(customerName, rating, comment, createdAt);
                        reviewCard.Location = new Point(5, yPosition);
                        reviewCard.Width = review_panel.Width - 10;

                        review_panel.Controls.Add(reviewCard);
                        yPosition += reviewCard.Height + 10;
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reviews: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Add to Cart
        private void add_cart_btn_Click(object sender, EventArgs e)
        {
            try
            {
                int customerId = GetCustomerId();

                if (customerId == 0)
                {
                    MessageBox.Show("Unable to identify your customer account. Please contact support.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Check if product is already in cart
                if (CheckProductInCart(customerId))
                {
                    MessageBox.Show("This product is already in your cart.", "Already in Cart",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Add to cart
                AddToCart(customerId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding to cart: {ex.Message}", "Error",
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

        private bool CheckProductInCart(int customerId)
        {
            try
            {
                // Get cart ID
                string getCartQuery = "SELECT cart_id FROM Cart WHERE customer_id = @customerId";
                int cartId = 0;
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(getCartQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", customerId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        cartId = Convert.ToInt32(result);
                    }
                    else
                    {
                        return false; // No cart exists, so product isn't in cart
                    }
                }

                // Check if product exists in cart items
                string checkQuery = "SELECT COUNT(*) FROM CartItem WHERE cart_id = @cartId AND product_id = @productId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@cartId", cartId);
                    cmd.Parameters.AddWithValue("@productId", productId);
                    conn.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking cart: {ex.Message}");
                return false;
            }
        }

        private void AddToCart(int customerId)
        {
            DialogResult confirm = MessageBox.Show(
                $"Add this product to your cart?",
                "Confirm Add to Cart",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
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
                            // Get or create cart
                            string getCartQuery = "SELECT cart_id FROM Cart WHERE customer_id = @customerId";
                            int cartId = 0;
                            using (SqlCommand cmd = new SqlCommand(getCartQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@customerId", customerId);
                                object result = cmd.ExecuteScalar();
                                if (result != null && result != DBNull.Value)
                                {
                                    cartId = Convert.ToInt32(result);
                                }
                                else
                                {
                                    string createCartQuery = "INSERT INTO Cart (customer_id, created_at, updated_at) VALUES (@customerId, GETDATE(), GETDATE()); SELECT SCOPE_IDENTITY();";
                                    using (SqlCommand createCmd = new SqlCommand(createCartQuery, conn, transaction))
                                    {
                                        createCmd.Parameters.AddWithValue("@customerId", customerId);
                                        cartId = Convert.ToInt32(createCmd.ExecuteScalar());
                                    }
                                }
                            }

                            // Add item to cart
                            string insertQuery = @"
                                INSERT INTO CartItem (cart_id, product_id, quantity, added_at) 
                                VALUES (@cartId, @productId, 1, GETDATE())";

                            using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@cartId", cartId);
                                cmd.Parameters.AddWithValue("@productId", productId);
                                cmd.ExecuteNonQuery();
                            }

                            // Update cart updated_at
                            string updateCartQuery = "UPDATE Cart SET updated_at = GETDATE() WHERE cart_id = @cartId";
                            using (SqlCommand cmd = new SqlCommand(updateCartQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@cartId", cartId);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show("Product added to cart successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            CloseProductDetails();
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
                MessageBox.Show($"Error adding to cart: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        private void CloseProductDetails()
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }
        private void close_btn_Click(object sender, EventArgs e)
        {
            CloseProductDetails();
        }
    }
}
