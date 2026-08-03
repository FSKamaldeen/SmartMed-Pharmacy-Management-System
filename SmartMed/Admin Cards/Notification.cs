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

namespace SmartMed.Cards
{
    public partial class Notification : UserControl
    {
        private string connectionString;
        private int notificationId;
        private int referenceId;
        private string referenceType;
        private string source;

        public Notification()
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

        public void SetNotificationData(int id, string title, string message, bool isRead, DateTime createdAt, int referenceId, string referenceType, string source)
        {
            notificationId = id;
            this.source = source;
            this.referenceId = referenceId;
            this.referenceType = referenceType;
            notification_title.Text = title;
            notification_msg.Text = message;
            notification_time.Text = createdAt.ToString("g");

            if (isRead)
            {
                this.BackColor = Color.FromArgb(158, 194, 176);
                mark_as_read_btn.Visible = false;
                notification_msg.BackColor = Color.FromArgb(158, 194, 176);
            }
            else
            {
                this.BackColor = Color.FromArgb(224, 231, 227);
                mark_as_read_btn.Visible = true;
                notification_msg.BackColor = Color.FromArgb(224, 231, 227);
            }
        }

        private void mark_as_read_btn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Mark this notification as read?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Check if it's a product request
                if (source == "productrequest")
                {
                    // For product requests, update the status in ProductRequest table
                    string updateProductRequestQuery = "UPDATE ProductRequest SET status = 'acknowledged', acknowledged_at = GETDATE(), acknowledged_by = @adminId WHERE request_id = @id";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(updateProductRequestQuery, conn))
                    {
                        // Get admin ID from session or current user
                        int adminId = SessionManager.CurrentUserId;
                        cmd.Parameters.AddWithValue("@adminId", adminId);
                        cmd.Parameters.AddWithValue("@id", notificationId);
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            this.BackColor = Color.FromArgb(158, 194, 176);
                            mark_as_read_btn.Visible = false;
                            notification_msg.BackColor = Color.FromArgb(158, 194, 176);

                            // Send notification to customer
                            SendCustomerNotification(adminId, notificationId);

                            Parent?.Refresh();
                        }
                    }
                }
                else
                {
                    // Regular notification - mark as read
                    string getNotificationQuery = @"SELECT ISNULL(sender_id, 0) AS sender_id, ISNULL(reference_id, 0) 
                                                    AS reference_id, ISNULL(reference_type, '') AS reference_type 
                                                    FROM Notification WHERE notification_id = @id";
                    int senderId = 0;
                    int refId = 0;
                    string refType = "";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(getNotificationQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", notificationId);
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                senderId = Convert.ToInt32(reader["sender_id"]);
                                refId = reader["reference_id"] != DBNull.Value ? Convert.ToInt32(reader["reference_id"]) : 0;
                                refType = reader["reference_type"]?.ToString() ?? "";
                            }
                        }
                    }

                    string updateQuery = "UPDATE Notification SET is_read = 1, read_at = GETDATE() WHERE notification_id = @id";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", notificationId);
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            this.BackColor = Color.FromArgb(158, 194, 176);
                            mark_as_read_btn.Visible = false;
                            notification_msg.BackColor = Color.FromArgb(158, 194, 176);

                            if (refType.ToLower() == "productrequest")
                            {
                                SendCustomerNotification(senderId, refId);
                            }

                            Parent?.Refresh();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error marking notification as read: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SendCustomerNotification(int adminId, int referenceId)
        {
            try
            {
                string adminName = "";
                string productName = "";
                int customerId = 0;

                // Get admin name
                string getAdminQuery = "SELECT first_name + ' ' + last_name AS name FROM [Users] WHERE user_id = @userId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(getAdminQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", adminId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        adminName = result.ToString();
                    }
                    else
                    {
                        adminName = "Admin";
                    }
                }

                // Get the product name from the product request
                string getProductQuery = "SELECT product_name FROM ProductRequest WHERE request_id = @requestId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(getProductQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@requestId", referenceId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        productName = result.ToString();
                    }
                    else
                    {
                        productName = "your requested product";
                    }
                }

                // Get the customer who made the request
                string getCustomerQuery = "SELECT customer_id FROM ProductRequest WHERE request_id = @requestId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(getCustomerQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@requestId", referenceId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        customerId = Convert.ToInt32(result);
                        Console.WriteLine($"Customer ID found: {customerId}");
                    }
                    else
                    {
                        Console.WriteLine($"No customer found for request ID: {referenceId}");
                        return;
                    }
                }

                string title = "Product Request Acknowledged";
                string message = $"The admin has acknowledged your product request for '{productName}'.";

                string insertQuery = @"
                    INSERT INTO Notification 
                    (sender_id, receiver_id, type, title, message, reference_id, reference_type, is_read, created_at) 
                    VALUES 
                    (@senderId, @receiverId, @type, @title, @message, @referenceId, @referenceType, 0, GETDATE())";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@senderId", adminId);
                    cmd.Parameters.AddWithValue("@receiverId", customerId);
                    cmd.Parameters.AddWithValue("@type", "product_request_acknowledged");
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@message", message);
                    cmd.Parameters.AddWithValue("@referenceId", referenceId);
                    cmd.Parameters.AddWithValue("@referenceType", "productrequest");

                    conn.Open();
                    int rowsInserted = cmd.ExecuteNonQuery();

                    if (rowsInserted > 0)
                    {
                        MessageBox.Show($"Notification sent to customer successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Failed to send notification to customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending customer notification: {ex.Message}");
            }
        }
    }
}