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
    public partial class ProductRequest : UserControl
    {
        private string connectionString;
        private int currentUserId;

        public ProductRequest()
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
        }

        private void close_btn_Click(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }

        private void send_request_btn_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(name_textbox.Text))
            {
                MessageBox.Show("Please enter the product name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                name_textbox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(notes_textbox.Text))
            {
                MessageBox.Show("Please enter some notes about the product.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                notes_textbox.Focus();
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to submit this product request?",
                "Confirm Submission",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Get customer ID
                int customerId = GetCustomerId();

                if (customerId == 0)
                {
                    MessageBox.Show("Unable to identify your customer account. Please contact support.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Insert product request
                            string insertQuery = @"
                                INSERT INTO ProductRequest 
                                (customer_id, product_name, notes, status, requested_at) 
                                VALUES 
                                (@customerId, @productName, @notes, 'pending', GETDATE());
                                SELECT SCOPE_IDENTITY();";

                            int requestId = 0;
                            using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@customerId", customerId);
                                cmd.Parameters.AddWithValue("@productName", name_textbox.Text.Trim());
                                cmd.Parameters.AddWithValue("@notes", notes_textbox.Text.Trim());

                                requestId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // Get admin user IDs (send notification to all admins)
                            string getAdminsQuery = "SELECT user_id FROM [Users] WHERE role = 'admin' AND is_active = 1";
                            List<int> adminIds = new List<int>();
                            using (SqlCommand cmd = new SqlCommand(getAdminsQuery, conn, transaction))
                            {
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        adminIds.Add(Convert.ToInt32(reader["user_id"]));
                                    }
                                }
                            }

                            // Send notification to each admin
                            string insertNotification = @"
                                INSERT INTO Notification 
                                (sender_id, receiver_id, type, title, message, reference_id, reference_type, is_read, created_at) 
                                VALUES 
                                (@senderId, @receiverId, @type, @title, @message, @referenceId, @referenceType, 0, GETDATE())";

                            foreach (int adminId in adminIds)
                            {
                                using (SqlCommand cmd = new SqlCommand(insertNotification, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@senderId", currentUserId);
                                    cmd.Parameters.AddWithValue("@receiverId", adminId);
                                    cmd.Parameters.AddWithValue("@type", "product_request");
                                    cmd.Parameters.AddWithValue("@title", "Product Request");
                                    cmd.Parameters.AddWithValue("@message", $"A customer has requested a new product: '{name_textbox.Text.Trim()}'\n\nNotes: {notes_textbox.Text.Trim()}");
                                    cmd.Parameters.AddWithValue("@referenceId", requestId);
                                    cmd.Parameters.AddWithValue("@referenceType", "ProductRequest");
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();

                            MessageBox.Show("Product request submitted successfully!\n\n" +
                                "Our team will review your request and get back to you.",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Close the card
                            if (this.Parent != null)
                            {
                                this.Parent.Controls.Remove(this);
                                this.Dispose();
                            }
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
                MessageBox.Show($"Error submitting product request: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetCustomerId()
        {
            try
            {
                string query = "SELECT customer_id FROM Customer WHERE user_id = @userId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", currentUserId);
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
    }
}