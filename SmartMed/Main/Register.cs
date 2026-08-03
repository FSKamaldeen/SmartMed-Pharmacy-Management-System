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

namespace SmartMed
{
    public partial class Register : Form
    {
        private string connectionString;

        public Register()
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

        private void regBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input fields
                if (string.IsNullOrWhiteSpace(email_txt.Text))
                {
                    MessageBox.Show("Please enter your email address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    email_txt.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(password_txt.Text))
                {
                    MessageBox.Show("Please enter a password.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    password_txt.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(conPassword_txt.Text))
                {
                    MessageBox.Show("Please confirm your password.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    conPassword_txt.Focus();
                    return;
                }

                // Validate email format
                if (!IsValidEmail(email_txt.Text.Trim()))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    email_txt.Focus();
                    email_txt.SelectAll();
                    return;
                }

                // Validate password strength
                if (password_txt.Text.Length < 6)
                {
                    MessageBox.Show("Password must be at least 6 characters long.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    password_txt.Focus();
                    password_txt.SelectAll();
                    return;
                }

                // Check if passwords match
                if (password_txt.Text != conPassword_txt.Text)
                {
                    MessageBox.Show("Passwords do not match. Please try again.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    conPassword_txt.Text = string.Empty;
                    conPassword_txt.Focus();
                    return;
                }

                // Check if email already exists
                if (EmailExists(email_txt.Text.Trim()))
                {
                    MessageBox.Show("This email is already registered. Please use a different email or login.", "Registration Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    email_txt.Focus();
                    email_txt.SelectAll();
                    return;
                }

                // Register the user
                bool registered = RegisterUser(email_txt.Text.Trim(), password_txt.Text);

                if (registered)
                {
                    MessageBox.Show("Registration successful! You can now login with your credentials.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    email_txt.Text = string.Empty;
                    password_txt.Text = string.Empty;
                    conPassword_txt.Text = string.Empty;

                    Login loginpage = new Login();
                    loginpage.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Registration failed. Please try again.", "Registration Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Database error: {sqlEx.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private bool EmailExists(string email)
        {
            string query = "SELECT COUNT(*) FROM Users WHERE email = @Email";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        connection.Open();
                        int count = (int)command.ExecuteScalar();

                        return count > 0;
                    }
                }
            }
            catch (SqlException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private bool RegisterUser(string email, string password)
        {
            string query = "INSERT INTO Users (email, password, role) VALUES (@Email, @Password, 'Customer')";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Password", password);

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (SqlException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void loginLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login loginpage = new Login();
            loginpage.Show();
            this.Hide();
        }

        // Password Visibility
        private void passwordVisible_Click(object sender, EventArgs e)
        {
            if (password_txt.PasswordChar == '•' && conPassword_txt.PasswordChar == '•')
            {
                password_txt.PasswordChar = '\0';
                conPassword_txt.PasswordChar = '\0';
                passwordVisible.Image = Properties.Resources.open_eye_icon; // Show open eye
                passwordVisible.Tag = "open";
            }
            else
            {
                password_txt.PasswordChar = '•';
                conPassword_txt.PasswordChar = '•';
                passwordVisible.Image = Properties.Resources.closed_eye_icon; // Show closed eye
                passwordVisible.Tag = "closed";
            }
        }
    }
}