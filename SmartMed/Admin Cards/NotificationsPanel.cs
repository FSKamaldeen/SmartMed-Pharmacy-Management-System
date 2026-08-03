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
    public partial class NotificationsPanel : UserControl
    {
        private string connectionString;
        private int currentUserId;

        public NotificationsPanel(int receiverId)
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
            currentUserId = receiverId;

            LoadNotifications();
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        public void LoadNotifications()
        {
            try
            {
                // Get customer ID from user ID
                int customerId = GetCustomerId(currentUserId);

                string query = @"
                -- Notifications from Notification table
                SELECT 
                    notification_id AS id,
                    type,
                    title,
                    message,
                    is_read,
                    created_at,
                    reference_id,
                    reference_type,
                    'notification' AS source
                FROM Notification
                WHERE receiver_id = @receiverId

                UNION ALL

                -- Product Requests (all pending requests)
                SELECT 
                    request_id AS id,
                    'productrequest' AS type,
                    'Product Request' AS title,
                    'Customer requested: ' + product_name,
                    CASE 
                        WHEN status = 'acknowledged' THEN CAST(1 AS BIT)
                        ELSE CAST(0 AS BIT)
                    END AS is_read,
                    requested_at AS created_at,
                    request_id AS reference_id,
                    'productrequest' AS reference_type,
                    'productrequest' AS source
                FROM ProductRequest

                ORDER BY created_at DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@receiverId", currentUserId);
                    if (customerId > 0)
                    {
                        cmd.Parameters.AddWithValue("@customerId", customerId);
                    }

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    notification_panel.Controls.Clear();

                    if (!reader.HasRows)
                    {
                        Label noNotifications = new Label();
                        noNotifications.Text = "No notifications to display";
                        noNotifications.Font = new Font("Segoe UI", 12F);
                        noNotifications.ForeColor = Color.Gray;
                        noNotifications.Dock = DockStyle.Fill;
                        noNotifications.TextAlign = ContentAlignment.MiddleCenter;
                        notification_panel.Controls.Add(noNotifications);
                        reader.Close();
                        return;
                    }

                    int yPosition = 5;

                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id"]);
                        string type = reader["type"].ToString();
                        string title = reader["title"].ToString();
                        string message = reader["message"].ToString();
                        string source = reader["source"].ToString();
                        int referenceId = reader["reference_id"] != DBNull.Value ? Convert.ToInt32(reader["reference_id"]) : 0;
                        string referenceType = reader["reference_type"]?.ToString() ?? "";

                        bool isRead = false;
                        try
                        {
                            isRead = Convert.ToBoolean(reader["is_read"]);
                        }
                        catch
                        {
                            // If it's a string, check if it's "True" or "1"
                            string isReadValue = reader["is_read"].ToString().ToLower();
                            isRead = isReadValue == "true" || isReadValue == "1";
                        }

                        DateTime createdAt = Convert.ToDateTime(reader["created_at"]);

                        Notification notificationCard = new Notification();
                        notificationCard.SetNotificationData(id, title, message, isRead, createdAt, referenceId, referenceType, source);
                        notificationCard.Location = new Point(5, yPosition);
                        notification_panel.Controls.Add(notificationCard);
                        yPosition += notificationCard.Height + 10;
                    }

                    reader.Close();
                    UpdateUnreadCount();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading notifications: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetCustomerId(int userId)
        {
            try
            {
                string query = "SELECT customer_id FROM Customer WHERE user_id = @userId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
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

        private void UpdateUnreadCount()
        {
            try
            {
                int totalUnread = 0;

                // Count unread notifications
                string notifQuery = "SELECT COUNT(*) FROM Notification WHERE receiver_id = @receiverId AND is_read = 0";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(notifQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@receiverId", currentUserId);
                    conn.Open();
                    totalUnread = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Count pending product requests
                string productQuery = "SELECT COUNT(*) FROM ProductRequest WHERE status = 'pending'";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(productQuery, conn))
                {
                    conn.Open();
                    totalUnread += Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (totalUnread > 0)
                {
                    unread_lbl.Text = totalUnread.ToString();
                    unread_lbl.Visible = true;
                }
                else
                {
                    unread_lbl.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating unread count: {ex.Message}");
            }
        }

        private void refresh_btn_Click(object sender, EventArgs e)
        {
            LoadNotifications();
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