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

namespace SmartMed.Cards
{
    public partial class ProductEdit : UserControl
    {
        private string connectionString;
        private int selectedProductId;
        private byte[] selectedImageBytes = null;
        private int currentAdminId;

        public ProductEdit()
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
            this.productid_combobox.SelectedIndexChanged += productid_combobox_SelectedIndexChanged;

            LoadProductIds();
        }

        public void SetProductId(int productId)
        {
            selectedProductId = productId;

            // Select the product in the combobox
            for (int i = 0; i < productid_combobox.Items.Count; i++)
            {
                string item = productid_combobox.Items[i].ToString();
                if (item.StartsWith(productId.ToString()))
                {
                    productid_combobox.SelectedIndex = i;
                    break;
                }
            }

            LoadProductData(productId);
            LoadDiscountData(productId);
        }

        private void close_btn_Click(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }

        #region Load Products
        private void LoadProductIds()
        {
            try
            {
                string query = @"
                    SELECT product_id, name, generic_name 
                    FROM Product 
                    WHERE is_active = 1
                    ORDER BY product_id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    productid_combobox.Items.Clear();
                    while (reader.Read())
                    {
                        int productId = Convert.ToInt32(reader["product_id"]);
                        string name = reader["name"].ToString();
                        string genericName = reader["generic_name"].ToString();

                        string displayText = $"{productId} - {name} ({genericName})";
                        productid_combobox.Items.Add(displayText);
                    }
                    reader.Close();

                    if (productid_combobox.Items.Count > 0)
                    {
                        productid_combobox.SelectedIndex = 0;
                    }
                    else
                    {
                        MessageBox.Show("No products found in the system.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void productid_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (productid_combobox.SelectedIndex < 0)
                return;

            string selectedItem = productid_combobox.SelectedItem.ToString();
            string[] parts = selectedItem.Split(new[] { " - " }, StringSplitOptions.None);
            if (parts.Length > 0 && int.TryParse(parts[0], out int productId))
            {
                selectedProductId = productId;
                LoadProductData(productId);
            }
        }

        private void LoadProductData(int productId)
        {
            try
            {
                string query = @"
                    SELECT 
                        name,
                        generic_name,
                        category_id,
                        image,
                        details,
                        price,
                        dosage,
                        manufacturer,
                        stock_quantity,
                        low_stock_limit,
                        prescription_required,
                        expiry_date
                    FROM Product
                    WHERE product_id = @productId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", productId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        name_textbox.Text = reader["name"].ToString();
                        generic_name_textbox.Text = reader["generic_name"].ToString();
                        price_textbox.Text = Convert.ToDecimal(reader["price"]).ToString("F2");
                        dosage_textbox.Text = reader["dosage"].ToString();
                        manufacturer_textbox.Text = reader["manufacturer"].ToString();
                        details_textbox.Text = reader["details"].ToString();
                        stock_quantity_textbox.Text = reader["stock_quantity"].ToString();
                        low_stock_textbox.Text = reader["low_stock_limit"].ToString();
                        expiry_datepicker.Value = Convert.ToDateTime(reader["expiry_date"]);

                        // Load image
                        if (reader["image"] != DBNull.Value)
                        {
                            byte[] imageBytes = (byte[])reader["image"];
                            image_picbox.Image = ByteArrayToImage(imageBytes);
                            image_picbox.SizeMode = PictureBoxSizeMode.Zoom;
                            selectedImageBytes = imageBytes;
                        }
                        else
                        {
                            image_picbox.Image = null;
                            selectedImageBytes = null;
                        }

                        // Set category
                        int categoryId = Convert.ToInt32(reader["category_id"]);
                        SetCategory(categoryId);

                        // Set prescription required
                        int presValue = Convert.ToInt32(reader["prescription_required"]);
                        pres_yes_checkbox.Checked = (presValue == 1);
                        pres_no_checkbox.Checked = (presValue != 1);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading product data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDiscountData(int productId)
        {
            try
            {
                string query = @"
                    SELECT 
                        discount_id,
                        discount_percentage,
                        start_date,
                        end_date,
                        description
                    FROM Discount
                    WHERE product_id = @productId
                    AND end_date >= GETDATE()";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", productId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        percentage_textbox.Text = reader["discount_percentage"].ToString();
                        startdate_datepicker.Value = Convert.ToDateTime(reader["start_date"]);
                        enddate_datepicker.Value = Convert.ToDateTime(reader["end_date"]);
                        description_textbox.Text = reader["description"].ToString();
                    }
                    else
                    {
                        // No discount found, set defaults
                        percentage_textbox.Text = "0";
                        startdate_datepicker.Value = DateTime.Now;
                        enddate_datepicker.Value = DateTime.Now.AddMonths(1);
                        description_textbox.Text = "";
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                // No discount found, set defaults
                percentage_textbox.Text = "0";
                startdate_datepicker.Value = DateTime.Now;
                enddate_datepicker.Value = DateTime.Now.AddMonths(1);
                description_textbox.Text = "";
                Console.WriteLine($"Error loading discount data: {ex.Message}");
            }
        }

        private void SetCategory(int categoryId)
        {
            // Get category name from ID
            string query = "SELECT category_name FROM Category WHERE category_id = @categoryId";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@categoryId", categoryId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    string categoryName = result.ToString();
                    int index = category_combobox.FindStringExact(categoryName);
                    if (index >= 0)
                    {
                        category_combobox.SelectedIndex = index;
                    }
                }
            }
        }
        #endregion

        #region Image Handling
        private void add_image_btn_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select Product Image";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All Files|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Display image
                        image_picbox.Image = Image.FromFile(openFileDialog.FileName);
                        image_picbox.SizeMode = PictureBoxSizeMode.Zoom;

                        // Convert to byte array for database
                        selectedImageBytes = ImageToByteArray(image_picbox.Image);

                        MessageBox.Show("Image loaded successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private byte[] ImageToByteArray(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private Image ByteArrayToImage(byte[] byteArray)
        {
            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms);
            }
        }
        #endregion

        #region Prescription Checkboxes
        private void PrescriptionCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox == null || !checkBox.Checked) return;

            if (checkBox == pres_yes_checkbox)
            {
                pres_no_checkbox.Checked = false;
            }
            else if (checkBox == pres_no_checkbox)
            {
                pres_yes_checkbox.Checked = false;
            }
        }

        private bool IsPrescriptionRequired()
        {
            return pres_yes_checkbox.Checked;
        }
        #endregion

        #region Update Product
        private void update_btn_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0)
            {
                MessageBox.Show("Please select a product to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate inputs
            if (string.IsNullOrWhiteSpace(name_textbox.Text))
            {
                MessageBox.Show("Please enter a product name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                name_textbox.Focus();
                return;
            }

            if (category_combobox.SelectedItem == null)
            {
                MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                category_combobox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(price_textbox.Text))
            {
                MessageBox.Show("Please enter a price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                price_textbox.Focus();
                return;
            }

            if (!decimal.TryParse(price_textbox.Text, out decimal price))
            {
                MessageBox.Show("Please enter a valid price (e.g., 19.99).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                price_textbox.Focus();
                price_textbox.SelectAll();
                return;
            }

            if (price < 0)
            {
                MessageBox.Show("Price cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                price_textbox.Focus();
                price_textbox.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(stock_quantity_textbox.Text))
            {
                MessageBox.Show("Please enter stock quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                stock_quantity_textbox.Focus();
                return;
            }

            if (!int.TryParse(stock_quantity_textbox.Text, out int stockQuantity))
            {
                MessageBox.Show("Please enter a valid stock quantity (e.g., 100).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                stock_quantity_textbox.Focus();
                stock_quantity_textbox.SelectAll();
                return;
            }

            if (stockQuantity < 0)
            {
                MessageBox.Show("Stock quantity cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                stock_quantity_textbox.Focus();
                stock_quantity_textbox.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(low_stock_textbox.Text))
            {
                MessageBox.Show("Please enter a low stock limit.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                low_stock_textbox.Focus();
                return;
            }

            if (!int.TryParse(low_stock_textbox.Text, out int lowStockLimit))
            {
                MessageBox.Show("Please enter a valid low stock limit (e.g., 10).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                low_stock_textbox.Focus();
                low_stock_textbox.SelectAll();
                return;
            }

            if (lowStockLimit < 0)
            {
                MessageBox.Show("Low stock limit cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                low_stock_textbox.Focus();
                low_stock_textbox.SelectAll();
                return;
            }

            if (!string.IsNullOrWhiteSpace(percentage_textbox.Text))
            {
                if (!decimal.TryParse(percentage_textbox.Text, out decimal discountPercent) || discountPercent < 0 || discountPercent > 100)
                {
                    MessageBox.Show("Please enter a valid discount percentage (0-100).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    percentage_textbox.Focus();
                    percentage_textbox.SelectAll();
                    return;
                }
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
                            int categoryId = GetCategoryId(category_combobox.SelectedItem.ToString());

                            // Update Product
                            string updateQuery = @"
                    UPDATE Product 
                    SET 
                        name = @name,
                        generic_name = @genericName,
                        category_id = @categoryId,
                        details = @details,
                        price = @price,
                        dosage = @dosage,
                        manufacturer = @manufacturer,
                        stock_quantity = @stockQuantity,
                        low_stock_limit = @lowStockLimit,
                        prescription_required = @prescriptionRequired,
                        expiry_date = @expiryDate,
                        updated_at = GETDATE()";

                            if (selectedImageBytes != null && selectedImageBytes.Length > 0)
                            {
                                updateQuery += ", image = @image";
                            }

                            updateQuery += " WHERE product_id = @productId";

                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn, transaction))
                            {
                                updateCmd.Parameters.AddWithValue("@name", name_textbox.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@genericName", generic_name_textbox.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@categoryId", categoryId);
                                updateCmd.Parameters.AddWithValue("@details", details_textbox.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@price", price);
                                updateCmd.Parameters.AddWithValue("@dosage", dosage_textbox.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@manufacturer", manufacturer_textbox.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@stockQuantity", stockQuantity);
                                updateCmd.Parameters.AddWithValue("@lowStockLimit", lowStockLimit);
                                updateCmd.Parameters.AddWithValue("@prescriptionRequired", IsPrescriptionRequired() ? 1 : 0);
                                updateCmd.Parameters.AddWithValue("@expiryDate", expiry_datepicker.Value);
                                updateCmd.Parameters.AddWithValue("@productId", selectedProductId);

                                if (selectedImageBytes != null && selectedImageBytes.Length > 0)
                                {
                                    updateCmd.Parameters.AddWithValue("@image", selectedImageBytes);
                                }

                                updateCmd.ExecuteNonQuery();
                            }

                            // Handle Discount
                            decimal discountPercent = 0;
                            if (!string.IsNullOrWhiteSpace(percentage_textbox.Text))
                            {
                                discountPercent = Convert.ToDecimal(percentage_textbox.Text);
                            }

                            // Check if discount already exists
                            string checkDiscountQuery = "SELECT COUNT(*) FROM Discount WHERE product_id = @productId";
                            using (SqlCommand checkCmd = new SqlCommand(checkDiscountQuery, conn, transaction))
                            {
                                checkCmd.Parameters.AddWithValue("@productId", selectedProductId);
                                int count = (int)checkCmd.ExecuteScalar();

                                if (discountPercent > 0)
                                {
                                    if (startdate_datepicker.Value >= enddate_datepicker.Value)
                                    {
                                        MessageBox.Show("Start date must be before end date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        transaction.Rollback();
                                        return;
                                    }

                                    if (count > 0)
                                    {
                                        string updateDiscountQuery = @"
                                            UPDATE Discount 
                                            SET 
                                                discount_percentage = @discountPercent,
                                                start_date = @startDate,
                                                end_date = @endDate,
                                                description = @description
                                            WHERE product_id = @productId";

                                        using (SqlCommand discountCmd = new SqlCommand(updateDiscountQuery, conn, transaction))
                                        {
                                            discountCmd.Parameters.AddWithValue("@discountPercent", discountPercent);
                                            discountCmd.Parameters.AddWithValue("@startDate", startdate_datepicker.Value);
                                            discountCmd.Parameters.AddWithValue("@endDate", enddate_datepicker.Value);
                                            discountCmd.Parameters.AddWithValue("@description", description_textbox.Text.Trim());
                                            discountCmd.Parameters.AddWithValue("@productId", selectedProductId);
                                            discountCmd.ExecuteNonQuery();
                                        }
                                    }
                                    else
                                    {
                                        // Insert new discount
                                        string insertDiscountQuery = @"
                                            INSERT INTO Discount 
                                            (product_id, discount_percentage, start_date, end_date, description, created_by) 
                                            VALUES 
                                            (@productId, @discountPercent, @startDate, @endDate, @description, @createdBy)";

                                        using (SqlCommand insertCmd = new SqlCommand(insertDiscountQuery, conn, transaction))
                                        {
                                            insertCmd.Parameters.AddWithValue("@productId", selectedProductId);
                                            insertCmd.Parameters.AddWithValue("@discountPercent", discountPercent);
                                            insertCmd.Parameters.AddWithValue("@startDate", startdate_datepicker.Value);
                                            insertCmd.Parameters.AddWithValue("@endDate", enddate_datepicker.Value);
                                            insertCmd.Parameters.AddWithValue("@description", description_textbox.Text.Trim());
                                            insertCmd.Parameters.AddWithValue("@createdBy", currentAdminId);
                                            insertCmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                                else
                                {
                                    // Remove discount if exists and percentage is 0
                                    if (count > 0)
                                    {
                                        string deleteDiscountQuery = "DELETE FROM Discount WHERE product_id = @productId";
                                        using (SqlCommand deleteCmd = new SqlCommand(deleteDiscountQuery, conn, transaction))
                                        {
                                            deleteCmd.Parameters.AddWithValue("@productId", selectedProductId);
                                            deleteCmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }

                            transaction.Commit();

                            MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            RefreshParentTable();
                            LoadProductData(selectedProductId);
                            LoadDiscountData(selectedProductId);

                            if (this.Parent != null)
                            {
                                this.Parent.Controls.Remove(this);
                                this.Dispose();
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
                MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetCategoryId(string categoryName)
        {
            string query = "SELECT category_id FROM Category WHERE category_name = @categoryName";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@categoryName", categoryName);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
                return 1;
            }
        }
        #endregion

        #region Delete Product
        private void delete_btn_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0)
            {
                MessageBox.Show("Please select a product to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to permanently delete this product?\n\nProduct ID: {selectedProductId}\nName: {name_textbox.Text}\n\nThis action cannot be undone!",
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
                            string deleteDiscountQuery = "DELETE FROM Discount WHERE product_id = @productId";
                            using (SqlCommand cmd = new SqlCommand(deleteDiscountQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@productId", selectedProductId);
                                cmd.ExecuteNonQuery();
                            }

                            string deleteCartItemsQuery = "DELETE FROM CartItem WHERE product_id = @productId";
                            using (SqlCommand cmd = new SqlCommand(deleteCartItemsQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@productId", selectedProductId);
                                cmd.ExecuteNonQuery();
                            }

                            string deleteOrderItemsQuery = "DELETE FROM OrderItem WHERE product_id = @productId";
                            using (SqlCommand cmd = new SqlCommand(deleteOrderItemsQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@productId", selectedProductId);
                                cmd.ExecuteNonQuery();
                            }

                            string deleteFeedbackQuery = "DELETE FROM Feedback WHERE product_id = @productId";
                            using (SqlCommand cmd = new SqlCommand(deleteFeedbackQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@productId", selectedProductId);
                                cmd.ExecuteNonQuery();
                            }

                            string deleteProductQuery = "DELETE FROM Product WHERE product_id = @productId";
                            using (SqlCommand cmd = new SqlCommand(deleteProductQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@productId", selectedProductId);
                                int rowsAffected = cmd.ExecuteNonQuery();

                                if (rowsAffected == 0)
                                {
                                    MessageBox.Show("Product not found. It may have been already deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    transaction.Rollback();
                                    return;
                                }
                            }

                            transaction.Commit();

                            MessageBox.Show("Product permanently deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                                MessageBox.Show("Cannot delete this product because it has related records (orders, cart items, etc.).\n\nPlease remove all references first.",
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
                MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        private void RefreshParentTable()
        {
            Control parent = this.Parent;
            while (parent != null)
            {
                if (parent is Admin_Panels.AdminProductManage adminProductManage)
                {
                    var method = adminProductManage.GetType().GetMethod("LoadProducts");
                    if (method != null)
                    {
                        method.Invoke(adminProductManage, null);
                    }
                    break;
                }
                parent = parent.Parent;
            }
        }

        private void name_lbl_Click(object sender, EventArgs e)
        {

        }

        private void name_textbox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}