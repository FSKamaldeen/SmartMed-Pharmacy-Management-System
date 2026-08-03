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

namespace SmartMed
{
    public partial class PharmacistDashboard : Form
    {
        private string connectionString;
        private int currentUserId;
        private Timer refreshTimer;

        public PharmacistDashboard(int userId)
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
            currentUserId = userId;

            LoadPharmacistProfile();
            LoadMessages();

            // Setup refresh timer (every 30 seconds)
            refreshTimer = new Timer();
            refreshTimer.Interval = 30000;
            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadMessages();
        }

        #region Load Profile
        private void LoadPharmacistProfile()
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
                        p.license_no
                    FROM [Users] u
                    LEFT JOIN Pharmacist p ON u.user_id = p.user_id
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
                        license_textbox.Text = reader["license_no"].ToString();

                        // Make email and license read-only
                        email_textbox.ReadOnly = true;
                        license_textbox.ReadOnly = true;
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading pharmacist profile: {ex.Message}", "Error",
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

                            transaction.Commit();

                            MessageBox.Show("Profile updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Reload profile to show updated data
                            LoadPharmacistProfile();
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

        #region Load Messages
        private void LoadMessages()
        {
            try
            {
                string query = @"
                    SELECT 
                        notification_id,
                        reference_id AS prescription_id,
                        type,
                        title,
                        message,
                        created_at AS message_date,
                        is_read
                    FROM Notification
                    WHERE receiver_id = @pharmacistId
                    AND type IN ('prescription_review', 'prescription_decoded', 'prescription_verified', 'prescription_rejected')
                    ORDER BY created_at DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@pharmacistId", currentUserId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    message_panel.Controls.Clear();

                    if (dt.Rows.Count == 0)
                    {
                        Label noMessages = new Label();
                        noMessages.Text = "No messages to display";
                        noMessages.Font = new Font("Segoe UI", 12F);
                        noMessages.ForeColor = Color.Gray;
                        noMessages.Dock = DockStyle.Fill;
                        noMessages.TextAlign = ContentAlignment.MiddleCenter;
                        message_panel.Controls.Add(noMessages);
                        UpdateUnreadCount(0);
                        return;
                    }

                    int yPosition = 5;
                    int unreadCount = 0;

                    foreach (DataRow row in dt.Rows)
                    {
                        int notificationId = Convert.ToInt32(row["notification_id"]);
                        int prescriptionId = Convert.ToInt32(row["prescription_id"]);
                        string type = row["type"].ToString();
                        string title = row["title"].ToString();
                        string messageDate = row["message_date"].ToString();
                        string messageType = type;
                        string imagePath = "";

                        // Handle is_read safely
                        bool isRead = false;
                        object isReadObj = row["is_read"];
                        if (isReadObj != null && isReadObj != DBNull.Value)
                        {
                            try
                            {
                                isRead = Convert.ToBoolean(isReadObj);
                            }
                            catch
                            {
                                string isReadValue = isReadObj.ToString().ToLower();
                                isRead = isReadValue == "true" || isReadValue == "1";
                            }
                        }

                        if (!isRead)
                        {
                            unreadCount++;
                        }

                        PharmacistMessage messageCard = new PharmacistMessage();
                        messageCard.SetMessageData(prescriptionId, title, messageDate, messageType, imagePath, notificationId);
                        messageCard.Location = new Point(5, yPosition);
                        messageCard.Width = message_panel.Width - 20;

                        if (isRead)
                        {
                            messageCard.MarkAsRead();
                        }

                        message_panel.Controls.Add(messageCard);
                        yPosition += messageCard.Height + 10;
                    }

                    UpdateUnreadCount(unreadCount);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading messages: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateUnreadCount(int count)
        {
            if (count > 0)
            {
                unread_lbl.Text = $"Unread {count}";
                unread_lbl.Visible = true;
            }
            else
            {
                unread_lbl.Text = "Unread 0";
            }
        }
        #endregion

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Clear session
                SessionManager.CurrentUserId = 0;
                SessionManager.UserRole = null;
                SessionManager.UserEmail = null;

                this.Hide();
                Login loginForm = new Login();
                loginForm.Show();
            }
        }
    }
}
