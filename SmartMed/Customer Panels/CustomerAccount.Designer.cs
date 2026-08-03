namespace SmartMed.Customer_Panels
{
    partial class CustomerAccount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerAccount));
            this.top_panel = new System.Windows.Forms.Panel();
            this.heading = new System.Windows.Forms.Label();
            this.profile_panel = new System.Windows.Forms.Panel();
            this.postal_code_lbl = new System.Windows.Forms.Label();
            this.postal_code_textbox = new System.Windows.Forms.TextBox();
            this.city_lbl = new System.Windows.Forms.Label();
            this.city_textbox = new System.Windows.Forms.TextBox();
            this.address_02_lbl = new System.Windows.Forms.Label();
            this.address_02_textbox = new System.Windows.Forms.TextBox();
            this.address_01_lbl = new System.Windows.Forms.Label();
            this.address_01_textbox = new System.Windows.Forms.TextBox();
            this.dob_datepicker = new System.Windows.Forms.DateTimePicker();
            this.delete_btn = new System.Windows.Forms.Button();
            this.update_btn = new System.Windows.Forms.Button();
            this.dob_lbl = new System.Windows.Forms.Label();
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
            this.top_panel.SuspendLayout();
            this.profile_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profile_pic)).BeginInit();
            this.SuspendLayout();
            // 
            // top_panel
            // 
            this.top_panel.BackColor = System.Drawing.Color.Transparent;
            this.top_panel.Controls.Add(this.heading);
            this.top_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.top_panel.Location = new System.Drawing.Point(0, 0);
            this.top_panel.Name = "top_panel";
            this.top_panel.Size = new System.Drawing.Size(1256, 80);
            this.top_panel.TabIndex = 15;
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(20, 24);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(117, 32);
            this.heading.TabIndex = 3;
            this.heading.Text = "Account";
            // 
            // profile_panel
            // 
            this.profile_panel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.profile_panel.Controls.Add(this.postal_code_lbl);
            this.profile_panel.Controls.Add(this.postal_code_textbox);
            this.profile_panel.Controls.Add(this.city_lbl);
            this.profile_panel.Controls.Add(this.city_textbox);
            this.profile_panel.Controls.Add(this.address_02_lbl);
            this.profile_panel.Controls.Add(this.address_02_textbox);
            this.profile_panel.Controls.Add(this.address_01_lbl);
            this.profile_panel.Controls.Add(this.address_01_textbox);
            this.profile_panel.Controls.Add(this.dob_datepicker);
            this.profile_panel.Controls.Add(this.delete_btn);
            this.profile_panel.Controls.Add(this.update_btn);
            this.profile_panel.Controls.Add(this.dob_lbl);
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
            this.profile_panel.Location = new System.Drawing.Point(26, 102);
            this.profile_panel.Name = "profile_panel";
            this.profile_panel.Size = new System.Drawing.Size(780, 520);
            this.profile_panel.TabIndex = 16;
            // 
            // postal_code_lbl
            // 
            this.postal_code_lbl.AutoSize = true;
            this.postal_code_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.postal_code_lbl.Location = new System.Drawing.Point(542, 416);
            this.postal_code_lbl.Name = "postal_code_lbl";
            this.postal_code_lbl.Size = new System.Drawing.Size(100, 23);
            this.postal_code_lbl.TabIndex = 52;
            this.postal_code_lbl.Text = "Postal Code";
            // 
            // postal_code_textbox
            // 
            this.postal_code_textbox.BackColor = System.Drawing.Color.White;
            this.postal_code_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.postal_code_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.postal_code_textbox.ForeColor = System.Drawing.Color.Black;
            this.postal_code_textbox.Location = new System.Drawing.Point(546, 448);
            this.postal_code_textbox.Name = "postal_code_textbox";
            this.postal_code_textbox.Size = new System.Drawing.Size(200, 27);
            this.postal_code_textbox.TabIndex = 51;
            // 
            // city_lbl
            // 
            this.city_lbl.AutoSize = true;
            this.city_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.city_lbl.Location = new System.Drawing.Point(542, 326);
            this.city_lbl.Name = "city_lbl";
            this.city_lbl.Size = new System.Drawing.Size(40, 23);
            this.city_lbl.TabIndex = 50;
            this.city_lbl.Text = "City";
            // 
            // city_textbox
            // 
            this.city_textbox.BackColor = System.Drawing.Color.White;
            this.city_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.city_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.city_textbox.ForeColor = System.Drawing.Color.Black;
            this.city_textbox.Location = new System.Drawing.Point(546, 358);
            this.city_textbox.Name = "city_textbox";
            this.city_textbox.Size = new System.Drawing.Size(200, 27);
            this.city_textbox.TabIndex = 49;
            // 
            // address_02_lbl
            // 
            this.address_02_lbl.AutoSize = true;
            this.address_02_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.address_02_lbl.Location = new System.Drawing.Point(542, 239);
            this.address_02_lbl.Name = "address_02_lbl";
            this.address_02_lbl.Size = new System.Drawing.Size(129, 23);
            this.address_02_lbl.TabIndex = 48;
            this.address_02_lbl.Text = "Address Line 02";
            // 
            // address_02_textbox
            // 
            this.address_02_textbox.BackColor = System.Drawing.Color.White;
            this.address_02_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.address_02_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.address_02_textbox.ForeColor = System.Drawing.Color.Black;
            this.address_02_textbox.Location = new System.Drawing.Point(546, 271);
            this.address_02_textbox.Name = "address_02_textbox";
            this.address_02_textbox.Size = new System.Drawing.Size(200, 27);
            this.address_02_textbox.TabIndex = 47;
            // 
            // address_01_lbl
            // 
            this.address_01_lbl.AutoSize = true;
            this.address_01_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.address_01_lbl.Location = new System.Drawing.Point(542, 149);
            this.address_01_lbl.Name = "address_01_lbl";
            this.address_01_lbl.Size = new System.Drawing.Size(117, 23);
            this.address_01_lbl.TabIndex = 46;
            this.address_01_lbl.Text = "Adress Line 01";
            // 
            // address_01_textbox
            // 
            this.address_01_textbox.BackColor = System.Drawing.Color.White;
            this.address_01_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.address_01_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.address_01_textbox.ForeColor = System.Drawing.Color.Black;
            this.address_01_textbox.Location = new System.Drawing.Point(546, 181);
            this.address_01_textbox.Name = "address_01_textbox";
            this.address_01_textbox.Size = new System.Drawing.Size(200, 27);
            this.address_01_textbox.TabIndex = 45;
            // 
            // dob_datepicker
            // 
            this.dob_datepicker.CalendarFont = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dob_datepicker.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dob_datepicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dob_datepicker.Location = new System.Drawing.Point(286, 365);
            this.dob_datepicker.Name = "dob_datepicker";
            this.dob_datepicker.Size = new System.Drawing.Size(200, 30);
            this.dob_datepicker.TabIndex = 44;
            // 
            // delete_btn
            // 
            this.delete_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.delete_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.delete_btn.FlatAppearance.BorderSize = 0;
            this.delete_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.delete_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete_btn.ForeColor = System.Drawing.Color.White;
            this.delete_btn.Location = new System.Drawing.Point(596, 42);
            this.delete_btn.Name = "delete_btn";
            this.delete_btn.Size = new System.Drawing.Size(150, 36);
            this.delete_btn.TabIndex = 43;
            this.delete_btn.Text = "Delete Account";
            this.delete_btn.UseVisualStyleBackColor = false;
            this.delete_btn.Click += new System.EventHandler(this.delete_btn_Click);
            // 
            // update_btn
            // 
            this.update_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.update_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.update_btn.FlatAppearance.BorderSize = 0;
            this.update_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.update_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update_btn.ForeColor = System.Drawing.Color.White;
            this.update_btn.Location = new System.Drawing.Point(470, 42);
            this.update_btn.Name = "update_btn";
            this.update_btn.Size = new System.Drawing.Size(100, 36);
            this.update_btn.TabIndex = 42;
            this.update_btn.Text = "Update";
            this.update_btn.UseVisualStyleBackColor = false;
            this.update_btn.Click += new System.EventHandler(this.update_btn_Click);
            // 
            // dob_lbl
            // 
            this.dob_lbl.AutoSize = true;
            this.dob_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dob_lbl.Location = new System.Drawing.Point(282, 333);
            this.dob_lbl.Name = "dob_lbl";
            this.dob_lbl.Size = new System.Drawing.Size(108, 23);
            this.dob_lbl.TabIndex = 34;
            this.dob_lbl.Text = "Date of Birth";
            // 
            // phone_lbl
            // 
            this.phone_lbl.AutoSize = true;
            this.phone_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phone_lbl.Location = new System.Drawing.Point(39, 333);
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
            this.phone_textbox.Location = new System.Drawing.Point(43, 365);
            this.phone_textbox.Name = "phone_textbox";
            this.phone_textbox.Size = new System.Drawing.Size(200, 27);
            this.phone_textbox.TabIndex = 32;
            // 
            // l_name_lbl
            // 
            this.l_name_lbl.AutoSize = true;
            this.l_name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_name_lbl.Location = new System.Drawing.Point(282, 239);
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
            this.l_name_textbox.Location = new System.Drawing.Point(286, 271);
            this.l_name_textbox.Name = "l_name_textbox";
            this.l_name_textbox.Size = new System.Drawing.Size(200, 27);
            this.l_name_textbox.TabIndex = 30;
            // 
            // f_name_lbl
            // 
            this.f_name_lbl.AutoSize = true;
            this.f_name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.f_name_lbl.Location = new System.Drawing.Point(39, 239);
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
            this.f_name_textbox.Location = new System.Drawing.Point(43, 271);
            this.f_name_textbox.Name = "f_name_textbox";
            this.f_name_textbox.Size = new System.Drawing.Size(200, 27);
            this.f_name_textbox.TabIndex = 28;
            // 
            // password_lbl
            // 
            this.password_lbl.AutoSize = true;
            this.password_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_lbl.Location = new System.Drawing.Point(282, 149);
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
            this.password_textbox.Location = new System.Drawing.Point(286, 181);
            this.password_textbox.Name = "password_textbox";
            this.password_textbox.Size = new System.Drawing.Size(200, 27);
            this.password_textbox.TabIndex = 26;
            // 
            // email_lbl
            // 
            this.email_lbl.AutoSize = true;
            this.email_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_lbl.Location = new System.Drawing.Point(39, 149);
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
            this.email_textbox.Location = new System.Drawing.Point(43, 181);
            this.email_textbox.Name = "email_textbox";
            this.email_textbox.Size = new System.Drawing.Size(200, 27);
            this.email_textbox.TabIndex = 24;
            // 
            // profile_pic
            // 
            this.profile_pic.Image = ((System.Drawing.Image)(resources.GetObject("profile_pic.Image")));
            this.profile_pic.Location = new System.Drawing.Point(42, 42);
            this.profile_pic.Name = "profile_pic";
            this.profile_pic.Size = new System.Drawing.Size(80, 80);
            this.profile_pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.profile_pic.TabIndex = 0;
            this.profile_pic.TabStop = false;
            // 
            // CustomerAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1256, 753);
            this.Controls.Add(this.profile_panel);
            this.Controls.Add(this.top_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CustomerAccount";
            this.Text = "CustomerAccount";
            this.top_panel.ResumeLayout(false);
            this.top_panel.PerformLayout();
            this.profile_panel.ResumeLayout(false);
            this.profile_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profile_pic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel top_panel;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Panel profile_panel;
        private System.Windows.Forms.Button update_btn;
        private System.Windows.Forms.Label dob_lbl;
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
        private System.Windows.Forms.PictureBox profile_pic;
        private System.Windows.Forms.Button delete_btn;
        private System.Windows.Forms.Label postal_code_lbl;
        private System.Windows.Forms.TextBox postal_code_textbox;
        private System.Windows.Forms.Label city_lbl;
        private System.Windows.Forms.TextBox city_textbox;
        private System.Windows.Forms.Label address_02_lbl;
        private System.Windows.Forms.TextBox address_02_textbox;
        private System.Windows.Forms.Label address_01_lbl;
        private System.Windows.Forms.TextBox address_01_textbox;
        private System.Windows.Forms.DateTimePicker dob_datepicker;
    }
}