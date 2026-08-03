using SmartMed.Customer_Cards;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SmartMed.Cards
{
    public partial class CustomerNotificationsPanel : UserControl
    {
        private string connectionString;
        private int currentUserId;

        public CustomerNotificationsPanel(int receiverId)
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
                string query = @"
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
                    ORDER BY created_at DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@receiverId", currentUserId);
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
                            string isReadValue = reader["is_read"].ToString().ToLower();
                            isRead = isReadValue == "true" || isReadValue == "1";
                        }

                        DateTime createdAt = Convert.ToDateTime(reader["created_at"]);

                        CustomerMessage notificationCard = new CustomerMessage();
                        notificationCard.SetMessageData(id, title, createdAt.ToString(), type, referenceId, referenceType);
                        notificationCard.Location = new Point(5, yPosition);
                        notificationCard.Width = notification_panel.Width - 10;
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

        private void UpdateUnreadCount()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Notification WHERE receiver_id = @receiverId AND is_read = 0";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@receiverId", currentUserId);
                    conn.Open();
                    int unreadCount = Convert.ToInt32(cmd.ExecuteScalar());

                    if (unreadCount > 0)
                    {
                        unread_lbl.Text = unreadCount.ToString();
                        unread_lbl.Visible = true;
                    }
                    else
                    {
                        unread_lbl.Visible = false;
                    }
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