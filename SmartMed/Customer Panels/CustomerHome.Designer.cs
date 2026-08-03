namespace SmartMed.Customer_Panels
{
    partial class CustomerHome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerHome));
            this.search_panel = new System.Windows.Forms.Panel();
            this.clear_btn = new System.Windows.Forms.Button();
            this.filter_combobox = new System.Windows.Forms.ComboBox();
            this.search_btn = new System.Windows.Forms.PictureBox();
            this.search_textbox = new System.Windows.Forms.TextBox();
            this.top_panel = new System.Windows.Forms.Panel();
            this.notification_btn = new System.Windows.Forms.PictureBox();
            this.heading = new System.Windows.Forms.Label();
            this.product_request_panel = new System.Windows.Forms.Panel();
            this.product_request_btn = new System.Windows.Forms.Button();
            this.pro_description_lbl = new System.Windows.Forms.Label();
            this.pro_title_lbl = new System.Windows.Forms.Label();
            this.prescription_decode_panel = new System.Windows.Forms.Panel();
            this.prescription_decode_btn = new System.Windows.Forms.Button();
            this.pres_description_lbl = new System.Windows.Forms.Label();
            this.pres_title_lbl = new System.Windows.Forms.Label();
            this.product_panel = new System.Windows.Forms.FlowLayoutPanel();
            this.search_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.search_btn)).BeginInit();
            this.top_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.notification_btn)).BeginInit();
            this.product_request_panel.SuspendLayout();
            this.prescription_decode_panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // search_panel
            // 
            this.search_panel.Controls.Add(this.clear_btn);
            this.search_panel.Controls.Add(this.filter_combobox);
            this.search_panel.Controls.Add(this.search_btn);
            this.search_panel.Controls.Add(this.search_textbox);
            this.search_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.search_panel.Location = new System.Drawing.Point(0, 80);
            this.search_panel.Name = "search_panel";
            this.search_panel.Size = new System.Drawing.Size(1256, 80);
            this.search_panel.TabIndex = 13;
            // 
            // clear_btn
            // 
            this.clear_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.clear_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.clear_btn.FlatAppearance.BorderSize = 0;
            this.clear_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clear_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clear_btn.ForeColor = System.Drawing.Color.White;
            this.clear_btn.Location = new System.Drawing.Point(666, 20);
            this.clear_btn.Name = "clear_btn";
            this.clear_btn.Size = new System.Drawing.Size(100, 30);
            this.clear_btn.TabIndex = 5;
            this.clear_btn.Text = "Clear";
            this.clear_btn.UseVisualStyleBackColor = false;
            this.clear_btn.Click += new System.EventHandler(this.clear_btn_Click);
            // 
            // filter_combobox
            // 
            this.filter_combobox.BackColor = System.Drawing.Color.White;
            this.filter_combobox.DropDownHeight = 120;
            this.filter_combobox.DropDownWidth = 200;
            this.filter_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.filter_combobox.ForeColor = System.Drawing.Color.Black;
            this.filter_combobox.FormattingEnabled = true;
            this.filter_combobox.IntegralHeight = false;
            this.filter_combobox.Items.AddRange(new object[] {
            "Antibiotics",
            "Painkillers",
            "Antihistamines",
            "Antidepressants",
            "Blood Pressure",
            "Diabetes",
            "Vitamins",
            "Cold & Flu",
            "Antifungals",
            "Gastrointestinal",
            "Respiratory",
            "Cardiovascular",
            "Sleep Aids",
            "Muscle Relaxants",
            "Skin Care"});
            this.filter_combobox.Location = new System.Drawing.Point(489, 20);
            this.filter_combobox.Name = "filter_combobox";
            this.filter_combobox.Size = new System.Drawing.Size(150, 28);
            this.filter_combobox.TabIndex = 2;
            // 
            // search_btn
            // 
            this.search_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.search_btn.Image = ((System.Drawing.Image)(resources.GetObject("search_btn.Image")));
            this.search_btn.Location = new System.Drawing.Point(426, 20);
            this.search_btn.Name = "search_btn";
            this.search_btn.Size = new System.Drawing.Size(30, 30);
            this.search_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.search_btn.TabIndex = 1;
            this.search_btn.TabStop = false;
            this.search_btn.Click += new System.EventHandler(this.search_btn_Click);
            // 
            // search_textbox
            // 
            this.search_textbox.BackColor = System.Drawing.Color.White;
            this.search_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.search_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.search_textbox.ForeColor = System.Drawing.Color.Black;
            this.search_textbox.Location = new System.Drawing.Point(26, 21);
            this.search_textbox.Name = "search_textbox";
            this.search_textbox.Size = new System.Drawing.Size(400, 27);
            this.search_textbox.TabIndex = 0;
            // 
            // top_panel
            // 
            this.top_panel.BackColor = System.Drawing.Color.Transparent;
            this.top_panel.Controls.Add(this.notification_btn);
            this.top_panel.Controls.Add(this.heading);
            this.top_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.top_panel.Location = new System.Drawing.Point(0, 0);
            this.top_panel.Name = "top_panel";
            this.top_panel.Size = new System.Drawing.Size(1256, 80);
            this.top_panel.TabIndex = 12;
            // 
            // notification_btn
            // 
            this.notification_btn.Image = ((System.Drawing.Image)(resources.GetObject("notification_btn.Image")));
            this.notification_btn.Location = new System.Drawing.Point(1153, 24);
            this.notification_btn.Name = "notification_btn";
            this.notification_btn.Size = new System.Drawing.Size(50, 50);
            this.notification_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.notification_btn.TabIndex = 6;
            this.notification_btn.TabStop = false;
            this.notification_btn.Click += new System.EventHandler(this.notification_btn_Click);
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(20, 24);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(86, 32);
            this.heading.TabIndex = 3;
            this.heading.Text = "Home";
            // 
            // product_request_panel
            // 
            this.product_request_panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.product_request_panel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.product_request_panel.Controls.Add(this.product_request_btn);
            this.product_request_panel.Controls.Add(this.pro_description_lbl);
            this.product_request_panel.Controls.Add(this.pro_title_lbl);
            this.product_request_panel.Location = new System.Drawing.Point(948, 166);
            this.product_request_panel.Name = "product_request_panel";
            this.product_request_panel.Size = new System.Drawing.Size(255, 220);
            this.product_request_panel.TabIndex = 15;
            // 
            // product_request_btn
            // 
            this.product_request_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.product_request_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.product_request_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.product_request_btn.ForeColor = System.Drawing.Color.White;
            this.product_request_btn.Location = new System.Drawing.Point(21, 151);
            this.product_request_btn.Name = "product_request_btn";
            this.product_request_btn.Size = new System.Drawing.Size(216, 40);
            this.product_request_btn.TabIndex = 2;
            this.product_request_btn.Text = "Request Product";
            this.product_request_btn.UseVisualStyleBackColor = false;
            this.product_request_btn.Click += new System.EventHandler(this.product_request_btn_Click);
            // 
            // pro_description_lbl
            // 
            this.pro_description_lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pro_description_lbl.ForeColor = System.Drawing.Color.White;
            this.pro_description_lbl.Location = new System.Drawing.Point(17, 56);
            this.pro_description_lbl.Name = "pro_description_lbl";
            this.pro_description_lbl.Size = new System.Drawing.Size(220, 65);
            this.pro_description_lbl.TabIndex = 1;
            this.pro_description_lbl.Text = "If you want to request any products to be added, add your request here.";
            // 
            // pro_title_lbl
            // 
            this.pro_title_lbl.AutoSize = true;
            this.pro_title_lbl.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pro_title_lbl.ForeColor = System.Drawing.Color.White;
            this.pro_title_lbl.Location = new System.Drawing.Point(17, 23);
            this.pro_title_lbl.Name = "pro_title_lbl";
            this.pro_title_lbl.Size = new System.Drawing.Size(142, 23);
            this.pro_title_lbl.TabIndex = 0;
            this.pro_title_lbl.Text = "Product Request";
            // 
            // prescription_decode_panel
            // 
            this.prescription_decode_panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.prescription_decode_panel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.prescription_decode_panel.Controls.Add(this.prescription_decode_btn);
            this.prescription_decode_panel.Controls.Add(this.pres_description_lbl);
            this.prescription_decode_panel.Controls.Add(this.pres_title_lbl);
            this.prescription_decode_panel.Location = new System.Drawing.Point(948, 415);
            this.prescription_decode_panel.Name = "prescription_decode_panel";
            this.prescription_decode_panel.Size = new System.Drawing.Size(255, 220);
            this.prescription_decode_panel.TabIndex = 16;
            // 
            // prescription_decode_btn
            // 
            this.prescription_decode_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.prescription_decode_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.prescription_decode_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.prescription_decode_btn.ForeColor = System.Drawing.Color.White;
            this.prescription_decode_btn.Location = new System.Drawing.Point(21, 151);
            this.prescription_decode_btn.Name = "prescription_decode_btn";
            this.prescription_decode_btn.Size = new System.Drawing.Size(216, 40);
            this.prescription_decode_btn.TabIndex = 2;
            this.prescription_decode_btn.Text = "Decode Prescription";
            this.prescription_decode_btn.UseVisualStyleBackColor = false;
            this.prescription_decode_btn.Click += new System.EventHandler(this.prescription_decode_btn_Click);
            // 
            // pres_description_lbl
            // 
            this.pres_description_lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pres_description_lbl.ForeColor = System.Drawing.Color.White;
            this.pres_description_lbl.Location = new System.Drawing.Point(17, 56);
            this.pres_description_lbl.Name = "pres_description_lbl";
            this.pres_description_lbl.Size = new System.Drawing.Size(220, 65);
            this.pres_description_lbl.TabIndex = 1;
            this.pres_description_lbl.Text = "You can decode your prescription and knownits content by uploading it here.";
            // 
            // pres_title_lbl
            // 
            this.pres_title_lbl.AutoSize = true;
            this.pres_title_lbl.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pres_title_lbl.ForeColor = System.Drawing.Color.White;
            this.pres_title_lbl.Location = new System.Drawing.Point(17, 23);
            this.pres_title_lbl.Name = "pres_title_lbl";
            this.pres_title_lbl.Size = new System.Drawing.Size(171, 23);
            this.pres_title_lbl.TabIndex = 0;
            this.pres_title_lbl.Text = "Prescription Decode";
            // 
            // product_panel
            // 
            this.product_panel.AutoScroll = true;
            this.product_panel.Location = new System.Drawing.Point(14, 166);
            this.product_panel.Name = "product_panel";
            this.product_panel.Padding = new System.Windows.Forms.Padding(10);
            this.product_panel.Size = new System.Drawing.Size(911, 540);
            this.product_panel.TabIndex = 17;
            // 
            // CustomerHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1256, 706);
            this.Controls.Add(this.product_panel);
            this.Controls.Add(this.prescription_decode_panel);
            this.Controls.Add(this.product_request_panel);
            this.Controls.Add(this.search_panel);
            this.Controls.Add(this.top_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CustomerHome";
            this.Text = "CustomerHome";
            this.search_panel.ResumeLayout(false);
            this.search_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.search_btn)).EndInit();
            this.top_panel.ResumeLayout(false);
            this.top_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.notification_btn)).EndInit();
            this.product_request_panel.ResumeLayout(false);
            this.product_request_panel.PerformLayout();
            this.prescription_decode_panel.ResumeLayout(false);
            this.prescription_decode_panel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel search_panel;
        private System.Windows.Forms.Button clear_btn;
        private System.Windows.Forms.ComboBox filter_combobox;
        private System.Windows.Forms.PictureBox search_btn;
        private System.Windows.Forms.TextBox search_textbox;
        private System.Windows.Forms.Panel top_panel;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Panel product_request_panel;
        private System.Windows.Forms.Button product_request_btn;
        private System.Windows.Forms.Label pro_description_lbl;
        private System.Windows.Forms.Label pro_title_lbl;
        private System.Windows.Forms.Panel prescription_decode_panel;
        private System.Windows.Forms.Button prescription_decode_btn;
        private System.Windows.Forms.Label pres_description_lbl;
        private System.Windows.Forms.Label pres_title_lbl;
        private System.Windows.Forms.PictureBox notification_btn;
        private System.Windows.Forms.FlowLayoutPanel product_panel;
    }
}