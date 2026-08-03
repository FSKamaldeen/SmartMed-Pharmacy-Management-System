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

namespace SmartMed.Admin_Panels
{
    public partial class AdminUserManage : Form
    {
        private string connectionString;

        public AdminUserManage()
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

            LoadUsers();
        }

        public void LoadUsers()
        {
            try
            {
                string query = @"
                    SELECT 
                        u.user_id,
                        u.email,
                        u.first_name,
                        u.last_name,
                        u.phone,
                        u.role,
                        u.is_active,
                        u.created_at
                    FROM [Users] u
                    ORDER BY u.user_id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    user_management_table.DataSource = dt;

                    FormatDataGridView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView()
        {
            if (user_management_table.Columns.Count > 0)
            {
                // Set column headers
                if (user_management_table.Columns["user_id"] != null)
                    user_management_table.Columns["user_id"].HeaderText = "ID";
                if (user_management_table.Columns["email"] != null)
                    user_management_table.Columns["email"].HeaderText = "Email";
                if (user_management_table.Columns["first_name"] != null)
                    user_management_table.Columns["first_name"].HeaderText = "First Name";
                if (user_management_table.Columns["last_name"] != null)
                    user_management_table.Columns["last_name"].HeaderText = "Last Name";
                if (user_management_table.Columns["phone"] != null)
                    user_management_table.Columns["phone"].HeaderText = "Phone";
                if (user_management_table.Columns["role"] != null)
                    user_management_table.Columns["role"].HeaderText = "Role";
                if (user_management_table.Columns["is_active"] != null)
                    user_management_table.Columns["is_active"].HeaderText = "Active";
                if (user_management_table.Columns["created_at"] != null)
                    user_management_table.Columns["created_at"].HeaderText = "Created At";
            }

            // Convert is_active boolean to Yes/No
            if (user_management_table.Columns["is_active"] != null)
            {
                foreach (DataGridViewRow row in user_management_table.Rows)
                {
                    if (row.Cells["is_active"].Value != null && row.Cells["is_active"].Value != DBNull.Value)
                    {
                        try
                        {
                            int activeValue = Convert.ToInt32(row.Cells["is_active"].Value);
                            row.Cells["is_active"].Value = activeValue == 1 ? "Yes" : "No";
                        }
                        catch
                        {
                            try
                            {
                                bool isActive = Convert.ToBoolean(row.Cells["is_active"].Value);
                                row.Cells["is_active"].Value = isActive ? "Yes" : "No";
                            }
                            catch
                            {
                                // If all fails, leave as is
                            }
                        }
                    }
                }
            }
        }

        private void search_btn_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = search_textbox.Text.Trim();
                string selectedRole = filter_combobox.SelectedItem?.ToString() ?? "";

                string query = @"
                    SELECT 
                        u.user_id,
                        u.email,
                        u.first_name,
                        u.last_name,
                        u.phone,
                        u.role,
                        u.is_active,
                        u.created_at
                    FROM [Users] u
                    WHERE 1=1";

                List<SqlParameter> parameters = new List<SqlParameter>();

                // Add search condition
                if (!string.IsNullOrEmpty(searchText))
                {
                    query += @" AND (
                        u.email LIKE @search 
                        OR u.first_name LIKE @search 
                        OR u.last_name LIKE @search 
                        OR u.phone LIKE @search
                    )";
                    parameters.Add(new SqlParameter("@search", $"%{searchText}%"));
                }

                // Add filter condition
                if (!string.IsNullOrEmpty(selectedRole))
                {
                    query += " AND u.role = @role";
                    parameters.Add(new SqlParameter("@role", selectedRole));
                }

                query += " ORDER BY u.user_id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    user_management_table.DataSource = dt;
                    FormatDataGridView();

                    // Show result count
                    int count = dt.Rows.Count;
                    if (count == 0)
                    {
                        MessageBox.Show("No users found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clear_btn_Click(object sender, EventArgs e)
        {
            search_textbox.Text = "";
            filter_combobox.SelectedIndex = -1;
            LoadUsers();
        }

        private void OpenUserControl(UserControl control)
        {
            // Check if control already exists and remove it
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is UserControl && ctrl != top_panel && ctrl != search_panel)
                {
                    this.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }
            }

            control.Location = new Point(
                (this.ClientSize.Width - control.Width) / 2,
                (this.ClientSize.Height - control.Height) / 2
            );
            this.Controls.Add(control);
            control.BringToFront();
            control.Visible = true;
            control.Focus();
        }

        private void add_btn_Click(object sender, EventArgs e)
        {
            UserAdd userAdd = new UserAdd();
            OpenUserControl(userAdd);
        }

        private void edit_btn_Click(object sender, EventArgs e)
        {
            UserEdit userEdit = new UserEdit();
            OpenUserControl(userEdit);
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            // Refresh the table when returning to this form
            if (!this.Controls.ContainsKey("UserAdd") && !this.Controls.ContainsKey("UserEdit"))
            {
                LoadUsers();
            }
        }
    }
}