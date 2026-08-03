namespace SmartMed.Cards
{
    partial class ProductEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductEdit));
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
            this.category_combobox = new System.Windows.Forms.ComboBox();
            this.pres_lbl = new System.Windows.Forms.Label();
            this.pres_yes_checkbox = new System.Windows.Forms.CheckBox();
            this.pres_no_checkbox = new System.Windows.Forms.CheckBox();
            this.low_stock_lbl = new System.Windows.Forms.Label();
            this.low_stock_textbox = new System.Windows.Forms.TextBox();
            this.stock_quantity_lbl = new System.Windows.Forms.Label();
            this.stock_quantity_textbox = new System.Windows.Forms.TextBox();
            this.expire_lbl = new System.Windows.Forms.Label();
            this.expiry_datepicker = new System.Windows.Forms.DateTimePicker();
            this.productid_combobox = new System.Windows.Forms.ComboBox();
            this.productid_lbl = new System.Windows.Forms.Label();
            this.add_image_btn = new System.Windows.Forms.PictureBox();
            this.image_picbox = new System.Windows.Forms.PictureBox();
            this.close_btn = new System.Windows.Forms.PictureBox();
            this.update_btn = new System.Windows.Forms.Button();
            this.delete_btn = new System.Windows.Forms.Button();
            this.percentage_lbl = new System.Windows.Forms.Label();
            this.percentage_textbox = new System.Windows.Forms.TextBox();
            this.startdate_datepicker = new System.Windows.Forms.DateTimePicker();
            this.startdate_lbl = new System.Windows.Forms.Label();
            this.enddate_datepicker = new System.Windows.Forms.DateTimePicker();
            this.enddate_lbl = new System.Windows.Forms.Label();
            this.description_lbl = new System.Windows.Forms.Label();
            this.description_textbox = new System.Windows.Forms.TextBox();
            this.sub_heading = new System.Windows.Forms.Label();
            this.manufacturer_lbl = new System.Windows.Forms.Label();
            this.manufacturer_textbox = new System.Windows.Forms.TextBox();
            this.dosage_lbl = new System.Windows.Forms.Label();
            this.dosage_textbox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.add_image_btn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.image_picbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            this.SuspendLayout();
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(27, 28);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(169, 32);
            this.heading.TabIndex = 9;
            this.heading.Text = "Edit Product";
            // 
            // name_textbox
            // 
            this.name_textbox.BackColor = System.Drawing.Color.White;
            this.name_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.name_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_textbox.ForeColor = System.Drawing.Color.Black;
            this.name_textbox.Location = new System.Drawing.Point(269, 116);
            this.name_textbox.Name = "name_textbox";
            this.name_textbox.Size = new System.Drawing.Size(200, 27);
            this.name_textbox.TabIndex = 11;
            this.name_textbox.TextChanged += new System.EventHandler(this.name_textbox_TextChanged);
            // 
            // name_lbl
            // 
            this.name_lbl.AutoSize = true;
            this.name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_lbl.Location = new System.Drawing.Point(265, 84);
            this.name_lbl.Name = "name_lbl";
            this.name_lbl.Size = new System.Drawing.Size(56, 23);
            this.name_lbl.TabIndex = 12;
            this.name_lbl.Text = "Name";
            this.name_lbl.Click += new System.EventHandler(this.name_lbl_Click);
            // 
            // generic_name_lbl
            // 
            this.generic_name_lbl.AutoSize = true;
            this.generic_name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.generic_name_lbl.Location = new System.Drawing.Point(502, 84);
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
            this.generic_name_textbox.Location = new System.Drawing.Point(506, 116);
            this.generic_name_textbox.Name = "generic_name_textbox";
            this.generic_name_textbox.Size = new System.Drawing.Size(200, 27);
            this.generic_name_textbox.TabIndex = 13;
            // 
            // image_lbl
            // 
            this.image_lbl.AutoSize = true;
            this.image_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.image_lbl.Location = new System.Drawing.Point(502, 228);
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
            this.price_textbox.Location = new System.Drawing.Point(269, 183);
            this.price_textbox.Name = "price_textbox";
            this.price_textbox.Size = new System.Drawing.Size(180, 27);
            this.price_textbox.TabIndex = 17;
            // 
            // category_lbl
            // 
            this.category_lbl.AutoSize = true;
            this.category_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.category_lbl.Location = new System.Drawing.Point(502, 154);
            this.category_lbl.Name = "category_lbl";
            this.category_lbl.Size = new System.Drawing.Size(81, 23);
            this.category_lbl.TabIndex = 16;
            this.category_lbl.Text = "Category";
            // 
            // price_lbl
            // 
            this.price_lbl.AutoSize = true;
            this.price_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price_lbl.Location = new System.Drawing.Point(265, 151);
            this.price_lbl.Name = "price_lbl";
            this.price_lbl.Size = new System.Drawing.Size(47, 23);
            this.price_lbl.TabIndex = 22;
            this.price_lbl.Text = "Price";
            // 
            // details_lbl
            // 
            this.details_lbl.AutoSize = true;
            this.details_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.details_lbl.Location = new System.Drawing.Point(29, 154);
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
            this.details_textbox.Location = new System.Drawing.Point(33, 186);
            this.details_textbox.Multiline = true;
            this.details_textbox.Name = "details_textbox";
            this.details_textbox.Size = new System.Drawing.Size(180, 94);
            this.details_textbox.TabIndex = 19;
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
            this.category_combobox.Location = new System.Drawing.Point(506, 186);
            this.category_combobox.MaxDropDownItems = 3;
            this.category_combobox.Name = "category_combobox";
            this.category_combobox.Size = new System.Drawing.Size(200, 28);
            this.category_combobox.TabIndex = 25;
            // 
            // pres_lbl
            // 
            this.pres_lbl.AutoSize = true;
            this.pres_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pres_lbl.Location = new System.Drawing.Point(265, 223);
            this.pres_lbl.Name = "pres_lbl";
            this.pres_lbl.Size = new System.Drawing.Size(177, 23);
            this.pres_lbl.TabIndex = 29;
            this.pres_lbl.Text = "Rescription Required?";
            // 
            // pres_yes_checkbox
            // 
            this.pres_yes_checkbox.AutoSize = true;
            this.pres_yes_checkbox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pres_yes_checkbox.Location = new System.Drawing.Point(269, 260);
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
            this.pres_no_checkbox.Location = new System.Drawing.Point(340, 260);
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
            this.low_stock_lbl.Location = new System.Drawing.Point(29, 369);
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
            this.low_stock_textbox.Location = new System.Drawing.Point(33, 401);
            this.low_stock_textbox.Name = "low_stock_textbox";
            this.low_stock_textbox.Size = new System.Drawing.Size(200, 27);
            this.low_stock_textbox.TabIndex = 34;
            // 
            // stock_quantity_lbl
            // 
            this.stock_quantity_lbl.AutoSize = true;
            this.stock_quantity_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stock_quantity_lbl.Location = new System.Drawing.Point(28, 297);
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
            this.stock_quantity_textbox.Location = new System.Drawing.Point(32, 329);
            this.stock_quantity_textbox.Name = "stock_quantity_textbox";
            this.stock_quantity_textbox.Size = new System.Drawing.Size(200, 27);
            this.stock_quantity_textbox.TabIndex = 32;
            // 
            // expire_lbl
            // 
            this.expire_lbl.AutoSize = true;
            this.expire_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expire_lbl.Location = new System.Drawing.Point(265, 289);
            this.expire_lbl.Name = "expire_lbl";
            this.expire_lbl.Size = new System.Drawing.Size(99, 23);
            this.expire_lbl.TabIndex = 36;
            this.expire_lbl.Text = "Expiry Date";
            // 
            // expiry_datepicker
            // 
            this.expiry_datepicker.CalendarFont = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expiry_datepicker.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expiry_datepicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.expiry_datepicker.Location = new System.Drawing.Point(269, 326);
            this.expiry_datepicker.Name = "expiry_datepicker";
            this.expiry_datepicker.Size = new System.Drawing.Size(200, 30);
            this.expiry_datepicker.TabIndex = 37;
            // 
            // productid_combobox
            // 
            this.productid_combobox.BackColor = System.Drawing.Color.White;
            this.productid_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productid_combobox.ForeColor = System.Drawing.Color.Black;
            this.productid_combobox.FormattingEnabled = true;
            this.productid_combobox.Items.AddRange(new object[] {
            "Admin",
            "Customer",
            "Pharmacist"});
            this.productid_combobox.Location = new System.Drawing.Point(33, 115);
            this.productid_combobox.MaxDropDownItems = 3;
            this.productid_combobox.Name = "productid_combobox";
            this.productid_combobox.Size = new System.Drawing.Size(200, 28);
            this.productid_combobox.TabIndex = 39;
            // 
            // productid_lbl
            // 
            this.productid_lbl.AutoSize = true;
            this.productid_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productid_lbl.Location = new System.Drawing.Point(29, 79);
            this.productid_lbl.Name = "productid_lbl";
            this.productid_lbl.Size = new System.Drawing.Size(92, 23);
            this.productid_lbl.TabIndex = 38;
            this.productid_lbl.Text = "Product ID";
            // 
            // add_image_btn
            // 
            this.add_image_btn.Image = ((System.Drawing.Image)(resources.GetObject("add_image_btn.Image")));
            this.add_image_btn.Location = new System.Drawing.Point(676, 257);
            this.add_image_btn.Name = "add_image_btn";
            this.add_image_btn.Size = new System.Drawing.Size(30, 30);
            this.add_image_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.add_image_btn.TabIndex = 27;
            this.add_image_btn.TabStop = false;
            this.add_image_btn.Click += new System.EventHandler(this.add_image_btn_Click);
            // 
            // image_picbox
            // 
            this.image_picbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.image_picbox.Location = new System.Drawing.Point(506, 260);
            this.image_picbox.Name = "image_picbox";
            this.image_picbox.Size = new System.Drawing.Size(150, 100);
            this.image_picbox.TabIndex = 26;
            this.image_picbox.TabStop = false;
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(666, 28);
            this.close_btn.Name = "close_btn";
            this.close_btn.Size = new System.Drawing.Size(40, 40);
            this.close_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.close_btn.TabIndex = 10;
            this.close_btn.TabStop = false;
            this.close_btn.Click += new System.EventHandler(this.close_btn_Click);
            // 
            // update_btn
            // 
            this.update_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.update_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.update_btn.FlatAppearance.BorderSize = 0;
            this.update_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.update_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update_btn.ForeColor = System.Drawing.Color.White;
            this.update_btn.Location = new System.Drawing.Point(487, 641);
            this.update_btn.Name = "update_btn";
            this.update_btn.Size = new System.Drawing.Size(100, 36);
            this.update_btn.TabIndex = 41;
            this.update_btn.Text = "Update";
            this.update_btn.UseVisualStyleBackColor = false;
            this.update_btn.Click += new System.EventHandler(this.update_btn_Click);
            // 
            // delete_btn
            // 
            this.delete_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.delete_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.delete_btn.FlatAppearance.BorderSize = 0;
            this.delete_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.delete_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete_btn.ForeColor = System.Drawing.Color.White;
            this.delete_btn.Location = new System.Drawing.Point(606, 641);
            this.delete_btn.Name = "delete_btn";
            this.delete_btn.Size = new System.Drawing.Size(100, 36);
            this.delete_btn.TabIndex = 40;
            this.delete_btn.Text = "Delete";
            this.delete_btn.UseVisualStyleBackColor = false;
            this.delete_btn.Click += new System.EventHandler(this.delete_btn_Click);
            // 
            // percentage_lbl
            // 
            this.percentage_lbl.AutoSize = true;
            this.percentage_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.percentage_lbl.Location = new System.Drawing.Point(29, 505);
            this.percentage_lbl.Name = "percentage_lbl";
            this.percentage_lbl.Size = new System.Drawing.Size(95, 23);
            this.percentage_lbl.TabIndex = 43;
            this.percentage_lbl.Text = "Percentage";
            // 
            // percentage_textbox
            // 
            this.percentage_textbox.BackColor = System.Drawing.Color.White;
            this.percentage_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.percentage_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.percentage_textbox.ForeColor = System.Drawing.Color.Black;
            this.percentage_textbox.Location = new System.Drawing.Point(33, 542);
            this.percentage_textbox.Name = "percentage_textbox";
            this.percentage_textbox.Size = new System.Drawing.Size(120, 27);
            this.percentage_textbox.TabIndex = 42;
            // 
            // startdate_datepicker
            // 
            this.startdate_datepicker.CalendarFont = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.startdate_datepicker.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.startdate_datepicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.startdate_datepicker.Location = new System.Drawing.Point(176, 542);
            this.startdate_datepicker.Name = "startdate_datepicker";
            this.startdate_datepicker.Size = new System.Drawing.Size(160, 30);
            this.startdate_datepicker.TabIndex = 45;
            // 
            // startdate_lbl
            // 
            this.startdate_lbl.AutoSize = true;
            this.startdate_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.startdate_lbl.Location = new System.Drawing.Point(172, 505);
            this.startdate_lbl.Name = "startdate_lbl";
            this.startdate_lbl.Size = new System.Drawing.Size(87, 23);
            this.startdate_lbl.TabIndex = 44;
            this.startdate_lbl.Text = "Start Date";
            // 
            // enddate_datepicker
            // 
            this.enddate_datepicker.CalendarFont = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enddate_datepicker.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enddate_datepicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.enddate_datepicker.Location = new System.Drawing.Point(360, 542);
            this.enddate_datepicker.Name = "enddate_datepicker";
            this.enddate_datepicker.Size = new System.Drawing.Size(160, 30);
            this.enddate_datepicker.TabIndex = 47;
            // 
            // enddate_lbl
            // 
            this.enddate_lbl.AutoSize = true;
            this.enddate_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enddate_lbl.Location = new System.Drawing.Point(356, 505);
            this.enddate_lbl.Name = "enddate_lbl";
            this.enddate_lbl.Size = new System.Drawing.Size(80, 23);
            this.enddate_lbl.TabIndex = 46;
            this.enddate_lbl.Text = "End Date";
            // 
            // description_lbl
            // 
            this.description_lbl.AutoSize = true;
            this.description_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.description_lbl.Location = new System.Drawing.Point(542, 505);
            this.description_lbl.Name = "description_lbl";
            this.description_lbl.Size = new System.Drawing.Size(96, 23);
            this.description_lbl.TabIndex = 49;
            this.description_lbl.Text = "Description";
            // 
            // description_textbox
            // 
            this.description_textbox.BackColor = System.Drawing.Color.White;
            this.description_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.description_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.description_textbox.ForeColor = System.Drawing.Color.Black;
            this.description_textbox.Location = new System.Drawing.Point(546, 537);
            this.description_textbox.Multiline = true;
            this.description_textbox.Name = "description_textbox";
            this.description_textbox.Size = new System.Drawing.Size(160, 60);
            this.description_textbox.TabIndex = 48;
            // 
            // sub_heading
            // 
            this.sub_heading.AutoSize = true;
            this.sub_heading.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sub_heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.sub_heading.Location = new System.Drawing.Point(27, 456);
            this.sub_heading.Name = "sub_heading";
            this.sub_heading.Size = new System.Drawing.Size(157, 28);
            this.sub_heading.TabIndex = 50;
            this.sub_heading.Text = "Add Discount";
            // 
            // manufacturer_lbl
            // 
            this.manufacturer_lbl.AutoSize = true;
            this.manufacturer_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturer_lbl.Location = new System.Drawing.Point(502, 369);
            this.manufacturer_lbl.Name = "manufacturer_lbl";
            this.manufacturer_lbl.Size = new System.Drawing.Size(115, 23);
            this.manufacturer_lbl.TabIndex = 54;
            this.manufacturer_lbl.Text = "Manufacturer";
            // 
            // manufacturer_textbox
            // 
            this.manufacturer_textbox.BackColor = System.Drawing.Color.White;
            this.manufacturer_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.manufacturer_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturer_textbox.ForeColor = System.Drawing.Color.Black;
            this.manufacturer_textbox.Location = new System.Drawing.Point(506, 401);
            this.manufacturer_textbox.Name = "manufacturer_textbox";
            this.manufacturer_textbox.Size = new System.Drawing.Size(200, 27);
            this.manufacturer_textbox.TabIndex = 53;
            // 
            // dosage_lbl
            // 
            this.dosage_lbl.AutoSize = true;
            this.dosage_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dosage_lbl.Location = new System.Drawing.Point(266, 369);
            this.dosage_lbl.Name = "dosage_lbl";
            this.dosage_lbl.Size = new System.Drawing.Size(67, 23);
            this.dosage_lbl.TabIndex = 52;
            this.dosage_lbl.Text = "Dosage";
            // 
            // dosage_textbox
            // 
            this.dosage_textbox.BackColor = System.Drawing.Color.White;
            this.dosage_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dosage_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dosage_textbox.ForeColor = System.Drawing.Color.Black;
            this.dosage_textbox.Location = new System.Drawing.Point(270, 401);
            this.dosage_textbox.Name = "dosage_textbox";
            this.dosage_textbox.Size = new System.Drawing.Size(200, 27);
            this.dosage_textbox.TabIndex = 51;
            // 
            // ProductEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.manufacturer_lbl);
            this.Controls.Add(this.manufacturer_textbox);
            this.Controls.Add(this.dosage_lbl);
            this.Controls.Add(this.dosage_textbox);
            this.Controls.Add(this.sub_heading);
            this.Controls.Add(this.description_lbl);
            this.Controls.Add(this.description_textbox);
            this.Controls.Add(this.enddate_datepicker);
            this.Controls.Add(this.enddate_lbl);
            this.Controls.Add(this.startdate_datepicker);
            this.Controls.Add(this.startdate_lbl);
            this.Controls.Add(this.percentage_lbl);
            this.Controls.Add(this.percentage_textbox);
            this.Controls.Add(this.update_btn);
            this.Controls.Add(this.delete_btn);
            this.Controls.Add(this.productid_combobox);
            this.Controls.Add(this.productid_lbl);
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
            this.Name = "ProductEdit";
            this.Size = new System.Drawing.Size(740, 700);
            ((System.ComponentModel.ISupportInitialize)(this.add_image_btn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.image_picbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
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
        private System.Windows.Forms.ComboBox productid_combobox;
        private System.Windows.Forms.Label productid_lbl;
        private System.Windows.Forms.Button update_btn;
        private System.Windows.Forms.Button delete_btn;
        private System.Windows.Forms.Label percentage_lbl;
        private System.Windows.Forms.TextBox percentage_textbox;
        private System.Windows.Forms.DateTimePicker startdate_datepicker;
        private System.Windows.Forms.Label startdate_lbl;
        private System.Windows.Forms.DateTimePicker enddate_datepicker;
        private System.Windows.Forms.Label enddate_lbl;
        private System.Windows.Forms.Label description_lbl;
        private System.Windows.Forms.TextBox description_textbox;
        private System.Windows.Forms.Label sub_heading;
        private System.Windows.Forms.Label manufacturer_lbl;
        private System.Windows.Forms.TextBox manufacturer_textbox;
        private System.Windows.Forms.Label dosage_lbl;
        private System.Windows.Forms.TextBox dosage_textbox;
    }
}
