namespace SmartMed.Cards
{
    partial class ProductAdd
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductAdd));
            this.close_btn = new System.Windows.Forms.PictureBox();
            this.heading = new System.Windows.Forms.Label();
            this.name_textbox = new System.Windows.Forms.TextBox();
            this.name_lbl = new System.Windows.Forms.Label();
            this.generic_name_lbl = new System.Windows.Forms.Label();
            this.generic_name_textbox = new System.Windows.Forms.TextBox();
            this.image_lbl = new System.Windows.Forms.Label();
            this.price_textbox = new System.Windows.Forms.TextBox();
            this.category_lbl = new System.Windows.Forms.Label();
            this.price_lbl = new System.Windows.Forms.Label();
            this.details_lbl = new System.Windows.Forms.Label();
            this.details_textbox = new System.Windows.Forms.TextBox();
            this.add_btn = new System.Windows.Forms.Button();
            this.category_combobox = new System.Windows.Forms.ComboBox();
            this.image_picbox = new System.Windows.Forms.PictureBox();
            this.add_image_btn = new System.Windows.Forms.PictureBox();
            this.pres_lbl = new System.Windows.Forms.Label();
            this.pres_yes_checkbox = new System.Windows.Forms.CheckBox();
            this.pres_no_checkbox = new System.Windows.Forms.CheckBox();
            this.low_stock_lbl = new System.Windows.Forms.Label();
            this.low_stock_textbox = new System.Windows.Forms.TextBox();
            this.stock_quantity_lbl = new System.Windows.Forms.Label();
            this.stock_quantity_textbox = new System.Windows.Forms.TextBox();
            this.expire_lbl = new System.Windows.Forms.Label();
            this.expiry_datepicker = new System.Windows.Forms.DateTimePicker();
            this.manufacturer_lbl = new System.Windows.Forms.Label();
            this.manufacturer_textbox = new System.Windows.Forms.TextBox();
            this.dosage_lbl = new System.Windows.Forms.Label();
            this.dosage_textbox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.image_picbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.add_image_btn)).BeginInit();
            this.SuspendLayout();
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(383, 27);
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
            this.heading.Location = new System.Drawing.Point(28, 27);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(167, 32);
            this.heading.TabIndex = 9;
            this.heading.Text = "Add Product";
            // 
            // name_textbox
            // 
            this.name_textbox.BackColor = System.Drawing.Color.White;
            this.name_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.name_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_textbox.ForeColor = System.Drawing.Color.Black;
            this.name_textbox.Location = new System.Drawing.Point(34, 114);
            this.name_textbox.Name = "name_textbox";
            this.name_textbox.Size = new System.Drawing.Size(180, 27);
            this.name_textbox.TabIndex = 11;
            // 
            // name_lbl
            // 
            this.name_lbl.AutoSize = true;
            this.name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_lbl.Location = new System.Drawing.Point(30, 82);
            this.name_lbl.Name = "name_lbl";
            this.name_lbl.Size = new System.Drawing.Size(56, 23);
            this.name_lbl.TabIndex = 12;
            this.name_lbl.Text = "Name";
            // 
            // generic_name_lbl
            // 
            this.generic_name_lbl.AutoSize = true;
            this.generic_name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.generic_name_lbl.Location = new System.Drawing.Point(239, 82);
            this.generic_name_lbl.Name = "generic_name_lbl";
            this.generic_name_lbl.Size = new System.Drawing.Size(119, 23);
            this.generic_name_lbl.TabIndex = 14;
            this.generic_name_lbl.Text = "Generic Name";
            // 
            // generic_name_textbox
            // 
            this.generic_name_textbox.BackColor = System.Drawing.Color.White;
            this.generic_name_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.generic_name_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.generic_name_textbox.ForeColor = System.Drawing.Color.Black;
            this.generic_name_textbox.Location = new System.Drawing.Point(243, 114);
            this.generic_name_textbox.Name = "generic_name_textbox";
            this.generic_name_textbox.Size = new System.Drawing.Size(180, 27);
            this.generic_name_textbox.TabIndex = 13;
            // 
            // image_lbl
            // 
            this.image_lbl.AutoSize = true;
            this.image_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.image_lbl.Location = new System.Drawing.Point(239, 149);
            this.image_lbl.Name = "image_lbl";
            this.image_lbl.Size = new System.Drawing.Size(58, 23);
            this.image_lbl.TabIndex = 18;
            this.image_lbl.Text = "Image";
            // 
            // price_textbox
            // 
            this.price_textbox.BackColor = System.Drawing.Color.White;
            this.price_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.price_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price_textbox.ForeColor = System.Drawing.Color.Black;
            this.price_textbox.Location = new System.Drawing.Point(243, 249);
            this.price_textbox.Name = "price_textbox";
            this.price_textbox.Size = new System.Drawing.Size(180, 27);
            this.price_textbox.TabIndex = 17;
            // 
            // category_lbl
            // 
            this.category_lbl.AutoSize = true;
            this.category_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.category_lbl.Location = new System.Drawing.Point(30, 149);
            this.category_lbl.Name = "category_lbl";
            this.category_lbl.Size = new System.Drawing.Size(81, 23);
            this.category_lbl.TabIndex = 16;
            this.category_lbl.Text = "Category";
            // 
            // price_lbl
            // 
            this.price_lbl.AutoSize = true;
            this.price_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price_lbl.Location = new System.Drawing.Point(239, 217);
            this.price_lbl.Name = "price_lbl";
            this.price_lbl.Size = new System.Drawing.Size(47, 23);
            this.price_lbl.TabIndex = 22;
            this.price_lbl.Text = "Price";
            // 
            // details_lbl
            // 
            this.details_lbl.AutoSize = true;
            this.details_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.details_lbl.Location = new System.Drawing.Point(30, 217);
            this.details_lbl.Name = "details_lbl";
            this.details_lbl.Size = new System.Drawing.Size(61, 23);
            this.details_lbl.TabIndex = 20;
            this.details_lbl.Text = "Details";
            // 
            // details_textbox
            // 
            this.details_textbox.BackColor = System.Drawing.Color.White;
            this.details_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.details_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.details_textbox.ForeColor = System.Drawing.Color.Black;
            this.details_textbox.Location = new System.Drawing.Point(34, 249);
            this.details_textbox.Multiline = true;
            this.details_textbox.Name = "details_textbox";
            this.details_textbox.Size = new System.Drawing.Size(180, 112);
            this.details_textbox.TabIndex = 19;
            // 
            // add_btn
            // 
            this.add_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.add_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.add_btn.FlatAppearance.BorderSize = 0;
            this.add_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.add_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_btn.ForeColor = System.Drawing.Color.White;
            this.add_btn.Location = new System.Drawing.Point(323, 584);
            this.add_btn.Name = "add_btn";
            this.add_btn.Size = new System.Drawing.Size(100, 36);
            this.add_btn.TabIndex = 24;
            this.add_btn.Text = "Add";
            this.add_btn.UseVisualStyleBackColor = false;
            this.add_btn.Click += new System.EventHandler(this.add_btn_Click);
            // 
            // category_combobox
            // 
            this.category_combobox.BackColor = System.Drawing.Color.White;
            this.category_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.category_combobox.ForeColor = System.Drawing.Color.Black;
            this.category_combobox.FormattingEnabled = true;
            this.category_combobox.Items.AddRange(new object[] {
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
            this.category_combobox.Location = new System.Drawing.Point(34, 181);
            this.category_combobox.MaxDropDownItems = 3;
            this.category_combobox.Name = "category_combobox";
            this.category_combobox.Size = new System.Drawing.Size(180, 28);
            this.category_combobox.TabIndex = 25;
            // 
            // image_picbox
            // 
            this.image_picbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.image_picbox.Location = new System.Drawing.Point(243, 181);
            this.image_picbox.Name = "image_picbox";
            this.image_picbox.Size = new System.Drawing.Size(132, 28);
            this.image_picbox.TabIndex = 26;
            this.image_picbox.TabStop = false;
            // 
            // add_image_btn
            // 
            this.add_image_btn.Image = ((System.Drawing.Image)(resources.GetObject("add_image_btn.Image")));
            this.add_image_btn.Location = new System.Drawing.Point(383, 181);
            this.add_image_btn.Name = "add_image_btn";
            this.add_image_btn.Size = new System.Drawing.Size(30, 30);
            this.add_image_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.add_image_btn.TabIndex = 27;
            this.add_image_btn.TabStop = false;
            this.add_image_btn.Click += new System.EventHandler(this.add_image_btn_Click);
            // 
            // pres_lbl
            // 
            this.pres_lbl.AutoSize = true;
            this.pres_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pres_lbl.Location = new System.Drawing.Point(239, 297);
            this.pres_lbl.Name = "pres_lbl";
            this.pres_lbl.Size = new System.Drawing.Size(177, 23);
            this.pres_lbl.TabIndex = 29;
            this.pres_lbl.Text = "Rescription Required?";
            // 
            // pres_yes_checkbox
            // 
            this.pres_yes_checkbox.AutoSize = true;
            this.pres_yes_checkbox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pres_yes_checkbox.Location = new System.Drawing.Point(243, 334);
            this.pres_yes_checkbox.Name = "pres_yes_checkbox";
            this.pres_yes_checkbox.Size = new System.Drawing.Size(49, 20);
            this.pres_yes_checkbox.TabIndex = 30;
            this.pres_yes_checkbox.Text = "Yes";
            this.pres_yes_checkbox.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pres_yes_checkbox.UseVisualStyleBackColor = true;
            // 
            // pres_no_checkbox
            // 
            this.pres_no_checkbox.AutoSize = true;
            this.pres_no_checkbox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pres_no_checkbox.Location = new System.Drawing.Point(314, 334);
            this.pres_no_checkbox.Name = "pres_no_checkbox";
            this.pres_no_checkbox.Size = new System.Drawing.Size(43, 20);
            this.pres_no_checkbox.TabIndex = 31;
            this.pres_no_checkbox.Text = "No";
            this.pres_no_checkbox.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pres_no_checkbox.UseVisualStyleBackColor = true;
            // 
            // low_stock_lbl
            // 
            this.low_stock_lbl.AutoSize = true;
            this.low_stock_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.low_stock_lbl.Location = new System.Drawing.Point(239, 451);
            this.low_stock_lbl.Name = "low_stock_lbl";
            this.low_stock_lbl.Size = new System.Drawing.Size(130, 23);
            this.low_stock_lbl.TabIndex = 35;
            this.low_stock_lbl.Text = "Low Stock Limit";
            // 
            // low_stock_textbox
            // 
            this.low_stock_textbox.BackColor = System.Drawing.Color.White;
            this.low_stock_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.low_stock_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.low_stock_textbox.ForeColor = System.Drawing.Color.Black;
            this.low_stock_textbox.Location = new System.Drawing.Point(243, 483);
            this.low_stock_textbox.Name = "low_stock_textbox";
            this.low_stock_textbox.Size = new System.Drawing.Size(180, 27);
            this.low_stock_textbox.TabIndex = 34;
            // 
            // stock_quantity_lbl
            // 
            this.stock_quantity_lbl.AutoSize = true;
            this.stock_quantity_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stock_quantity_lbl.Location = new System.Drawing.Point(30, 451);
            this.stock_quantity_lbl.Name = "stock_quantity_lbl";
            this.stock_quantity_lbl.Size = new System.Drawing.Size(124, 23);
            this.stock_quantity_lbl.TabIndex = 33;
            this.stock_quantity_lbl.Text = "Stock Quantity";
            // 
            // stock_quantity_textbox
            // 
            this.stock_quantity_textbox.BackColor = System.Drawing.Color.White;
            this.stock_quantity_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.stock_quantity_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stock_quantity_textbox.ForeColor = System.Drawing.Color.Black;
            this.stock_quantity_textbox.Location = new System.Drawing.Point(34, 483);
            this.stock_quantity_textbox.Name = "stock_quantity_textbox";
            this.stock_quantity_textbox.Size = new System.Drawing.Size(180, 27);
            this.stock_quantity_textbox.TabIndex = 32;
            // 
            // expire_lbl
            // 
            this.expire_lbl.AutoSize = true;
            this.expire_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expire_lbl.Location = new System.Drawing.Point(30, 524);
            this.expire_lbl.Name = "expire_lbl";
            this.expire_lbl.Size = new System.Drawing.Size(99, 23);
            this.expire_lbl.TabIndex = 36;
            this.expire_lbl.Text = "Expiry Date";
            // 
            // expiry_datepicker
            // 
            this.expiry_datepicker.CalendarFont = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expiry_datepicker.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expiry_datepicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.expiry_datepicker.Location = new System.Drawing.Point(34, 561);
            this.expiry_datepicker.Name = "expiry_datepicker";
            this.expiry_datepicker.Size = new System.Drawing.Size(180, 25);
            this.expiry_datepicker.TabIndex = 37;
            // 
            // manufacturer_lbl
            // 
            this.manufacturer_lbl.AutoSize = true;
            this.manufacturer_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturer_lbl.Location = new System.Drawing.Point(239, 376);
            this.manufacturer_lbl.Name = "manufacturer_lbl";
            this.manufacturer_lbl.Size = new System.Drawing.Size(115, 23);
            this.manufacturer_lbl.TabIndex = 41;
            this.manufacturer_lbl.Text = "Manufacturer";
            // 
            // manufacturer_textbox
            // 
            this.manufacturer_textbox.BackColor = System.Drawing.Color.White;
            this.manufacturer_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.manufacturer_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturer_textbox.ForeColor = System.Drawing.Color.Black;
            this.manufacturer_textbox.Location = new System.Drawing.Point(243, 408);
            this.manufacturer_textbox.Name = "manufacturer_textbox";
            this.manufacturer_textbox.Size = new System.Drawing.Size(180, 27);
            this.manufacturer_textbox.TabIndex = 40;
            // 
            // dosage_lbl
            // 
            this.dosage_lbl.AutoSize = true;
            this.dosage_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dosage_lbl.Location = new System.Drawing.Point(30, 376);
            this.dosage_lbl.Name = "dosage_lbl";
            this.dosage_lbl.Size = new System.Drawing.Size(67, 23);
            this.dosage_lbl.TabIndex = 39;
            this.dosage_lbl.Text = "Dosage";
            // 
            // dosage_textbox
            // 
            this.dosage_textbox.BackColor = System.Drawing.Color.White;
            this.dosage_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dosage_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dosage_textbox.ForeColor = System.Drawing.Color.Black;
            this.dosage_textbox.Location = new System.Drawing.Point(34, 408);
            this.dosage_textbox.Name = "dosage_textbox";
            this.dosage_textbox.Size = new System.Drawing.Size(180, 27);
            this.dosage_textbox.TabIndex = 38;
            // 
            // ProductAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.manufacturer_lbl);
            this.Controls.Add(this.manufacturer_textbox);
            this.Controls.Add(this.dosage_lbl);
            this.Controls.Add(this.dosage_textbox);
            this.Controls.Add(this.expiry_datepicker);
            this.Controls.Add(this.expire_lbl);
            this.Controls.Add(this.low_stock_lbl);
            this.Controls.Add(this.low_stock_textbox);
            this.Controls.Add(this.stock_quantity_lbl);
            this.Controls.Add(this.stock_quantity_textbox);
            this.Controls.Add(this.pres_no_checkbox);
            this.Controls.Add(this.pres_yes_checkbox);
            this.Controls.Add(this.pres_lbl);
            this.Controls.Add(this.add_image_btn);
            this.Controls.Add(this.image_picbox);
            this.Controls.Add(this.category_combobox);
            this.Controls.Add(this.add_btn);
            this.Controls.Add(this.price_lbl);
            this.Controls.Add(this.details_lbl);
            this.Controls.Add(this.details_textbox);
            this.Controls.Add(this.image_lbl);
            this.Controls.Add(this.price_textbox);
            this.Controls.Add(this.category_lbl);
            this.Controls.Add(this.generic_name_lbl);
            this.Controls.Add(this.generic_name_textbox);
            this.Controls.Add(this.name_lbl);
            this.Controls.Add(this.name_textbox);
            this.Controls.Add(this.close_btn);
            this.Controls.Add(this.heading);
            this.Name = "ProductAdd";
            this.Size = new System.Drawing.Size(460, 660);
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.image_picbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.add_image_btn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox close_btn;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.TextBox name_textbox;
        private System.Windows.Forms.Label name_lbl;
        private System.Windows.Forms.Label generic_name_lbl;
        private System.Windows.Forms.TextBox generic_name_textbox;
        private System.Windows.Forms.Label image_lbl;
        private System.Windows.Forms.TextBox price_textbox;
        private System.Windows.Forms.Label category_lbl;
        private System.Windows.Forms.Label price_lbl;
        private System.Windows.Forms.Label details_lbl;
        private System.Windows.Forms.TextBox details_textbox;
        private System.Windows.Forms.Button add_btn;
        private System.Windows.Forms.ComboBox category_combobox;
        private System.Windows.Forms.PictureBox image_picbox;
        private System.Windows.Forms.PictureBox add_image_btn;
        private System.Windows.Forms.Label pres_lbl;
        private System.Windows.Forms.CheckBox pres_yes_checkbox;
        private System.Windows.Forms.CheckBox pres_no_checkbox;
        private System.Windows.Forms.Label low_stock_lbl;
        private System.Windows.Forms.TextBox low_stock_textbox;
        private System.Windows.Forms.Label stock_quantity_lbl;
        private System.Windows.Forms.TextBox stock_quantity_textbox;
        private System.Windows.Forms.Label expire_lbl;
        private System.Windows.Forms.DateTimePicker expiry_datepicker;
        private System.Windows.Forms.Label manufacturer_lbl;
        private System.Windows.Forms.TextBox manufacturer_textbox;
        private System.Windows.Forms.Label dosage_lbl;
        private System.Windows.Forms.TextBox dosage_textbox;
    }
}
