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
    public partial class UserAdd : UserControl
    {
        private string connectionString;

        public UserAdd()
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
        }

        private void close_btn_Click(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }

        private void add_btn_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(email_textbox.Text))
            {
                MessageBox.Show("Please enter an email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                email_textbox.Focus();
                return;
            }

            if (!IsValidEmail(email_textbox.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                email_textbox.Focus();
                email_textbox.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(password_textbox.Text))
            {
                MessageBox.Show("Please enter a password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                password_textbox.Focus();
                return;
            }

            if (password_textbox.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                password_textbox.Focus();
                password_textbox.SelectAll();
                return;
            }

            if (role_combobox.SelectedItem == null)
            {
                MessageBox.Show("Please select a role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                role_combobox.Focus();
                return;
            }

            try
            {
                // Check if email already exists
                string checkQuery = "SELECT COUNT(*) FROM [Users] WHERE email = @email";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@email", email_textbox.Text.Trim());
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Email already exists. Please use a different email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        email_textbox.Focus();
                        email_textbox.SelectAll();
                        return;
                    }
                }

                // Insert new user
                string insertQuery = @"
                    INSERT INTO [Users] 
                    (email, password, first_name, last_name, phone, role, is_active, created_at) 
                    VALUES 
                    (@email, @password, @firstName, @lastName, @phone, @role, 1, GETDATE())";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@email", email_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", password_textbox.Text);
                    cmd.Parameters.AddWithValue("@firstName", f_name_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@lastName", l_name_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", phone_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@role", role_combobox.SelectedItem.ToString());

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                        MessageBox.Show("Failed to add user. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshParentTable()
        {
            Control parent = this.Parent;
            while (parent != null)
            {
                if (parent is Admin_Panels.AdminUserManage adminUserManage)
                {
                    var method = adminUserManage.GetType().GetMethod("LoadUsers");
                    if (method != null)
                    {
                        method.Invoke(adminUserManage, null);
                    }
                    break;
                }
                parent = parent.Parent;
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}