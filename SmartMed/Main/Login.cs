using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace SmartMed
{
    public partial class Login : Form
    {
        private string connectionString;

        public Login()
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

        private void loginBtn_Click(object sender, EventArgs e)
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
                var (role, userId) = AuthenticateUser(email_txt.Text.Trim(), password_txt.Text);

                if (!string.IsNullOrEmpty(role))
                {
                    SessionManager.CurrentUserId = userId;
                    SessionManager.UserRole = role;
                    SessionManager.UserEmail = email_txt.Text.Trim();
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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private (string role, int userId) AuthenticateUser(string email, string password)
        {
            string query = "SELECT user_id, role FROM [Users] WHERE email = @Email AND password = @Password";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Password", (password));

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId = Convert.ToInt32(reader["user_id"]);
                                string role = reader["role"].ToString();
                                return (role, userId);
                            }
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

            return (null, 0);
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
                        PharmacistDashboard pharmacistDash = new PharmacistDashboard(SessionManager.CurrentUserId);
                        pharmacistDash.Show();
                        this.Hide();
                        break;

                    case "admin":
                        AdminDashboard adminDash = new AdminDashboard();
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

        private void regLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register registerpage = new Register();
            registerpage.Show();
            this.Hide();
        }

        // Password Visibility
        private void passwordVisible_Click(object sender, EventArgs e)
        {
            if (password_txt.PasswordChar == '•')
            {
                password_txt.PasswordChar = '\0';
                passwordVisible.Image = Properties.Resources.open_eye_icon; // Show open eye
                passwordVisible.Tag = "open";
            }
            else
            {
                password_txt.PasswordChar = '•';
                passwordVisible.Image = Properties.Resources.closed_eye_icon; // Show closed eye
                passwordVisible.Tag = "closed";
            }
        }
    }
}