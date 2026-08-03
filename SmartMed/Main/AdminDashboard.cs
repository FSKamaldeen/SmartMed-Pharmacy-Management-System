using SmartMed.Admin_Panels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMed
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private Form currentChildForm;
        private Button currentBtn;

        private void OpenChildForm(Form childForm, Button clickedButton)
        {
            // Close current child form if exists
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }

            if (currentBtn != null)
            {
                currentBtn.BackColor = Color.FromArgb(35, 105, 110);
            }

            if (clickedButton != null)
            {
                currentBtn = clickedButton;
                currentBtn.BackColor = Color.FromArgb(34, 155, 145);
            }

            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.Dock = DockStyle.Fill;
            childForm.FormBorderStyle = FormBorderStyle.None;

            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(childForm);
            mainPanel.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            OpenChildForm(new AdminDash(SessionManager.CurrentUserId), dash_btn);
        }

        private void dash_btn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminDash(SessionManager.CurrentUserId), (Button)sender);
        }

        private void user_btn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminUserManage(), (Button)sender);
        }

        private void product_btn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminProductManage(), (Button)sender);
        }

        private void order_btn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminOrderManage(), (Button)sender);
        }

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