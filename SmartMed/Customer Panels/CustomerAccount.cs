using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SmartMed.Customer_Panels
{
    public partial class CustomerAccount : Form
    {
        private string connectionString;
        private int currentUserId;


        public CustomerAccount()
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

            LoadCustomerProfile();
        }

        #region Load Profile
        private void LoadCustomerProfile()
        {
            try
            {
                string query = @"
                    SELECT 
                        u.email,
                        u.password,
                        u.first_name,
                        u.last_name,
                        u.phone,
                        c.date_of_birth,
                        c.address_line1,
                        c.address_line2,
                        c.city,
                        c.postal_code
                    FROM [Users] u
                    LEFT JOIN Customer c ON u.user_id = c.user_id
                    WHERE u.user_id = @userId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", currentUserId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        email_textbox.Text = reader["email"].ToString();
                        password_textbox.Text = reader["password"].ToString();
                        f_name_textbox.Text = reader["first_name"].ToString();
                        l_name_textbox.Text = reader["last_name"].ToString();
                        phone_textbox.Text = reader["phone"].ToString();

                        // Handle date of birth
                        if (reader["date_of_birth"] != DBNull.Value)
                        {
                            dob_datepicker.Value = Convert.ToDateTime(reader["date_of_birth"]);
                        }
                        else
                        {
                            dob_datepicker.Value = DateTime.Now.AddYears(-18);
                        }

                        address_01_textbox.Text = reader["address_line1"].ToString();
                        address_02_textbox.Text = reader["address_line2"].ToString();
                        city_textbox.Text = reader["city"].ToString();
                        postal_code_textbox.Text = reader["postal_code"].ToString();

                        // Make email read-only
                        email_textbox.ReadOnly = true;
                    }
                    else
                    {
                        // If no customer record exists, create one
                        CreateCustomerRecord();
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading customer profile: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateCustomerRecord()
        {
            try
            {
                string query = @"
                    INSERT INTO Customer (user_id, date_of_birth, address_line1, address_line2, city, postal_code)
                    VALUES (@userId, @dob, @address1, @address2, @city, @postalCode)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", currentUserId);
                    cmd.Parameters.AddWithValue("@dob", DateTime.Now.AddYears(-18));
                    cmd.Parameters.AddWithValue("@address1", "");
                    cmd.Parameters.AddWithValue("@address2", "");
                    cmd.Parameters.AddWithValue("@city", "");
                    cmd.Parameters.AddWithValue("@postalCode", "");

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                // Reload profile
                LoadCustomerProfile();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating customer record: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Update Profile
        private void update_btn_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(f_name_textbox.Text))
            {
                MessageBox.Show("Please enter your first name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                f_name_textbox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(l_name_textbox.Text))
            {
                MessageBox.Show("Please enter your last name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                l_name_textbox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(phone_textbox.Text))
            {
                MessageBox.Show("Please enter your phone number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                phone_textbox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password_textbox.Text))
            {
                MessageBox.Show("Please enter your password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                password_textbox.Focus();
                return;
            }

            if (password_textbox.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                password_textbox.Focus();
                password_textbox.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(address_01_textbox.Text))
            {
                MessageBox.Show("Please enter your address line 1.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                address_01_textbox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(city_textbox.Text))
            {
                MessageBox.Show("Please enter your city.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                city_textbox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(postal_code_textbox.Text))
            {
                MessageBox.Show("Please enter your postal code.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                postal_code_textbox.Focus();
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to update your profile?",
                "Confirm Update",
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
                            // Update User table
                            string updateUserQuery = @"
                                UPDATE [Users] 
                                SET 
                                    first_name = @firstName,
                                    last_name = @lastName,
                                    phone = @phone,
                                    password = @password
                                WHERE user_id = @userId";

                            using (SqlCommand cmd = new SqlCommand(updateUserQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@firstName", f_name_textbox.Text.Trim());
                                cmd.Parameters.AddWithValue("@lastName", l_name_textbox.Text.Trim());
                                cmd.Parameters.AddWithValue("@phone", phone_textbox.Text.Trim());
                                cmd.Parameters.AddWithValue("@password", password_textbox.Text);
                                cmd.Parameters.AddWithValue("@userId", currentUserId);

                                cmd.ExecuteNonQuery();
                            }

                            // Update Customer table
                            string updateCustomerQuery = @"
                                UPDATE Customer 
                                SET 
                                    date_of_birth = @dob,
                                    address_line1 = @address1,
                                    address_line2 = @address2,
                                    city = @city,
                                    postal_code = @postalCode
                                WHERE user_id = @userId";

                            using (SqlCommand cmd = new SqlCommand(updateCustomerQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@dob", dob_datepicker.Value);
                                cmd.Parameters.AddWithValue("@address1", address_01_textbox.Text.Trim());
                                cmd.Parameters.AddWithValue("@address2", address_02_textbox.Text.Trim());
                                cmd.Parameters.AddWithValue("@city", city_textbox.Text.Trim());
                                cmd.Parameters.AddWithValue("@postalCode", postal_code_textbox.Text.Trim());
                                cmd.Parameters.AddWithValue("@userId", currentUserId);

                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show("Profile updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Reload profile to show updated data
                            LoadCustomerProfile();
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
                MessageBox.Show($"Error updating profile: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Delete Account
        private void delete_btn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to permanently delete your account?\n\n" +
                "This action cannot be undone and all your data will be removed!",
                "Confirm Delete Account",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Delete account
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Delete customer record first
                            string deleteCustomerQuery = "DELETE FROM Customer WHERE user_id = @userId";
                            using (SqlCommand cmd = new SqlCommand(deleteCustomerQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@userId", currentUserId);
                                cmd.ExecuteNonQuery();
                            }

                            // Delete user record
                            string deleteUserQuery = "DELETE FROM [Users] WHERE user_id = @userId";
                            using (SqlCommand cmd = new SqlCommand(deleteUserQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@userId", currentUserId);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show("Account deleted successfully.", "Account Deleted",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Clear session and redirect to login
                            SessionManager.CurrentUserId = 0;
                            SessionManager.UserRole = null;
                            SessionManager.UserEmail = null;

                            this.Hide();
                            Login loginForm = new Login();
                            loginForm.Show();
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
                MessageBox.Show($"Error deleting account: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}
