namespace SmartMed
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.image = new System.Windows.Forms.PictureBox();
            this.heading = new System.Windows.Forms.Label();
            this.subHeading = new System.Windows.Forms.Label();
            this.emailLable = new System.Windows.Forms.Label();
            this.email_txt = new System.Windows.Forms.TextBox();
            this.login_btn = new System.Windows.Forms.Button();
            this.passwordLable = new System.Windows.Forms.Label();
            this.password_txt = new System.Windows.Forms.TextBox();
            this.regHeading = new System.Windows.Forms.Label();
            this.regLink = new System.Windows.Forms.LinkLabel();
            this.passwordVisible = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.image)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.passwordVisible)).BeginInit();
            this.SuspendLayout();
            // 
            // image
            // 
            this.image.Image = ((System.Drawing.Image)(resources.GetObject("image.Image")));
            this.image.Location = new System.Drawing.Point(0, 0);
            this.image.Name = "image";
            this.image.Size = new System.Drawing.Size(602, 605);
            this.image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.image.TabIndex = 0;
            this.image.TabStop = false;
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(697, 102);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(387, 60);
            this.heading.TabIndex = 1;
            this.heading.Text = "Welcome Back!";
            // 
            // subHeading
            // 
            this.subHeading.AutoSize = true;
            this.subHeading.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subHeading.ForeColor = System.Drawing.Color.Black;
            this.subHeading.Location = new System.Drawing.Point(785, 164);
            this.subHeading.Name = "subHeading";
            this.subHeading.Size = new System.Drawing.Size(234, 16);
            this.subHeading.TabIndex = 2;
            this.subHeading.Text = "Please login to access your account";
            // 
            // emailLable
            // 
            this.emailLable.AutoSize = true;
            this.emailLable.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailLable.Location = new System.Drawing.Point(738, 228);
            this.emailLable.Name = "emailLable";
            this.emailLable.Size = new System.Drawing.Size(51, 23);
            this.emailLable.TabIndex = 3;
            this.emailLable.Text = "Email";
            // 
            // email_txt
            // 
            this.email_txt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_txt.Location = new System.Drawing.Point(742, 259);
            this.email_txt.Name = "email_txt";
            this.email_txt.Size = new System.Drawing.Size(300, 27);
            this.email_txt.TabIndex = 4;
            // 
            // login_btn
            // 
            this.login_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.login_btn.FlatAppearance.BorderSize = 0;
            this.login_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.login_btn.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login_btn.ForeColor = System.Drawing.Color.White;
            this.login_btn.Location = new System.Drawing.Point(824, 407);
            this.login_btn.Name = "login_btn";
            this.login_btn.Size = new System.Drawing.Size(124, 45);
            this.login_btn.TabIndex = 5;
            this.login_btn.Text = "Login";
            this.login_btn.UseVisualStyleBackColor = false;
            this.login_btn.Click += new System.EventHandler(this.loginBtn_Click);
            // 
            // passwordLable
            // 
            this.passwordLable.AutoSize = true;
            this.passwordLable.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordLable.Location = new System.Drawing.Point(742, 309);
            this.passwordLable.Name = "passwordLable";
            this.passwordLable.Size = new System.Drawing.Size(82, 23);
            this.passwordLable.TabIndex = 6;
            this.passwordLable.Text = "Password";
            // 
            // password_txt
            // 
            this.password_txt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_txt.Location = new System.Drawing.Point(742, 340);
            this.password_txt.Name = "password_txt";
            this.password_txt.PasswordChar = '•';
            this.password_txt.Size = new System.Drawing.Size(300, 27);
            this.password_txt.TabIndex = 7;
            // 
            // regHeading
            // 
            this.regHeading.AutoSize = true;
            this.regHeading.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.regHeading.ForeColor = System.Drawing.Color.Black;
            this.regHeading.Location = new System.Drawing.Point(757, 498);
            this.regHeading.Name = "regHeading";
            this.regHeading.Size = new System.Drawing.Size(141, 16);
            this.regHeading.TabIndex = 8;
            this.regHeading.Text = "Don\'t have an account?";
            // 
            // regLink
            // 
            this.regLink.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            this.regLink.AutoSize = true;
            this.regLink.Font = new System.Drawing.Font("Arial", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.regLink.ForeColor = System.Drawing.Color.Black;
            this.regLink.LinkColor = System.Drawing.Color.Black;
            this.regLink.Location = new System.Drawing.Point(904, 498);
            this.regLink.Name = "regLink";
            this.regLink.Size = new System.Drawing.Size(96, 16);
            this.regLink.TabIndex = 10;
            this.regLink.TabStop = true;
            this.regLink.Text = "Register here!";
            this.regLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.regLink_LinkClicked);
            // 
            // passwordVisible
            // 
            this.passwordVisible.Cursor = System.Windows.Forms.Cursors.Hand;
            this.passwordVisible.Image = ((System.Drawing.Image)(resources.GetObject("passwordVisible.Image")));
            this.passwordVisible.Location = new System.Drawing.Point(1052, 340);
            this.passwordVisible.Name = "passwordVisible";
            this.passwordVisible.Size = new System.Drawing.Size(32, 32);
            this.passwordVisible.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.passwordVisible.TabIndex = 11;
            this.passwordVisible.TabStop = false;
            this.passwordVisible.Click += new System.EventHandler(this.passwordVisible_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1182, 603);
            this.Controls.Add(this.passwordVisible);
            this.Controls.Add(this.regLink);
            this.Controls.Add(this.regHeading);
            this.Controls.Add(this.password_txt);
            this.Controls.Add(this.passwordLable);
            this.Controls.Add(this.login_btn);
            this.Controls.Add(this.email_txt);
            this.Controls.Add(this.emailLable);
            this.Controls.Add(this.subHeading);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.image);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login | SmartMed";
            ((System.ComponentModel.ISupportInitialize)(this.image)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.passwordVisible)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox image;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Label subHeading;
        private System.Windows.Forms.Label emailLable;
        private System.Windows.Forms.TextBox email_txt;
        private System.Windows.Forms.Button login_btn;
        private System.Windows.Forms.Label passwordLable;
        private System.Windows.Forms.TextBox password_txt;
        private System.Windows.Forms.Label regHeading;
        private System.Windows.Forms.LinkLabel regLink;
        private System.Windows.Forms.PictureBox passwordVisible;
    }
}

