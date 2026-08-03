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
    public partial class ProductAdd : UserControl
    {
        private string connectionString;
        private byte[] selectedImageBytes = null;
        private string selectedImagePath = "";

        public ProductAdd()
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

            expiry_datepicker.Value = DateTime.Now.AddMonths(12);
            low_stock_textbox.Text = "10";
            stock_quantity_textbox.Text = "0";
            pres_no_checkbox.Checked = true;
        }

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
                        selectedImagePath = openFileDialog.FileName;

                        image_picbox.Image = Image.FromFile(selectedImagePath);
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

            // Uncheck the other checkbox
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

        private void add_btn_Click(object sender, EventArgs e)
        {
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

            try
            {
                int categoryId = GetCategoryId(category_combobox.SelectedItem.ToString());

                // Insert new product
                string insertQuery = @"
                    INSERT INTO Product 
                    (name, generic_name, category_id, image, details, price, dosage, manufacturer, stock_quantity, 
                     low_stock_limit, prescription_required, expiry_date, is_active, created_at, updated_at) 
                    VALUES 
                    (@name, @genericName, @categoryId, @image, @details, @price, @dosage, @manufacturer, @stockQuantity, 
                     @lowStockLimit, @prescriptionRequired, @expiryDate, 1, GETDATE(), GETDATE())";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@genericName", generic_name_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@categoryId", categoryId);

                    // Handle image
                    if (selectedImageBytes != null && selectedImageBytes.Length > 0)
                    {
                        cmd.Parameters.AddWithValue("@image", selectedImageBytes);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@image", DBNull.Value);
                    }

                    cmd.Parameters.AddWithValue("@details", details_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@dosage", dosage_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@manufacturer", manufacturer_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@prescriptionRequired", IsPrescriptionRequired() ? 1 : 0);
                    cmd.Parameters.AddWithValue("@stockQuantity", stockQuantity);
                    cmd.Parameters.AddWithValue("@lowStockLimit", lowStockLimit);
                    cmd.Parameters.AddWithValue("@expiryDate", expiry_datepicker.Value);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        RefreshParentTable();

                        // Close the control
                        if (this.Parent != null)
                        {
                            this.Parent.Controls.Remove(this);
                            this.Dispose();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Failed to add product. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                return 1; // Default fallback
            }
        }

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

        private void close_btn_Click(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }
    }
}