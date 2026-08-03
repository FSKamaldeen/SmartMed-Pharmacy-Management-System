namespace SmartMed.Cards
{
    partial class UserAdd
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserAdd));
            this.close_btn = new System.Windows.Forms.PictureBox();
            this.heading = new System.Windows.Forms.Label();
            this.email_textbox = new System.Windows.Forms.TextBox();
            this.email_lbl = new System.Windows.Forms.Label();
            this.password_lbl = new System.Windows.Forms.Label();
            this.password_textbox = new System.Windows.Forms.TextBox();
            this.l_name_lbl = new System.Windows.Forms.Label();
            this.l_name_textbox = new System.Windows.Forms.TextBox();
            this.f_name_lbl = new System.Windows.Forms.Label();
            this.f_name_textbox = new System.Windows.Forms.TextBox();
            this.role_lbl = new System.Windows.Forms.Label();
            this.phone_lbl = new System.Windows.Forms.Label();
            this.phone_textbox = new System.Windows.Forms.TextBox();
            this.role_combobox = new System.Windows.Forms.ComboBox();
            this.add_btn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            this.SuspendLayout();
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(381, 23);
            this.close_btn.Name = "close_btn";
            this.close_btn.Size = new System.Drawing.Size(40, 40);
            this.close_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.close_btn.TabIndex = 10;
            this.close_btn.TabStop = false;
            this.close_btn.Click += new System.EventHandler(this.close_btn_Click);
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(26, 23);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(128, 32);
            this.heading.TabIndex = 9;
            this.heading.Text = "Add User";
            // 
            // email_textbox
            // 
            this.email_textbox.BackColor = System.Drawing.Color.White;
            this.email_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.email_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_textbox.ForeColor = System.Drawing.Color.Black;
            this.email_textbox.Location = new System.Drawing.Point(32, 120);
            this.email_textbox.Name = "email_textbox";
            this.email_textbox.Size = new System.Drawing.Size(180, 27);
            this.email_textbox.TabIndex = 11;
            // 
            // email_lbl
            // 
            this.email_lbl.AutoSize = true;
            this.email_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_lbl.Location = new System.Drawing.Point(28, 88);
            this.email_lbl.Name = "email_lbl";
            this.email_lbl.Size = new System.Drawing.Size(51, 23);
            this.email_lbl.TabIndex = 12;
            this.email_lbl.Text = "Email";
            // 
            // password_lbl
            // 
            this.password_lbl.AutoSize = true;
            this.password_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_lbl.Location = new System.Drawing.Point(237, 88);
            this.password_lbl.Name = "password_lbl";
            this.password_lbl.Size = new System.Drawing.Size(82, 23);
            this.password_lbl.TabIndex = 14;
            this.password_lbl.Text = "Password";
            // 
            // password_textbox
            // 
            this.password_textbox.BackColor = System.Drawing.Color.White;
            this.password_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.password_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_textbox.ForeColor = System.Drawing.Color.Black;
            this.password_textbox.Location = new System.Drawing.Point(241, 120);
            this.password_textbox.Name = "password_textbox";
            this.password_textbox.Size = new System.Drawing.Size(180, 27);
            this.password_textbox.TabIndex = 13;
            // 
            // l_name_lbl
            // 
            this.l_name_lbl.AutoSize = true;
            this.l_name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_name_lbl.Location = new System.Drawing.Point(237, 170);
            this.l_name_lbl.Name = "l_name_lbl";
            this.l_name_lbl.Size = new System.Drawing.Size(91, 23);
            this.l_name_lbl.TabIndex = 18;
            this.l_name_lbl.Text = "Last Name";
            // 
            // l_name_textbox
            // 
            this.l_name_textbox.BackColor = System.Drawing.Color.White;
            this.l_name_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.l_name_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_name_textbox.ForeColor = System.Drawing.Color.Black;
            this.l_name_textbox.Location = new System.Drawing.Point(241, 202);
            this.l_name_textbox.Name = "l_name_textbox";
            this.l_name_textbox.Size = new System.Drawing.Size(180, 27);
            this.l_name_textbox.TabIndex = 17;
            // 
            // f_name_lbl
            // 
            this.f_name_lbl.AutoSize = true;
            this.f_name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.f_name_lbl.Location = new System.Drawing.Point(28, 170);
            this.f_name_lbl.Name = "f_name_lbl";
            this.f_name_lbl.Size = new System.Drawing.Size(93, 23);
            this.f_name_lbl.TabIndex = 16;
            this.f_name_lbl.Text = "First Name";
            // 
            // f_name_textbox
            // 
            this.f_name_textbox.BackColor = System.Drawing.Color.White;
            this.f_name_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.f_name_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.f_name_textbox.ForeColor = System.Drawing.Color.Black;
            this.f_name_textbox.Location = new System.Drawing.Point(32, 202);
            this.f_name_textbox.Name = "f_name_textbox";
            this.f_name_textbox.Size = new System.Drawing.Size(180, 27);
            this.f_name_textbox.TabIndex = 15;
            // 
            // role_lbl
            // 
            this.role_lbl.AutoSize = true;
            this.role_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.role_lbl.Location = new System.Drawing.Point(237, 249);
            this.role_lbl.Name = "role_lbl";
            this.role_lbl.Size = new System.Drawing.Size(44, 23);
            this.role_lbl.TabIndex = 22;
            this.role_lbl.Text = "Role";
            // 
            // phone_lbl
            // 
            this.phone_lbl.AutoSize = true;
            this.phone_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phone_lbl.Location = new System.Drawing.Point(28, 249);
            this.phone_lbl.Name = "phone_lbl";
            this.phone_lbl.Size = new System.Drawing.Size(59, 23);
            this.phone_lbl.TabIndex = 20;
            this.phone_lbl.Text = "Phone";
            // 
            // phone_textbox
            // 
            this.phone_textbox.BackColor = System.Drawing.Color.White;
            this.phone_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.phone_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phone_textbox.ForeColor = System.Drawing.Color.Black;
            this.phone_textbox.Location = new System.Drawing.Point(32, 281);
            this.phone_textbox.Name = "phone_textbox";
            this.phone_textbox.Size = new System.Drawing.Size(180, 27);
            this.phone_textbox.TabIndex = 19;
            // 
            // role_combobox
            // 
            this.role_combobox.BackColor = System.Drawing.Color.White;
            this.role_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.role_combobox.ForeColor = System.Drawing.Color.Black;
            this.role_combobox.FormattingEnabled = true;
            this.role_combobox.Items.AddRange(new object[] {
            "Admin",
            "Customer",
            "Pharmacist"});
            this.role_combobox.Location = new System.Drawing.Point(241, 281);
            this.role_combobox.MaxDropDownItems = 3;
            this.role_combobox.Name = "role_combobox";
            this.role_combobox.Size = new System.Drawing.Size(180, 28);
            this.role_combobox.TabIndex = 23;
            // 
            // add_btn
            // 
            this.add_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.add_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.add_btn.FlatAppearance.BorderSize = 0;
            this.add_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.add_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_btn.ForeColor = System.Drawing.Color.White;
            this.add_btn.Location = new System.Drawing.Point(321, 359);
            this.add_btn.Name = "add_btn";
            this.add_btn.Size = new System.Drawing.Size(100, 36);
            this.add_btn.TabIndex = 24;
            this.add_btn.Text = "Add";
            this.add_btn.UseVisualStyleBackColor = false;
            this.add_btn.Click += new System.EventHandler(this.add_btn_Click);
            // 
            // UserAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.add_btn);
            this.Controls.Add(this.role_combobox);
            this.Controls.Add(this.role_lbl);
            this.Controls.Add(this.phone_lbl);
            this.Controls.Add(this.phone_textbox);
            this.Controls.Add(this.l_name_lbl);
            this.Controls.Add(this.l_name_textbox);
            this.Controls.Add(this.f_name_lbl);
            this.Controls.Add(this.f_name_textbox);
            this.Controls.Add(this.password_lbl);
            this.Controls.Add(this.password_textbox);
            this.Controls.Add(this.email_lbl);
            this.Controls.Add(this.email_textbox);
            this.Controls.Add(this.close_btn);
            this.Controls.Add(this.heading);
            this.Name = "UserAdd";
            this.Size = new System.Drawing.Size(460, 450);
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox close_btn;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.TextBox email_textbox;
        private System.Windows.Forms.Label email_lbl;
        private System.Windows.Forms.Label password_lbl;
        private System.Windows.Forms.TextBox password_textbox;
        private System.Windows.Forms.Label l_name_lbl;
        private System.Windows.Forms.TextBox l_name_textbox;
        private System.Windows.Forms.Label f_name_lbl;
        private System.Windows.Forms.TextBox f_name_textbox;
        private System.Windows.Forms.Label role_lbl;
        private System.Windows.Forms.Label phone_lbl;
        private System.Windows.Forms.TextBox phone_textbox;
        private System.Windows.Forms.ComboBox role_combobox;
        private System.Windows.Forms.Button add_btn;
    }
}
