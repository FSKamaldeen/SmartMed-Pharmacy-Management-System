namespace SmartMed
{
    partial class RegisterPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterPage));
            this.login_lb = new Guna.UI.WinForms.GunaLabel();
            this.logintext_lb = new Guna.UI.WinForms.GunaLabel();
            this.reg_btn = new Guna.UI.WinForms.GunaButton();
            this.password_lb = new Guna.UI.WinForms.GunaLabel();
            this.email_lb = new Guna.UI.WinForms.GunaLabel();
            this.password_txt = new Guna.UI.WinForms.GunaTextBox();
            this.email_txt = new Guna.UI.WinForms.GunaTextBox();
            this.welcom_lb = new Guna.UI.WinForms.GunaLabel();
            this.gunaPictureBox1 = new Guna.UI.WinForms.GunaPictureBox();
            this.conpassword_lb = new Guna.UI.WinForms.GunaLabel();
            this.conpassword_txt = new Guna.UI.WinForms.GunaTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // login_lb
            // 
            this.login_lb.AutoSize = true;
            this.login_lb.Cursor = System.Windows.Forms.Cursors.Hand;
            this.login_lb.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login_lb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.login_lb.Location = new System.Drawing.Point(992, 519);
            this.login_lb.Name = "login_lb";
            this.login_lb.Size = new System.Drawing.Size(88, 20);
            this.login_lb.TabIndex = 17;
            this.login_lb.Text = "Login Here.";
            this.login_lb.Click += new System.EventHandler(this.login_lb_Click);
            // 
            // logintext_lb
            // 
            this.logintext_lb.AutoSize = true;
            this.logintext_lb.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logintext_lb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.logintext_lb.Location = new System.Drawing.Point(817, 519);
            this.logintext_lb.Name = "logintext_lb";
            this.logintext_lb.Size = new System.Drawing.Size(178, 20);
            this.logintext_lb.TabIndex = 16;
            this.logintext_lb.Text = "Already have an account?";
            // 
            // reg_btn
            // 
            this.reg_btn.AnimationHoverSpeed = 0.07F;
            this.reg_btn.AnimationSpeed = 0.03F;
            this.reg_btn.BackColor = System.Drawing.Color.Transparent;
            this.reg_btn.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.reg_btn.BorderColor = System.Drawing.Color.Transparent;
            this.reg_btn.DialogResult = System.Windows.Forms.DialogResult.None;
            this.reg_btn.FocusedColor = System.Drawing.Color.Empty;
            this.reg_btn.Font = new System.Drawing.Font("Noto Sans", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reg_btn.ForeColor = System.Drawing.Color.White;
            this.reg_btn.Image = null;
            this.reg_btn.ImageSize = new System.Drawing.Size(20, 20);
            this.reg_btn.Location = new System.Drawing.Point(785, 451);
            this.reg_btn.Name = "reg_btn";
            this.reg_btn.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            this.reg_btn.OnHoverBorderColor = System.Drawing.Color.Transparent;
            this.reg_btn.OnHoverForeColor = System.Drawing.Color.White;
            this.reg_btn.OnHoverImage = null;
            this.reg_btn.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            this.reg_btn.Radius = 16;
            this.reg_btn.Size = new System.Drawing.Size(325, 42);
            this.reg_btn.TabIndex = 15;
            this.reg_btn.Text = "Register";
            this.reg_btn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.reg_btn.Click += new System.EventHandler(this.reg_btn_Click);
            // 
            // password_lb
            // 
            this.password_lb.AutoSize = true;
            this.password_lb.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_lb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.password_lb.Location = new System.Drawing.Point(790, 256);
            this.password_lb.Name = "password_lb";
            this.password_lb.Size = new System.Drawing.Size(73, 20);
            this.password_lb.TabIndex = 14;
            this.password_lb.Text = "Password";
            // 
            // email_lb
            // 
            this.email_lb.AutoSize = true;
            this.email_lb.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_lb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.email_lb.Location = new System.Drawing.Point(790, 171);
            this.email_lb.Name = "email_lb";
            this.email_lb.Size = new System.Drawing.Size(46, 20);
            this.email_lb.TabIndex = 13;
            this.email_lb.Text = "Email";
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
            this.password_txt.Location = new System.Drawing.Point(785, 285);
            this.password_txt.Name = "password_txt";
            this.password_txt.PasswordChar = '\0';
            this.password_txt.Radius = 14;
            this.password_txt.Size = new System.Drawing.Size(325, 40);
            this.password_txt.TabIndex = 12;
            this.password_txt.TextOffsetX = 10;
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
            this.email_txt.Location = new System.Drawing.Point(785, 200);
            this.email_txt.Name = "email_txt";
            this.email_txt.PasswordChar = '\0';
            this.email_txt.Radius = 14;
            this.email_txt.Size = new System.Drawing.Size(325, 40);
            this.email_txt.TabIndex = 11;
            this.email_txt.TextOffsetX = 10;
            // 
            // welcom_lb
            // 
            this.welcom_lb.AutoSize = true;
            this.welcom_lb.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcom_lb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.welcom_lb.Location = new System.Drawing.Point(747, 91);
            this.welcom_lb.Name = "welcom_lb";
            this.welcom_lb.Size = new System.Drawing.Size(398, 46);
            this.welcom_lb.TabIndex = 10;
            this.welcom_lb.Text = "Welcome to SmartMed!";
            // 
            // gunaPictureBox1
            // 
            this.gunaPictureBox1.BaseColor = System.Drawing.Color.White;
            this.gunaPictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("gunaPictureBox1.Image")));
            this.gunaPictureBox1.Location = new System.Drawing.Point(-1, 0);
            this.gunaPictureBox1.Name = "gunaPictureBox1";
            this.gunaPictureBox1.Size = new System.Drawing.Size(700, 630);
            this.gunaPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.gunaPictureBox1.TabIndex = 9;
            this.gunaPictureBox1.TabStop = false;
            // 
            // conpassword_lb
            // 
            this.conpassword_lb.AutoSize = true;
            this.conpassword_lb.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.conpassword_lb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.conpassword_lb.Location = new System.Drawing.Point(790, 343);
            this.conpassword_lb.Name = "conpassword_lb";
            this.conpassword_lb.Size = new System.Drawing.Size(132, 20);
            this.conpassword_lb.TabIndex = 19;
            this.conpassword_lb.Text = "Confirm Password";
            // 
            // conpassword_txt
            // 
            this.conpassword_txt.BackColor = System.Drawing.Color.Transparent;
            this.conpassword_txt.BaseColor = System.Drawing.Color.White;
            this.conpassword_txt.BorderColor = System.Drawing.Color.DimGray;
            this.conpassword_txt.BorderSize = 1;
            this.conpassword_txt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.conpassword_txt.FocusedBaseColor = System.Drawing.Color.White;
            this.conpassword_txt.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(115)))), ((int)(((byte)(145)))));
            this.conpassword_txt.FocusedForeColor = System.Drawing.Color.Black;
            this.conpassword_txt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.conpassword_txt.ForeColor = System.Drawing.Color.Gray;
            this.conpassword_txt.Location = new System.Drawing.Point(785, 372);
            this.conpassword_txt.Name = "conpassword_txt";
            this.conpassword_txt.PasswordChar = '\0';
            this.conpassword_txt.Radius = 14;
            this.conpassword_txt.Size = new System.Drawing.Size(325, 40);
            this.conpassword_txt.TabIndex = 18;
            this.conpassword_txt.TextOffsetX = 10;
            // 
            // RegisterPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1182, 628);
            this.Controls.Add(this.conpassword_lb);
            this.Controls.Add(this.conpassword_txt);
            this.Controls.Add(this.login_lb);
            this.Controls.Add(this.logintext_lb);
            this.Controls.Add(this.reg_btn);
            this.Controls.Add(this.password_lb);
            this.Controls.Add(this.email_lb);
            this.Controls.Add(this.password_txt);
            this.Controls.Add(this.email_txt);
            this.Controls.Add(this.welcom_lb);
            this.Controls.Add(this.gunaPictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "RegisterPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed | Register";
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI.WinForms.GunaLabel login_lb;
        private Guna.UI.WinForms.GunaLabel logintext_lb;
        private Guna.UI.WinForms.GunaButton reg_btn;
        private Guna.UI.WinForms.GunaLabel password_lb;
        private Guna.UI.WinForms.GunaLabel email_lb;
        private Guna.UI.WinForms.GunaTextBox password_txt;
        private Guna.UI.WinForms.GunaTextBox email_txt;
        private Guna.UI.WinForms.GunaLabel welcom_lb;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna.UI.WinForms.GunaLabel conpassword_lb;
        private Guna.UI.WinForms.GunaTextBox conpassword_txt;
    }
}