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
    public partial class PharmacistMessage : UserControl
    {
        private string connectionString;
        private int prescriptionId;
        private string messageType;
        private string imagePath;
        private int notificationId;

        public PharmacistMessage()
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

            this.Click += PharmacistMessage_Click;
        }

        public void SetMessageData(int id, string title, string date, string type, string imagePath, int notifId = 0)
        {
            this.prescriptionId = id;
            this.messageType = type;
            this.imagePath = imagePath;
            this.notificationId = notifId;

            msg_title.Text = title;
            msg_date.Text = date;
            read_status.BackColor = Color.FromArgb(34, 155, 145);
            read_status.ForeColor = Color.FromArgb(34, 155, 145);
        }

        public void MarkAsRead()
        {
            read_status.BackColor = Color.FromArgb(35, 105, 110);
            read_status.ForeColor = Color.FromArgb(35, 105, 110);
        }

        private void PharmacistMessage_Click(object sender, EventArgs e)
        {
            UserControl card = null;

            if (messageType == "prescription_review")
            {
                card = new PrescriptionReview(prescriptionId, imagePath, notificationId);
            }
            else if (messageType == "prescription_decoded")
            {
                card = new PrescriptionDecode(prescriptionId, imagePath);
            }
            else
            {
                MessageBox.Show($"Unknown message type: {messageType}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Control parent = this.Parent;
            Form parentForm = null;

            while (parent != null)
            {
                if (parent is Form form)
                {
                    parentForm = form;
                    break;
                }
                parent = parent.Parent;
            }

            if (parentForm != null)
            {
                // Remove existing card if any from the form
                foreach (Control ctrl in parentForm.Controls)
                {
                    if (ctrl is PrescriptionDecode || ctrl is PrescriptionReview)
                    {
                        parentForm.Controls.Remove(ctrl);
                        ctrl.Dispose();
                    }
                }

                card.Location = new Point(
                    (parentForm.ClientSize.Width - card.Width) / 2,
                    (parentForm.ClientSize.Height - card.Height) / 2
                );
                parentForm.Controls.Add(card);
                card.BringToFront();
                card.Visible = true;
                card.Focus();
            }
        }
    }
}
