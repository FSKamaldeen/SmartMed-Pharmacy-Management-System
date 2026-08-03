using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace SmartMed
{
    public partial class LoginPage : Form
    {
        private string connectionString;

        public LoginPage()
        {
            InitializeComponent();

            // Ensure TLS 1.2 available for SqlClient pre-login if needed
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

        private void login_btn_Click(object sender, EventArgs e)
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
                    MessageBox.Show("Please enter your password.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    password_txt.Focus();
                    return;
                }

                // Validate email format
                if (!IsValidEmail(email_txt.Text))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    email_txt.Focus();
                    email_txt.SelectAll();
                    return;
                }

                // Authenticate user and get role
                string role = AuthenticateUser(email_txt.Text.Trim(), password_txt.Text);

                if (!string.IsNullOrEmpty(role))
                {
                    // Redirect based on user role
                    RedirectUser(role);
                }
                else
                {
                    MessageBox.Show("Invalid email or password. Please try again.", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    password_txt.Text = string.Empty;
                    password_txt.Focus();
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Database error: {sqlEx.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Log the error (you can implement logging here)
                // Logger.LogError(sqlEx);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Log the error (you can implement logging here)
                // Logger.LogError(ex);
            }
        }

        private string AuthenticateUser(string email, string password)
        {
            string role = null;
            string query = "SELECT role FROM Users WHERE email = @Email AND password = @Password";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameters to prevent SQL injection
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Password", (password));

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            role = result.ToString();
                        }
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

            return role;
        }

        private void RedirectUser(string role)
        {
            try
            {
                switch (role.ToLower())
                {
                    case "customer":
                        HomePage Home = new HomePage();
                        Home.Show();
                        this.Hide();
                        break;

                    case "pharmacist":
                        PharmacistDash pharmacistDash = new PharmacistDash();
                        pharmacistDash.Show();
                        this.Hide();
                        break;

                    case "admin":
                        AdminDash adminDash = new AdminDash();
                        adminDash.Show();
                        this.Hide();
                        break;

                    default:
                        MessageBox.Show($"Unknown role '{role}'. Please contact support.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error redirecting to {role} page: {ex.Message}", "Navigation Error",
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

        //Allow Enter key to trigger login
        private void password_txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                login_btn.PerformClick();
                e.Handled = true;
            }
        }

        private void email_txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                password_txt.Focus();
                e.Handled = true;
            }
        }
    
        private void register_lb_Click(object sender, EventArgs e)
        {
            RegisterPage registerpage = new RegisterPage();
            registerpage.Show();
            this.Hide();
        }
    }
}