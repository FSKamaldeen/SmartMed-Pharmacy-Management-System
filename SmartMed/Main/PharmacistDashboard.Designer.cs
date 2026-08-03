namespace SmartMed
{
    partial class PharmacistDashboard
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PharmacistDashboard));
            this.top_panel = new System.Windows.Forms.Panel();
            this.logoutBtn = new System.Windows.Forms.Button();
            this.heading = new System.Windows.Forms.Label();
            this.message_heading_panel = new System.Windows.Forms.Panel();
            this.unread_lbl = new System.Windows.Forms.Label();
            this.profile_panel = new System.Windows.Forms.Panel();
            this.update_btn = new System.Windows.Forms.Button();
            this.license_textbox = new System.Windows.Forms.TextBox();
            this.license_lbl = new System.Windows.Forms.Label();
            this.phone_lbl = new System.Windows.Forms.Label();
            this.phone_textbox = new System.Windows.Forms.TextBox();
            this.l_name_lbl = new System.Windows.Forms.Label();
            this.l_name_textbox = new System.Windows.Forms.TextBox();
            this.f_name_lbl = new System.Windows.Forms.Label();
            this.f_name_textbox = new System.Windows.Forms.TextBox();
            this.password_lbl = new System.Windows.Forms.Label();
            this.password_textbox = new System.Windows.Forms.TextBox();
            this.email_lbl = new System.Windows.Forms.Label();
            this.email_textbox = new System.Windows.Forms.TextBox();
            this.profile_pic = new System.Windows.Forms.PictureBox();
            this.message_panel = new System.Windows.Forms.Panel();
            this.top_panel.SuspendLayout();
            this.message_heading_panel.SuspendLayout();
            this.profile_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profile_pic)).BeginInit();
            this.SuspendLayout();
            // 
            // top_panel
            // 
            this.top_panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(231)))), ((int)(((byte)(227)))));
            this.top_panel.Controls.Add(this.logoutBtn);
            this.top_panel.Controls.Add(this.heading);
            this.top_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.top_panel.Location = new System.Drawing.Point(0, 0);
            this.top_panel.Name = "top_panel";
            this.top_panel.Size = new System.Drawing.Size(1182, 80);
            this.top_panel.TabIndex = 8;
            // 
            // logoutBtn
            // 
            this.logoutBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.logoutBtn.Cursor = System.Windows.Forms.Cursors.Default;
            this.logoutBtn.FlatAppearance.BorderSize = 0;
            this.logoutBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutBtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logoutBtn.ForeColor = System.Drawing.Color.White;
            this.logoutBtn.Location = new System.Drawing.Point(1025, 23);
            this.logoutBtn.Name = "logoutBtn";
            this.logoutBtn.Size = new System.Drawing.Size(120, 40);
            this.logoutBtn.TabIndex = 4;
            this.logoutBtn.Text = "Logout";
            this.logoutBtn.UseVisualStyleBackColor = false;
            this.logoutBtn.Click += new System.EventHandler(this.logoutBtn_Click);
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(28, 23);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(298, 32);
            this.heading.TabIndex = 3;
            this.heading.Text = "Pharmacist Dashboard";
            // 
            // message_heading_panel
            // 
            this.message_heading_panel.Controls.Add(this.unread_lbl);
            this.message_heading_panel.Location = new System.Drawing.Point(0, 86);
            this.message_heading_panel.Name = "message_heading_panel";
            this.message_heading_panel.Size = new System.Drawing.Size(740, 60);
            this.message_heading_panel.TabIndex = 9;
            // 
            // unread_lbl
            // 
            this.unread_lbl.AutoSize = true;
            this.unread_lbl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            this.unread_lbl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.unread_lbl.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.unread_lbl.ForeColor = System.Drawing.Color.White;
            this.unread_lbl.Location = new System.Drawing.Point(30, 12);
            this.unread_lbl.Name = "unread_lbl";
            this.unread_lbl.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.unread_lbl.Size = new System.Drawing.Size(112, 38);
            this.unread_lbl.TabIndex = 0;
            this.unread_lbl.Text = "Unread 0";
            // 
            // profile_panel
            // 
            this.profile_panel.BackColor = System.Drawing.Color.White;
            this.profile_panel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.profile_panel.Controls.Add(this.update_btn);
            this.profile_panel.Controls.Add(this.license_textbox);
            this.profile_panel.Controls.Add(this.license_lbl);
            this.profile_panel.Controls.Add(this.phone_lbl);
            this.profile_panel.Controls.Add(this.phone_textbox);
            this.profile_panel.Controls.Add(this.l_name_lbl);
            this.profile_panel.Controls.Add(this.l_name_textbox);
            this.profile_panel.Controls.Add(this.f_name_lbl);
            this.profile_panel.Controls.Add(this.f_name_textbox);
            this.profile_panel.Controls.Add(this.password_lbl);
            this.profile_panel.Controls.Add(this.password_textbox);
            this.profile_panel.Controls.Add(this.email_lbl);
            this.profile_panel.Controls.Add(this.email_textbox);
            this.profile_panel.Controls.Add(this.profile_pic);
            this.profile_panel.Location = new System.Drawing.Point(764, 98);
            this.profile_panel.Name = "profile_panel";
            this.profile_panel.Size = new System.Drawing.Size(390, 470);
            this.profile_panel.TabIndex = 10;
            // 
            // update_btn
            // 
            this.update_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.update_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.update_btn.FlatAppearance.BorderSize = 0;
            this.update_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.update_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update_btn.ForeColor = System.Drawing.Color.White;
            this.update_btn.Location = new System.Drawing.Point(264, 414);
            this.update_btn.Name = "update_btn";
            this.update_btn.Size = new System.Drawing.Size(100, 36);
            this.update_btn.TabIndex = 42;
            this.update_btn.Text = "Update";
            this.update_btn.UseVisualStyleBackColor = false;
            this.update_btn.Click += new System.EventHandler(this.update_btn_Click);
            // 
            // license_textbox
            // 
            this.license_textbox.BackColor = System.Drawing.Color.White;
            this.license_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.license_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.license_textbox.ForeColor = System.Drawing.Color.Black;
            this.license_textbox.Location = new System.Drawing.Point(204, 328);
            this.license_textbox.Name = "license_textbox";
            this.license_textbox.Size = new System.Drawing.Size(160, 27);
            this.license_textbox.TabIndex = 35;
            // 
            // license_lbl
            // 
            this.license_lbl.AutoSize = true;
            this.license_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.license_lbl.Location = new System.Drawing.Point(200, 296);
            this.license_lbl.Name = "license_lbl";
            this.license_lbl.Size = new System.Drawing.Size(97, 23);
            this.license_lbl.TabIndex = 34;
            this.license_lbl.Text = "License No.";
            // 
            // phone_lbl
            // 
            this.phone_lbl.AutoSize = true;
            this.phone_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phone_lbl.Location = new System.Drawing.Point(19, 296);
            this.phone_lbl.Name = "phone_lbl";
            this.phone_lbl.Size = new System.Drawing.Size(59, 23);
            this.phone_lbl.TabIndex = 33;
            this.phone_lbl.Text = "Phone";
            // 
            // phone_textbox
            // 
            this.phone_textbox.BackColor = System.Drawing.Color.White;
            this.phone_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.phone_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phone_textbox.ForeColor = System.Drawing.Color.Black;
            this.phone_textbox.Location = new System.Drawing.Point(23, 328);
            this.phone_textbox.Name = "phone_textbox";
            this.phone_textbox.Size = new System.Drawing.Size(160, 27);
            this.phone_textbox.TabIndex = 32;
            // 
            // l_name_lbl
            // 
            this.l_name_lbl.AutoSize = true;
            this.l_name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_name_lbl.Location = new System.Drawing.Point(200, 217);
            this.l_name_lbl.Name = "l_name_lbl";
            this.l_name_lbl.Size = new System.Drawing.Size(91, 23);
            this.l_name_lbl.TabIndex = 31;
            this.l_name_lbl.Text = "Last Name";
            // 
            // l_name_textbox
            // 
            this.l_name_textbox.BackColor = System.Drawing.Color.White;
            this.l_name_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.l_name_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_name_textbox.ForeColor = System.Drawing.Color.Black;
            this.l_name_textbox.Location = new System.Drawing.Point(204, 249);
            this.l_name_textbox.Name = "l_name_textbox";
            this.l_name_textbox.Size = new System.Drawing.Size(160, 27);
            this.l_name_textbox.TabIndex = 30;
            // 
            // f_name_lbl
            // 
            this.f_name_lbl.AutoSize = true;
            this.f_name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.f_name_lbl.Location = new System.Drawing.Point(19, 217);
            this.f_name_lbl.Name = "f_name_lbl";
            this.f_name_lbl.Size = new System.Drawing.Size(93, 23);
            this.f_name_lbl.TabIndex = 29;
            this.f_name_lbl.Text = "First Name";
            // 
            // f_name_textbox
            // 
            this.f_name_textbox.BackColor = System.Drawing.Color.White;
            this.f_name_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.f_name_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.f_name_textbox.ForeColor = System.Drawing.Color.Black;
            this.f_name_textbox.Location = new System.Drawing.Point(23, 249);
            this.f_name_textbox.Name = "f_name_textbox";
            this.f_name_textbox.Size = new System.Drawing.Size(160, 27);
            this.f_name_textbox.TabIndex = 28;
            // 
            // password_lbl
            // 
            this.password_lbl.AutoSize = true;
            this.password_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_lbl.Location = new System.Drawing.Point(200, 135);
            this.password_lbl.Name = "password_lbl";
            this.password_lbl.Size = new System.Drawing.Size(82, 23);
            this.password_lbl.TabIndex = 27;
            this.password_lbl.Text = "Password";
            // 
            // password_textbox
            // 
            this.password_textbox.BackColor = System.Drawing.Color.White;
            this.password_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.password_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_textbox.ForeColor = System.Drawing.Color.Black;
            this.password_textbox.Location = new System.Drawing.Point(204, 167);
            this.password_textbox.Name = "password_textbox";
            this.password_textbox.Size = new System.Drawing.Size(160, 27);
            this.password_textbox.TabIndex = 26;
            // 
            // email_lbl
            // 
            this.email_lbl.AutoSize = true;
            this.email_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_lbl.Location = new System.Drawing.Point(19, 135);
            this.email_lbl.Name = "email_lbl";
            this.email_lbl.Size = new System.Drawing.Size(51, 23);
            this.email_lbl.TabIndex = 25;
            this.email_lbl.Text = "Email";
            // 
            // email_textbox
            // 
            this.email_textbox.BackColor = System.Drawing.Color.White;
            this.email_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.email_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_textbox.ForeColor = System.Drawing.Color.Black;
            this.email_textbox.Location = new System.Drawing.Point(23, 167);
            this.email_textbox.Name = "email_textbox";
            this.email_textbox.Size = new System.Drawing.Size(160, 27);
            this.email_textbox.TabIndex = 24;
            // 
            // profile_pic
            // 
            this.profile_pic.Image = ((System.Drawing.Image)(resources.GetObject("profile_pic.Image")));
            this.profile_pic.Location = new System.Drawing.Point(157, 18);
            this.profile_pic.Name = "profile_pic";
            this.profile_pic.Size = new System.Drawing.Size(80, 80);
            this.profile_pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.profile_pic.TabIndex = 0;
            this.profile_pic.TabStop = false;
            // 
            // message_panel
            // 
            this.message_panel.AutoScroll = true;
            this.message_panel.Location = new System.Drawing.Point(34, 152);
            this.message_panel.Name = "message_panel";
            this.message_panel.Padding = new System.Windows.Forms.Padding(15);
            this.message_panel.Size = new System.Drawing.Size(700, 450);
            this.message_panel.TabIndex = 10;
            // 
            // PharmacistDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1182, 603);
            this.Controls.Add(this.message_panel);
            this.Controls.Add(this.profile_panel);
            this.Controls.Add(this.message_heading_panel);
            this.Controls.Add(this.top_panel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PharmacistDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard | SmartMed";
            this.top_panel.ResumeLayout(false);
            this.top_panel.PerformLayout();
            this.message_heading_panel.ResumeLayout(false);
            this.message_heading_panel.PerformLayout();
            this.profile_panel.ResumeLayout(false);
            this.profile_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profile_pic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel top_panel;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Panel message_heading_panel;
        private System.Windows.Forms.Panel profile_panel;
        private System.Windows.Forms.Button logoutBtn;
        private System.Windows.Forms.Panel message_panel;
        private System.Windows.Forms.Label unread_lbl;
        private System.Windows.Forms.PictureBox profile_pic;
        private System.Windows.Forms.TextBox license_textbox;
        private System.Windows.Forms.Label license_lbl;
        private System.Windows.Forms.Label phone_lbl;
        private System.Windows.Forms.TextBox phone_textbox;
        private System.Windows.Forms.Label l_name_lbl;
        private System.Windows.Forms.TextBox l_name_textbox;
        private System.Windows.Forms.Label f_name_lbl;
        private System.Windows.Forms.TextBox f_name_textbox;
        private System.Windows.Forms.Label password_lbl;
        private System.Windows.Forms.TextBox password_textbox;
        private System.Windows.Forms.Label email_lbl;
        private System.Windows.Forms.TextBox email_textbox;
        private System.Windows.Forms.Button update_btn;
    }
}