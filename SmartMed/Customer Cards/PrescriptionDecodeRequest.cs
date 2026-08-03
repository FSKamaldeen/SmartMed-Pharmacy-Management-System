using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SmartMed.Cards
{
    public partial class PrescriptionDecodeRequest : UserControl
    {
        private string connectionString;
        private byte[] selectedImageBytes = null;
        private int currentUserId;

        public PrescriptionDecodeRequest()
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

        private void add_image_btn_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select Product Image";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All Files|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Display image
                        image_picbox.Image = Image.FromFile(openFileDialog.FileName);
                        image_picbox.SizeMode = PictureBoxSizeMode.Zoom;

                        // Convert to byte array for database
                        selectedImageBytes = ImageToByteArray(image_picbox.Image);

                        MessageBox.Show("Image loaded successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private byte[] ImageToByteArray(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private Image ByteArrayToImage(byte[] byteArray)
        {
            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms);
            }
        }

        private void send_request_btn_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (selectedImageBytes == null || selectedImageBytes.Length == 0)
            {
                MessageBox.Show("Please upload a prescription image.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to submit this prescription for decoding?",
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

                // Save prescription image to file
                string fileName = $"prescription_{customerId}_{DateTime.Now.Ticks}.png";
                string filePath = Path.Combine(Application.StartupPath, "Prescriptions", fileName);

                // Create directory if not exists
                string directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Save image to file
                File.WriteAllBytes(filePath, selectedImageBytes);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Insert prescription
                            string insertQuery = @"
                                INSERT INTO Prescription 
                                (customer_id, file_path, status, uploaded_at) 
                                VALUES 
                                (@customerId, @filePath, 'uploaded', GETDATE());
                                SELECT SCOPE_IDENTITY();";

                            int prescriptionId = 0;
                            using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@customerId", customerId);
                                cmd.Parameters.AddWithValue("@filePath", filePath);
                                prescriptionId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // Get pharmacist user IDs (send notification to all pharmacists)
                            string getPharmacistsQuery = "SELECT user_id FROM [Users] WHERE role = 'pharmacist' AND is_active = 1";
                            List<int> pharmacistIds = new List<int>();
                            using (SqlCommand cmd = new SqlCommand(getPharmacistsQuery, conn, transaction))
                            {
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        pharmacistIds.Add(Convert.ToInt32(reader["user_id"]));
                                    }
                                }
                            }

                            // Send notification to each pharmacist
                            string insertNotification = @"
                                INSERT INTO Notification 
                                (sender_id, receiver_id, type, title, message, reference_id, reference_type, is_read, created_at) 
                                VALUES 
                                (@senderId, @receiverId, @type, @title, @message, @referenceId, @referenceType, 0, GETDATE())";
                            foreach (int pharmacistId in pharmacistIds)
                            {
                                using (SqlCommand cmd = new SqlCommand(insertNotification, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@senderId", currentUserId);
                                    cmd.Parameters.AddWithValue("@receiverId", pharmacistId);
                                    cmd.Parameters.AddWithValue("@type", "prescription_decoded");
                                    cmd.Parameters.AddWithValue("@title", "Prescription Uploaded");
                                    cmd.Parameters.AddWithValue("@message", $"A customer has uploaded a new prescription for decoding.\n\nPlease review and decode it.");
                                    cmd.Parameters.AddWithValue("@referenceId", prescriptionId);
                                    cmd.Parameters.AddWithValue("@referenceType", "Prescription");
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();

                            MessageBox.Show("Prescription submitted successfully!\n\n" +
                                "A pharmacist will review and decode your prescription shortly.",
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
                MessageBox.Show($"Error submitting prescription: {ex.Message}", "Error",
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
