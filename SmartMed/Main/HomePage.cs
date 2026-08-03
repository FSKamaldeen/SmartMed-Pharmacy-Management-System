using SmartMed.Admin_Panels;
using SmartMed.Customer_Panels;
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
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private Form currentChildForm;
        private Button currentBtn;

        private CustomerHome customerHomeForm;
        private CustomerCart customerCartForm;
        private CustomerOrder customerOrderForm;
        private CustomerAccount customerAccountForm;

        private void OpenChildForm(Form childForm, Button clickedButton)
        {
            // Close current child form if exists
            if (currentChildForm != null && currentChildForm != childForm)
            {
                currentChildForm.Hide();
            }

            if (currentBtn != null && currentBtn != clickedButton)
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

            // Only add the form if it's not already in the panel
            if (!mainPanel.Controls.Contains(childForm))
            {
                mainPanel.Controls.Clear();
                mainPanel.Controls.Add(childForm);
            }

            mainPanel.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            customerHomeForm = new CustomerHome();
            customerCartForm = new CustomerCart();
            customerOrderForm = new CustomerOrder();
            customerAccountForm = new CustomerAccount();
            OpenChildForm(new CustomerHome(), home_btn);
        }

        private void home_btn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CustomerHome(), (Button)sender);
        }

        private void cart_btn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CustomerCart(), (Button)sender);
        }

        private void order_btn_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new CustomerOrder(), (Button)sender);
        }

        private void account_btn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CustomerAccount(), (Button)sender);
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

                // Close all child forms
                if (customerHomeForm != null) customerHomeForm.Close();
                if (customerCartForm != null) customerCartForm.Close();
                if (customerOrderForm != null) customerOrderForm.Close();
                if (customerAccountForm != null) customerAccountForm.Close();

                this.Hide();
                Login loginForm = new Login();
                loginForm.Show();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            // Clean up all child forms
            if (customerHomeForm != null) customerHomeForm.Dispose();
            if (customerCartForm != null) customerCartForm.Dispose();
            if (customerOrderForm != null) customerOrderForm.Dispose();
            if (customerAccountForm != null) customerAccountForm.Dispose();
        }
    }
}