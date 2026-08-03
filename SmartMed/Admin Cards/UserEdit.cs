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
    public partial class UserEdit : UserControl
    {
        private string connectionString;
        private int selectedUserId;

        public UserEdit()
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

            this.userid_combobox.SelectedIndexChanged += userid_combobox_SelectedIndexChanged;

            LoadUserIds();
        }

        public void SetUserId(int userId)
        {
            selectedUserId = userId;

            // Select the user in the combobox
            for (int i = 0; i < userid_combobox.Items.Count; i++)
            {
                string item = userid_combobox.Items[i].ToString();
                if (item.StartsWith(userId.ToString()))
                {
                    userid_combobox.SelectedIndex = i;
                    break;
                }
            }

            LoadUserData(userId);
        }

        private void LoadUserIds()
        {
            try
            {
                string query = @"
                    SELECT user_id, email, first_name, last_name 
                    FROM [Users] 
                    ORDER BY user_id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    userid_combobox.Items.Clear();
                    while (reader.Read())
                    {
                        int userId = Convert.ToInt32(reader["user_id"]);
                        string email = reader["email"].ToString();
                        string firstName = reader["first_name"].ToString();
                        string lastName = reader["last_name"].ToString();

                        string displayText = $"{userId} - {firstName} {lastName} ({email})";
                        userid_combobox.Items.Add(displayText);
                    }
                    reader.Close();

                    if (userid_combobox.Items.Count > 0)
                    {
                        userid_combobox.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void userid_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (userid_combobox.SelectedIndex < 0)
                return;

            string selectedItem = userid_combobox.SelectedItem.ToString();
            string[] parts = selectedItem.Split(new[] { " - " }, StringSplitOptions.None);
            if (parts.Length > 0 && int.TryParse(parts[0], out int userId))
            {
                selectedUserId = userId;
                LoadUserData(userId);
            }
        }

        private void LoadUserData(int userId)
        {
            try
            {
                string query = @"
                    SELECT 
                        email,
                        first_name,
                        last_name,
                        phone,
                        role,
                        password
                    FROM [Users]
                    WHERE user_id = @userId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        email_textbox.Text = reader["email"].ToString();
                        f_name_textbox.Text = reader["first_name"].ToString();
                        l_name_textbox.Text = reader["last_name"].ToString();
                        phone_textbox.Text = reader["phone"].ToString();
                        password_textbox.Text = reader["password"].ToString();

                        string role = reader["role"].ToString();
                        role_combobox.SelectedItem = role;
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading user data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void update_btn_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Please select a user to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate inputs
            if (string.IsNullOrWhiteSpace(email_textbox.Text))
            {
                MessageBox.Show("Please enter an email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                email_textbox.Focus();
                return;
            }

            if (!IsValidEmail(email_textbox.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                email_textbox.Focus();
                email_textbox.SelectAll();
                return;
            }

            if (role_combobox.SelectedItem == null)
            {
                MessageBox.Show("Please select a role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                role_combobox.Focus();
                return;
            }

            try
            {
                // Check if email exists for another user
                string checkQuery = "SELECT COUNT(*) FROM [Users] WHERE email = @email AND user_id != @userId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@email", email_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@userId", selectedUserId);
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Email already exists for another user. Please use a different email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        email_textbox.Focus();
                        email_textbox.SelectAll();
                        return;
                    }
                }

                // Update the user
                string updateQuery = @"
                    UPDATE [Users] 
                    SET 
                        email = @email,
                        first_name = @firstName,
                        last_name = @lastName,
                        phone = @phone,
                        role = @role";

                // Only update password if it's been changed
                if (!string.IsNullOrWhiteSpace(password_textbox.Text))
                {
                    updateQuery += ", password = @password";
                }

                updateQuery += " WHERE user_id = @userId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@email", email_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@firstName", f_name_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@lastName", l_name_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", phone_textbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@role", role_combobox.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@userId", selectedUserId);

                    if (!string.IsNullOrWhiteSpace(password_textbox.Text))
                    {
                        cmd.Parameters.AddWithValue("@password", password_textbox.Text); // In production, hash this
                    }

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        RefreshParentTable();

                        LoadUserIds();
                        // Reselect the same user
                        foreach (string item in userid_combobox.Items)
                        {
                            if (item.StartsWith(selectedUserId.ToString()))
                            {
                                userid_combobox.SelectedItem = item;
                                break;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Failed to update user. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void delete_btn_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Please select a user to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete this user?\n\nUser ID: {selectedUserId}\nEmail: {email_textbox.Text}",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string deleteQuery = "DELETE FROM [Users] WHERE user_id = @userId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", selectedUserId);
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        RefreshParentTable();

                        if (this.Parent != null)
                        {
                            this.Parent.Controls.Remove(this);
                            this.Dispose();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete user. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshParentTable()
        {
            // Find the parent form and refresh if it has a LoadUsers method
            Control parent = this.Parent;
            while (parent != null)
            {
                // Check if the parent is AdminUserManage
                if (parent is Admin_Panels.AdminUserManage adminUserManage)
                {
                    // Call LoadUsers method using reflection or casting
                    var method = adminUserManage.GetType().GetMethod("LoadUsers");
                    if (method != null)
                    {
                        method.Invoke(adminUserManage, null);
                    }
                    break;
                }
                parent = parent.Parent;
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
