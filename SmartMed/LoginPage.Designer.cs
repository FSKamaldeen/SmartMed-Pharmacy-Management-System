namespace SmartMed
{
    partial class LoginPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginPage));
            this.gunaPictureBox1 = new Guna.UI.WinForms.GunaPictureBox();
            this.welcom_lb = new Guna.UI.WinForms.GunaLabel();
            this.email_txt = new Guna.UI.WinForms.GunaTextBox();
            this.password_txt = new Guna.UI.WinForms.GunaTextBox();
            this.email_lb = new Guna.UI.WinForms.GunaLabel();
            this.password_lb = new Guna.UI.WinForms.GunaLabel();
            this.login_btn = new Guna.UI.WinForms.GunaButton();
            this.registertext_lb = new Guna.UI.WinForms.GunaLabel();
            this.register_lb = new Guna.UI.WinForms.GunaLabel();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // gunaPictureBox1
            // 
            this.gunaPictureBox1.BaseColor = System.Drawing.Color.White;
            this.gunaPictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("gunaPictureBox1.Image")));
            this.gunaPictureBox1.Location = new System.Drawing.Point(-1, 0);
            this.gunaPictureBox1.Name = "gunaPictureBox1";
            this.gunaPictureBox1.Size = new System.Drawing.Size(700, 630);
            this.gunaPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.gunaPictureBox1.TabIndex = 0;
            this.gunaPictureBox1.TabStop = false;
            // 
            // welcom_lb
            // 
            this.welcom_lb.AutoSize = true;
            this.welcom_lb.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcom_lb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.welcom_lb.Location = new System.Drawing.Point(810, 95);
            this.welcom_lb.Name = "welcom_lb";
            this.welcom_lb.Size = new System.Drawing.Size(255, 45);
            this.welcom_lb.TabIndex = 1;
            this.welcom_lb.Text = "Welcome back!";
            // 
            // email_txt
            // 
            this.email_txt.BackColor = System.Drawing.Color.Transparent;
            this.email_txt.BaseColor = System.Drawing.Color.White;
            this.email_txt.BorderColor = System.Drawing.Color.DimGray;
            this.email_txt.BorderSize = 1;
            this.email_txt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.email_txt.FocusedBaseColor = System.Drawing.Color.White;
            this.email_txt.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(115)))), ((int)(((byte)(145)))));
            this.email_txt.FocusedForeColor = System.Drawing.Color.Black;
            this.email_txt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_txt.ForeColor = System.Drawing.Color.Gray;
            this.email_txt.Location = new System.Drawing.Point(781, 220);
            this.email_txt.Name = "email_txt";
            this.email_txt.PasswordChar = '\0';
            this.email_txt.Radius = 14;
            this.email_txt.Size = new System.Drawing.Size(325, 40);
            this.email_txt.TabIndex = 2;
            this.email_txt.TextOffsetX = 10;
            // 
            // password_txt
            // 
            this.password_txt.BackColor = System.Drawing.Color.Transparent;
            this.password_txt.BaseColor = System.Drawing.Color.White;
            this.password_txt.BorderColor = System.Drawing.Color.DimGray;
            this.password_txt.BorderSize = 1;
            this.password_txt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.password_txt.FocusedBaseColor = System.Drawing.Color.White;
            this.password_txt.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(115)))), ((int)(((byte)(145)))));
            this.password_txt.FocusedForeColor = System.Drawing.Color.Black;
            this.password_txt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_txt.ForeColor = System.Drawing.Color.Gray;
            this.password_txt.Location = new System.Drawing.Point(781, 324);
            this.password_txt.Name = "password_txt";
            this.password_txt.PasswordChar = '\0';
            this.password_txt.Radius = 14;
            this.password_txt.Size = new System.Drawing.Size(325, 40);
            this.password_txt.TabIndex = 3;
            this.password_txt.TextOffsetX = 10;
            // 
            // email_lb
            // 
            this.email_lb.AutoSize = true;
            this.email_lb.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_lb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.email_lb.Location = new System.Drawing.Point(786, 191);
            this.email_lb.Name = "email_lb";
            this.email_lb.Size = new System.Drawing.Size(46, 20);
            this.email_lb.TabIndex = 4;
            this.email_lb.Text = "Email";
            // 
            // password_lb
            // 
            this.password_lb.AutoSize = true;
            this.password_lb.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_lb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.password_lb.Location = new System.Drawing.Point(786, 295);
            this.password_lb.Name = "password_lb";
            this.password_lb.Size = new System.Drawing.Size(73, 20);
            this.password_lb.TabIndex = 5;
            this.password_lb.Text = "Password";
            // 
            // login_btn
            // 
            this.login_btn.AnimationHoverSpeed = 0.07F;
            this.login_btn.AnimationSpeed = 0.03F;
            this.login_btn.BackColor = System.Drawing.Color.Transparent;
            this.login_btn.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.login_btn.BorderColor = System.Drawing.Color.Transparent;
            this.login_btn.DialogResult = System.Windows.Forms.DialogResult.None;
            this.login_btn.FocusedColor = System.Drawing.Color.Empty;
            this.login_btn.Font = new System.Drawing.Font("Noto Sans", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login_btn.ForeColor = System.Drawing.Color.White;
            this.login_btn.Image = null;
            this.login_btn.ImageSize = new System.Drawing.Size(20, 20);
            this.login_btn.Location = new System.Drawing.Point(781, 438);
            this.login_btn.Name = "login_btn";
            this.login_btn.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            this.login_btn.OnHoverBorderColor = System.Drawing.Color.Transparent;
            this.login_btn.OnHoverForeColor = System.Drawing.Color.White;
            this.login_btn.OnHoverImage = null;
            this.login_btn.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            this.login_btn.Radius = 16;
            this.login_btn.Size = new System.Drawing.Size(325, 42);
            this.login_btn.TabIndex = 6;
            this.login_btn.Text = "Login";
            this.login_btn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.login_btn.Click += new System.EventHandler(this.login_btn_Click);
            // 
            // registertext_lb
            // 
            this.registertext_lb.AutoSize = true;
            this.registertext_lb.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.registertext_lb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.registertext_lb.Location = new System.Drawing.Point(790, 507);
            this.registertext_lb.Name = "registertext_lb";
            this.registertext_lb.Size = new System.Drawing.Size(169, 20);
            this.registertext_lb.TabIndex = 7;
            this.registertext_lb.Text = "Dont\'s have an account?";
            // 
            // register_lb
            // 
            this.register_lb.AutoSize = true;
            this.register_lb.Cursor = System.Windows.Forms.Cursors.Hand;
            this.register_lb.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.register_lb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.register_lb.Location = new System.Drawing.Point(965, 507);
            this.register_lb.Name = "register_lb";
            this.register_lb.Size = new System.Drawing.Size(105, 20);
            this.register_lb.TabIndex = 8;
            this.register_lb.Text = "Register Here.";
            this.register_lb.Click += new System.EventHandler(this.register_lb_Click);
            // 
            // LoginPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1182, 628);
            this.Controls.Add(this.register_lb);
            this.Controls.Add(this.registertext_lb);
            this.Controls.Add(this.login_btn);
            this.Controls.Add(this.password_lb);
            this.Controls.Add(this.email_lb);
            this.Controls.Add(this.password_txt);
            this.Controls.Add(this.email_txt);
            this.Controls.Add(this.welcom_lb);
            this.Controls.Add(this.gunaPictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "LoginPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed | Login";
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna.UI.WinForms.GunaLabel welcom_lb;
        private Guna.UI.WinForms.GunaTextBox email_txt;
        private Guna.UI.WinForms.GunaTextBox password_txt;
        private Guna.UI.WinForms.GunaLabel email_lb;
        private Guna.UI.WinForms.GunaLabel password_lb;
        private Guna.UI.WinForms.GunaButton login_btn;
        private Guna.UI.WinForms.GunaLabel registertext_lb;
        private Guna.UI.WinForms.GunaLabel register_lb;
    }
}

