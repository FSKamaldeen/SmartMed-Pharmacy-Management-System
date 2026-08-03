namespace SmartMed.Cards
{
    partial class CustomerNotificationsPanel
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerNotificationsPanel));
            this.heading = new System.Windows.Forms.Label();
            this.notification_panel = new System.Windows.Forms.Panel();
            this.unread_lbl = new System.Windows.Forms.Label();
            this.refresh_btn = new System.Windows.Forms.PictureBox();
            this.close_btn = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.refresh_btn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            this.SuspendLayout();
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(27, 33);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(175, 32);
            this.heading.TabIndex = 4;
            this.heading.Text = "Notifications";
            // 
            // notification_panel
            // 
            this.notification_panel.AutoScroll = true;
            this.notification_panel.Location = new System.Drawing.Point(33, 86);
            this.notification_panel.Name = "notification_panel";
            this.notification_panel.Size = new System.Drawing.Size(580, 330);
            this.notification_panel.TabIndex = 5;
            // 
            // unread_lbl
            // 
            this.unread_lbl.AutoSize = true;
            this.unread_lbl.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.unread_lbl.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.unread_lbl.Location = new System.Drawing.Point(229, 33);
            this.unread_lbl.Name = "unread_lbl";
            this.unread_lbl.Size = new System.Drawing.Size(0, 32);
            this.unread_lbl.TabIndex = 6;
            // 
            // refresh_btn
            // 
            this.refresh_btn.Image = ((System.Drawing.Image)(resources.GetObject("refresh_btn.Image")));
            this.refresh_btn.Location = new System.Drawing.Point(523, 33);
            this.refresh_btn.Name = "refresh_btn";
            this.refresh_btn.Size = new System.Drawing.Size(40, 40);
            this.refresh_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.refresh_btn.TabIndex = 7;
            this.refresh_btn.TabStop = false;
            this.refresh_btn.Click += new System.EventHandler(this.refresh_btn_Click);
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(573, 33);
            this.close_btn.Name = "close_btn";
            this.close_btn.Size = new System.Drawing.Size(40, 40);
            this.close_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.close_btn.TabIndex = 8;
            this.close_btn.TabStop = false;
            this.close_btn.Click += new System.EventHandler(this.close_btn_Click);
            // 
            // NotificationsPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.close_btn);
            this.Controls.Add(this.refresh_btn);
            this.Controls.Add(this.unread_lbl);
            this.Controls.Add(this.notification_panel);
            this.Controls.Add(this.heading);
            this.Name = "NotificationsPanel";
            this.Size = new System.Drawing.Size(648, 448);
            ((System.ComponentModel.ISupportInitialize)(this.refresh_btn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Panel notification_panel;
        private System.Windows.Forms.Label unread_lbl;
        private System.Windows.Forms.PictureBox refresh_btn;
        private System.Windows.Forms.PictureBox close_btn;
    }
}
