namespace SmartMed.Cards
{
    partial class OrderEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderEdit));
            this.close_btn = new System.Windows.Forms.PictureBox();
            this.heading = new System.Windows.Forms.Label();
            this.orderdate_lbl = new System.Windows.Forms.Label();
            this.payment_status_lbl = new System.Windows.Forms.Label();
            this.payment_method_lbl = new System.Windows.Forms.Label();
            this.payment_method_textbox = new System.Windows.Forms.TextBox();
            this.notes_lbl = new System.Windows.Forms.Label();
            this.address_lbl = new System.Windows.Forms.Label();
            this.address_textbox = new System.Windows.Forms.TextBox();
            this.order_status_combobox = new System.Windows.Forms.ComboBox();
            this.delete_btn = new System.Windows.Forms.Button();
            this.orderid_lbl = new System.Windows.Forms.Label();
            this.orderid_combobox = new System.Windows.Forms.ComboBox();
            this.update_btn = new System.Windows.Forms.Button();
            this.order_status_lbl = new System.Windows.Forms.Label();
            this.total_textbox = new System.Windows.Forms.TextBox();
            this.total_lbl = new System.Windows.Forms.Label();
            this.orderdate_datepicker = new System.Windows.Forms.DateTimePicker();
            this.payment_status_combobox = new System.Windows.Forms.ComboBox();
            this.notes_textbox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            this.SuspendLayout();
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(423, 23);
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
            this.heading.Size = new System.Drawing.Size(142, 32);
            this.heading.TabIndex = 9;
            this.heading.Text = "Edit Order";
            // 
            // orderdate_lbl
            // 
            this.orderdate_lbl.AutoSize = true;
            this.orderdate_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderdate_lbl.Location = new System.Drawing.Point(30, 171);
            this.orderdate_lbl.Name = "orderdate_lbl";
            this.orderdate_lbl.Size = new System.Drawing.Size(95, 23);
            this.orderdate_lbl.TabIndex = 12;
            this.orderdate_lbl.Text = "Order Date";
            // 
            // payment_status_lbl
            // 
            this.payment_status_lbl.AutoSize = true;
            this.payment_status_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.payment_status_lbl.Location = new System.Drawing.Point(259, 253);
            this.payment_status_lbl.Name = "payment_status_lbl";
            this.payment_status_lbl.Size = new System.Drawing.Size(130, 23);
            this.payment_status_lbl.TabIndex = 18;
            this.payment_status_lbl.Text = "Payment Status";
            // 
            // payment_method_lbl
            // 
            this.payment_method_lbl.AutoSize = true;
            this.payment_method_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.payment_method_lbl.Location = new System.Drawing.Point(30, 253);
            this.payment_method_lbl.Name = "payment_method_lbl";
            this.payment_method_lbl.Size = new System.Drawing.Size(144, 23);
            this.payment_method_lbl.TabIndex = 16;
            this.payment_method_lbl.Text = "Payment Method";
            // 
            // payment_method_textbox
            // 
            this.payment_method_textbox.BackColor = System.Drawing.Color.White;
            this.payment_method_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.payment_method_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.payment_method_textbox.ForeColor = System.Drawing.Color.Black;
            this.payment_method_textbox.Location = new System.Drawing.Point(34, 285);
            this.payment_method_textbox.Name = "payment_method_textbox";
            this.payment_method_textbox.Size = new System.Drawing.Size(200, 27);
            this.payment_method_textbox.TabIndex = 15;
            // 
            // notes_lbl
            // 
            this.notes_lbl.AutoSize = true;
            this.notes_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notes_lbl.Location = new System.Drawing.Point(259, 332);
            this.notes_lbl.Name = "notes_lbl";
            this.notes_lbl.Size = new System.Drawing.Size(55, 23);
            this.notes_lbl.TabIndex = 22;
            this.notes_lbl.Text = "Notes";
            // 
            // address_lbl
            // 
            this.address_lbl.AutoSize = true;
            this.address_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.address_lbl.Location = new System.Drawing.Point(30, 332);
            this.address_lbl.Name = "address_lbl";
            this.address_lbl.Size = new System.Drawing.Size(142, 23);
            this.address_lbl.TabIndex = 20;
            this.address_lbl.Text = "Shipping Address";
            // 
            // address_textbox
            // 
            this.address_textbox.BackColor = System.Drawing.Color.White;
            this.address_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.address_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.address_textbox.ForeColor = System.Drawing.Color.Black;
            this.address_textbox.Location = new System.Drawing.Point(34, 364);
            this.address_textbox.Multiline = true;
            this.address_textbox.Name = "address_textbox";
            this.address_textbox.Size = new System.Drawing.Size(200, 60);
            this.address_textbox.TabIndex = 19;
            // 
            // order_status_combobox
            // 
            this.order_status_combobox.BackColor = System.Drawing.Color.White;
            this.order_status_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.order_status_combobox.ForeColor = System.Drawing.Color.Black;
            this.order_status_combobox.FormattingEnabled = true;
            this.order_status_combobox.Items.AddRange(new object[] {
            "Pending",
            "Under review",
            "Paid",
            "Delivered",
            "Cancelled",
            "Ready for Pickup"});
            this.order_status_combobox.Location = new System.Drawing.Point(263, 203);
            this.order_status_combobox.MaxDropDownItems = 3;
            this.order_status_combobox.Name = "order_status_combobox";
            this.order_status_combobox.Size = new System.Drawing.Size(200, 28);
            this.order_status_combobox.TabIndex = 23;
            // 
            // delete_btn
            // 
            this.delete_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.delete_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.delete_btn.FlatAppearance.BorderSize = 0;
            this.delete_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.delete_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete_btn.ForeColor = System.Drawing.Color.White;
            this.delete_btn.Location = new System.Drawing.Point(363, 465);
            this.delete_btn.Name = "delete_btn";
            this.delete_btn.Size = new System.Drawing.Size(100, 36);
            this.delete_btn.TabIndex = 24;
            this.delete_btn.Text = "Delete";
            this.delete_btn.UseVisualStyleBackColor = false;
            this.delete_btn.Click += new System.EventHandler(this.delete_btn_Click);
            // 
            // orderid_lbl
            // 
            this.orderid_lbl.AutoSize = true;
            this.orderid_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderid_lbl.Location = new System.Drawing.Point(30, 88);
            this.orderid_lbl.Name = "orderid_lbl";
            this.orderid_lbl.Size = new System.Drawing.Size(76, 23);
            this.orderid_lbl.TabIndex = 26;
            this.orderid_lbl.Text = "Order ID";
            // 
            // orderid_combobox
            // 
            this.orderid_combobox.BackColor = System.Drawing.Color.White;
            this.orderid_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderid_combobox.ForeColor = System.Drawing.Color.Black;
            this.orderid_combobox.FormattingEnabled = true;
            this.orderid_combobox.Items.AddRange(new object[] {
            "Admin",
            "Customer",
            "Pharmacist"});
            this.orderid_combobox.Location = new System.Drawing.Point(34, 124);
            this.orderid_combobox.MaxDropDownItems = 3;
            this.orderid_combobox.Name = "orderid_combobox";
            this.orderid_combobox.Size = new System.Drawing.Size(200, 28);
            this.orderid_combobox.TabIndex = 27;
            // 
            // update_btn
            // 
            this.update_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.update_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.update_btn.FlatAppearance.BorderSize = 0;
            this.update_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.update_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update_btn.ForeColor = System.Drawing.Color.White;
            this.update_btn.Location = new System.Drawing.Point(244, 465);
            this.update_btn.Name = "update_btn";
            this.update_btn.Size = new System.Drawing.Size(100, 36);
            this.update_btn.TabIndex = 28;
            this.update_btn.Text = "Update";
            this.update_btn.UseVisualStyleBackColor = false;
            this.update_btn.Click += new System.EventHandler(this.update_btn_Click);
            // 
            // order_status_lbl
            // 
            this.order_status_lbl.AutoSize = true;
            this.order_status_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.order_status_lbl.Location = new System.Drawing.Point(259, 171);
            this.order_status_lbl.Name = "order_status_lbl";
            this.order_status_lbl.Size = new System.Drawing.Size(106, 23);
            this.order_status_lbl.TabIndex = 30;
            this.order_status_lbl.Text = "Order Status";
            // 
            // total_textbox
            // 
            this.total_textbox.BackColor = System.Drawing.Color.White;
            this.total_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.total_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.total_textbox.ForeColor = System.Drawing.Color.Black;
            this.total_textbox.Location = new System.Drawing.Point(263, 125);
            this.total_textbox.Name = "total_textbox";
            this.total_textbox.Size = new System.Drawing.Size(200, 27);
            this.total_textbox.TabIndex = 13;
            // 
            // total_lbl
            // 
            this.total_lbl.AutoSize = true;
            this.total_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.total_lbl.Location = new System.Drawing.Point(259, 93);
            this.total_lbl.Name = "total_lbl";
            this.total_lbl.Size = new System.Drawing.Size(113, 23);
            this.total_lbl.TabIndex = 14;
            this.total_lbl.Text = "Total Amount";
            // 
            // orderdate_datepicker
            // 
            this.orderdate_datepicker.CalendarFont = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderdate_datepicker.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderdate_datepicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.orderdate_datepicker.Location = new System.Drawing.Point(34, 203);
            this.orderdate_datepicker.Name = "orderdate_datepicker";
            this.orderdate_datepicker.Size = new System.Drawing.Size(200, 30);
            this.orderdate_datepicker.TabIndex = 38;
            // 
            // payment_status_combobox
            // 
            this.payment_status_combobox.BackColor = System.Drawing.Color.White;
            this.payment_status_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.payment_status_combobox.ForeColor = System.Drawing.Color.Black;
            this.payment_status_combobox.FormattingEnabled = true;
            this.payment_status_combobox.Items.AddRange(new object[] {
            "Paid",
            "Unpaid"});
            this.payment_status_combobox.Location = new System.Drawing.Point(263, 285);
            this.payment_status_combobox.MaxDropDownItems = 3;
            this.payment_status_combobox.Name = "payment_status_combobox";
            this.payment_status_combobox.Size = new System.Drawing.Size(200, 28);
            this.payment_status_combobox.TabIndex = 39;
            // 
            // notes_textbox
            // 
            this.notes_textbox.BackColor = System.Drawing.Color.White;
            this.notes_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.notes_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notes_textbox.ForeColor = System.Drawing.Color.Black;
            this.notes_textbox.Location = new System.Drawing.Point(263, 364);
            this.notes_textbox.Multiline = true;
            this.notes_textbox.Name = "notes_textbox";
            this.notes_textbox.Size = new System.Drawing.Size(200, 60);
            this.notes_textbox.TabIndex = 40;
            // 
            // OrderEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.notes_textbox);
            this.Controls.Add(this.payment_status_combobox);
            this.Controls.Add(this.orderdate_datepicker);
            this.Controls.Add(this.order_status_lbl);
            this.Controls.Add(this.update_btn);
            this.Controls.Add(this.orderid_combobox);
            this.Controls.Add(this.orderid_lbl);
            this.Controls.Add(this.delete_btn);
            this.Controls.Add(this.order_status_combobox);
            this.Controls.Add(this.notes_lbl);
            this.Controls.Add(this.address_lbl);
            this.Controls.Add(this.address_textbox);
            this.Controls.Add(this.payment_status_lbl);
            this.Controls.Add(this.payment_method_lbl);
            this.Controls.Add(this.payment_method_textbox);
            this.Controls.Add(this.total_lbl);
            this.Controls.Add(this.total_textbox);
            this.Controls.Add(this.orderdate_lbl);
            this.Controls.Add(this.close_btn);
            this.Controls.Add(this.heading);
            this.Name = "OrderEdit";
            this.Size = new System.Drawing.Size(500, 530);
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox close_btn;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Label orderdate_lbl;
        private System.Windows.Forms.Label payment_status_lbl;
        private System.Windows.Forms.Label payment_method_lbl;
        private System.Windows.Forms.TextBox payment_method_textbox;
        private System.Windows.Forms.Label notes_lbl;
        private System.Windows.Forms.Label address_lbl;
        private System.Windows.Forms.TextBox address_textbox;
        private System.Windows.Forms.ComboBox order_status_combobox;
        private System.Windows.Forms.Button delete_btn;
        private System.Windows.Forms.Label orderid_lbl;
        private System.Windows.Forms.ComboBox orderid_combobox;
        private System.Windows.Forms.Button update_btn;
        private System.Windows.Forms.Label order_status_lbl;
        private System.Windows.Forms.TextBox total_textbox;
        private System.Windows.Forms.Label total_lbl;
        private System.Windows.Forms.DateTimePicker orderdate_datepicker;
        private System.Windows.Forms.ComboBox payment_status_combobox;
        private System.Windows.Forms.TextBox notes_textbox;
    }
}
