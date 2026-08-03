namespace SmartMed
{
    partial class Register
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Register));
            this.loginLink = new System.Windows.Forms.LinkLabel();
            this.loginHeading = new System.Windows.Forms.Label();
            this.password_txt = new System.Windows.Forms.TextBox();
            this.passwordLable = new System.Windows.Forms.Label();
            this.regBtn = new System.Windows.Forms.Button();
            this.email_txt = new System.Windows.Forms.TextBox();
            this.emailLable = new System.Windows.Forms.Label();
            this.subHeading = new System.Windows.Forms.Label();
            this.heading = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.conPassword_txt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.passwordVisible = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.passwordVisible)).BeginInit();
            this.SuspendLayout();
            // 
            // loginLink
            // 
            this.loginLink.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            this.loginLink.AutoSize = true;
            this.loginLink.Font = new System.Drawing.Font("Arial", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginLink.ForeColor = System.Drawing.Color.Black;
            this.loginLink.LinkColor = System.Drawing.Color.Black;
            this.loginLink.Location = new System.Drawing.Point(934, 508);
            this.loginLink.Name = "loginLink";
            this.loginLink.Size = new System.Drawing.Size(80, 16);
            this.loginLink.TabIndex = 20;
            this.loginLink.TabStop = true;
            this.loginLink.Text = "Login here!";
            this.loginLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.loginLink_LinkClicked);
            // 
            // loginHeading
            // 
            this.loginHeading.AutoSize = true;
            this.loginHeading.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginHeading.ForeColor = System.Drawing.Color.Black;
            this.loginHeading.Location = new System.Drawing.Point(772, 508);
            this.loginHeading.Name = "loginHeading";
            this.loginHeading.Size = new System.Drawing.Size(156, 16);
            this.loginHeading.TabIndex = 19;
            this.loginHeading.Text = "Already have an account?";
            // 
            // password_txt
            // 
            this.password_txt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_txt.Location = new System.Drawing.Point(745, 288);
            this.password_txt.Name = "password_txt";
            this.password_txt.PasswordChar = '•';
            this.password_txt.Size = new System.Drawing.Size(300, 27);
            this.password_txt.TabIndex = 18;
            // 
            // passwordLable
            // 
            this.passwordLable.AutoSize = true;
            this.passwordLable.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordLable.Location = new System.Drawing.Point(745, 257);
            this.passwordLable.Name = "passwordLable";
            this.passwordLable.Size = new System.Drawing.Size(82, 23);
            this.passwordLable.TabIndex = 17;
            this.passwordLable.Text = "Password";
            // 
            // regBtn
            // 
            this.regBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.regBtn.FlatAppearance.BorderSize = 0;
            this.regBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.regBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.regBtn.ForeColor = System.Drawing.Color.White;
            this.regBtn.Location = new System.Drawing.Point(833, 433);
            this.regBtn.Name = "regBtn";
            this.regBtn.Size = new System.Drawing.Size(124, 45);
            this.regBtn.TabIndex = 16;
            this.regBtn.Text = "Register";
            this.regBtn.UseVisualStyleBackColor = false;
            this.regBtn.Click += new System.EventHandler(this.regBtn_Click);
            // 
            // email_txt
            // 
            this.email_txt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_txt.Location = new System.Drawing.Point(745, 207);
            this.email_txt.Name = "email_txt";
            this.email_txt.Size = new System.Drawing.Size(300, 27);
            this.email_txt.TabIndex = 15;
            // 
            // emailLable
            // 
            this.emailLable.AutoSize = true;
            this.emailLable.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailLable.Location = new System.Drawing.Point(741, 176);
            this.emailLable.Name = "emailLable";
            this.emailLable.Size = new System.Drawing.Size(51, 23);
            this.emailLable.TabIndex = 14;
            this.emailLable.Text = "Email";
            // 
            // subHeading
            // 
            this.subHeading.AutoSize = true;
            this.subHeading.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subHeading.ForeColor = System.Drawing.Color.Black;
            this.subHeading.Location = new System.Drawing.Point(755, 131);
            this.subHeading.Name = "subHeading";
            this.subHeading.Size = new System.Drawing.Size(272, 16);
            this.subHeading.TabIndex = 13;
            this.subHeading.Text = "Create your account to access all features";
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(735, 71);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(314, 60);
            this.heading.TabIndex = 12;
            this.heading.Text = "Get Started!";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(602, 605);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // conPassword_txt
            // 
            this.conPassword_txt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.conPassword_txt.Location = new System.Drawing.Point(745, 374);
            this.conPassword_txt.Name = "conPassword_txt";
            this.conPassword_txt.PasswordChar = '•';
            this.conPassword_txt.Size = new System.Drawing.Size(300, 27);
            this.conPassword_txt.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(745, 343);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 23);
            this.label1.TabIndex = 21;
            this.label1.Text = "Confirm Password";
            // 
            // passwordVisible
            // 
            this.passwordVisible.Cursor = System.Windows.Forms.Cursors.Hand;
            this.passwordVisible.Image = ((System.Drawing.Image)(resources.GetObject("passwordVisible.Image")));
            this.passwordVisible.Location = new System.Drawing.Point(1056, 288);
            this.passwordVisible.Name = "passwordVisible";
            this.passwordVisible.Size = new System.Drawing.Size(32, 32);
            this.passwordVisible.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.passwordVisible.TabIndex = 23;
            this.passwordVisible.TabStop = false;
            this.passwordVisible.Click += new System.EventHandler(this.passwordVisible_Click);
            // 
            // Register
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1182, 603);
            this.Controls.Add(this.passwordVisible);
            this.Controls.Add(this.conPassword_txt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.loginLink);
            this.Controls.Add(this.loginHeading);
            this.Controls.Add(this.password_txt);
            this.Controls.Add(this.passwordLable);
            this.Controls.Add(this.regBtn);
            this.Controls.Add(this.email_txt);
            this.Controls.Add(this.emailLable);
            this.Controls.Add(this.subHeading);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Register";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Register | SmartMed";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.passwordVisible)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel loginLink;
        private System.Windows.Forms.Label loginHeading;
        private System.Windows.Forms.TextBox password_txt;
        private System.Windows.Forms.Label passwordLable;
        private System.Windows.Forms.Button regBtn;
        private System.Windows.Forms.TextBox email_txt;
        private System.Windows.Forms.Label emailLable;
        private System.Windows.Forms.Label subHeading;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox conPassword_txt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox passwordVisible;
    }
}