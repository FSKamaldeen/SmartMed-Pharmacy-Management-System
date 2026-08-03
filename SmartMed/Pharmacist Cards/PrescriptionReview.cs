using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;

namespace SmartMed.Cards
{
    public partial class PrescriptionReview : UserControl
    {
        private string connectionString;
        private int prescriptionId;
        private string imagePath;
        private int pharmacistId;
        private int notificationId;

        public PrescriptionReview(int prescriptionId, string imagePath, int notificationId = 0) 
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

            this.prescriptionId = prescriptionId;
            this.imagePath = imagePath;
            this.notificationId = notificationId;

            pharmacistId = SessionManager.CurrentUserId;

            LoadPrescriptionImage();

            accept_radio.Checked = true;
        }

        private void LoadPrescriptionImage()
        {
            try
            {
                string query = "SELECT file_path FROM Prescription WHERE prescription_id = @prescriptionId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@prescriptionId", prescriptionId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string dbImagePath = result.ToString();
                        if (File.Exists(dbImagePath))
                        {
                            prescription_image.Image = Image.FromFile(dbImagePath);
                            prescription_image.SizeMode = PictureBoxSizeMode.Zoom;
                            return;
                        }
                    }
                }

                // Fallback: try the passed image path
                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    prescription_image.Image = Image.FromFile(imagePath);
                    prescription_image.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    prescription_image.Image = null;
                    prescription_image.BackColor = Color.LightGray;
                    prescription_image.Tag = "No image available";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading prescription image: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void prescription_image_Click(object sender, EventArgs e)
        {
            if (prescription_image.Image != null)
            {
                Form fullscreenForm = new Form();
                fullscreenForm.Text = "Prescription Image";
                fullscreenForm.WindowState = FormWindowState.Maximized;
                fullscreenForm.BackColor = Color.Black;
                fullscreenForm.KeyPress += (s, ev) =>
                {
                    if (ev.KeyChar == (char)Keys.Escape)
                    {
                        fullscreenForm.Close();
                    }
                };

                PictureBox fullscreenPic = new PictureBox();
                fullscreenPic.Dock = DockStyle.Fill;
                fullscreenPic.Image = prescription_image.Image;
                fullscreenPic.SizeMode = PictureBoxSizeMode.Zoom;
                fullscreenPic.Click += (s, ev) => fullscreenForm.Close();

                fullscreenForm.Controls.Add(fullscreenPic);
                fullscreenForm.ShowDialog();
            }
        }

        private void cancel_btn_Click(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }

        private void send_btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(message_textbox.Text))
            {
                MessageBox.Show("Please enter a review message for the prescription.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                message_textbox.Focus();
                return;
            }

            // Determine if accepted or rejected
            string status = accept_radio.Checked ? "verified" : "rejected";
            string statusMessage = accept_radio.Checked ? "accepted" : "rejected";
            string notificationType = accept_radio.Checked ? "prescription_verified" : "prescription_rejected";
            string notificationTitle = accept_radio.Checked ? "Prescription Verified" : "Prescription Rejected";

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to {statusMessage} this prescription?\n\nMessage: {message_textbox.Text}",
                "Confirm Review",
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
                            // Update prescription status
                            string updateQuery = @"
                                UPDATE Prescription 
                                SET 
                                    status = @status,
                                    pharmacist_id = @pharmacistId,
                                    reviewed_at = GETDATE()";

                            if (status == "rejected")
                            {
                                updateQuery += ", rejection_reason = @rejectionReason";
                            }

                            updateQuery += " WHERE prescription_id = @prescriptionId";

                            using (SqlCommand cmd = new SqlCommand(updateQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@status", status);
                                cmd.Parameters.AddWithValue("@pharmacistId", pharmacistId);
                                cmd.Parameters.AddWithValue("@prescriptionId", prescriptionId);

                                if (status == "rejected")
                                {
                                    cmd.Parameters.AddWithValue("@rejectionReason", message_textbox.Text.Trim());
                                }

                                cmd.ExecuteNonQuery();
                            }

                            // Get customer ID
                            int customerId = 0;
                            string getCustomerQuery = "SELECT customer_id FROM Prescription WHERE prescription_id = @prescriptionId";
                            using (SqlCommand cmd = new SqlCommand(getCustomerQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@prescriptionId", prescriptionId);
                                object result = cmd.ExecuteScalar();
                                if (result != null && result != DBNull.Value)
                                {
                                    customerId = Convert.ToInt32(result);
                                }
                            }

                            int receiverUserId = 0;
                            if (customerId > 0)
                            {
                                string getUserQuery = "SELECT user_id FROM Customer WHERE customer_id = @customerId";
                                using (SqlCommand cmd = new SqlCommand(getUserQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@customerId", customerId);
                                    object result = cmd.ExecuteScalar();
                                    if (result != null && result != DBNull.Value)
                                    {
                                        receiverUserId = Convert.ToInt32(result);
                                    }
                                }
                            }

                            // Create notification for customer
                            if (receiverUserId > 0)
                            {
                                string insertNotification = @"
                                    INSERT INTO Notification 
                                    (sender_id, receiver_id, type, title, message, reference_id, reference_type, is_read, created_at) 
                                    VALUES 
                                    (@senderId, @receiverId, @type, @title, @message, @referenceId, @referenceType, 0, GETDATE());
                                    SELECT SCOPE_IDENTITY();";

                                using (SqlCommand cmd = new SqlCommand(insertNotification, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@senderId", pharmacistId);
                                    cmd.Parameters.AddWithValue("@receiverId", receiverUserId);
                                    cmd.Parameters.AddWithValue("@type", notificationType);
                                    cmd.Parameters.AddWithValue("@title", notificationTitle);

                                    string notificationMessage = accept_radio.Checked
                                        ? $"Your prescription has been verified by Pharmacist."
                                        : $"Your prescription has been rejected.\n\nReason: {message_textbox.Text.Trim()}";

                                    cmd.Parameters.AddWithValue("@message", notificationMessage);
                                    cmd.Parameters.AddWithValue("@referenceId", prescriptionId);
                                    cmd.Parameters.AddWithValue("@referenceType", "Prescription");
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Mark message as read
                            if (notificationId > 0)
                            {
                                string markReadQuery = @"
                                    UPDATE Notification 
                                    SET is_read = 1, read_at = GETDATE() 
                                    WHERE notification_id = @notificationId";

                                using (SqlCommand cmd = new SqlCommand(markReadQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@notificationId", notificationId);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();

                            MessageBox.Show($"Prescription {statusMessage} successfully!\n\nStatus: {status}\nMessage: {message_textbox.Text}",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            if (this.Parent != null)
                            {
                                this.Parent.Controls.Remove(this);
                                this.Dispose();
                            }

                            RefreshParentMessages();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reviewing prescription: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshParentMessages()
        {
            Control parent = this.Parent;
            PharmacistDashboard dashboard = null;

            while (parent != null)
            {
                if (parent is PharmacistDashboard dash)
                {
                    dashboard = dash;
                    break;
                }
                parent = parent.Parent;
            }

            if (dashboard != null)
            {
                var method = dashboard.GetType().GetMethod("LoadMessages");
                if (method != null)
                {
                    method.Invoke(dashboard, null);
                }
            }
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
