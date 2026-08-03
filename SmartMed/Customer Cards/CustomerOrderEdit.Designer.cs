namespace SmartMed.Customer_Cards
{
    partial class CustomerOrderEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerOrderEdit));
            this.close_btn = new System.Windows.Forms.PictureBox();
            this.heading = new System.Windows.Forms.Label();
            this.order_details_group = new System.Windows.Forms.GroupBox();
            this.shipping_address_lbl = new System.Windows.Forms.Label();
            this.shipping_address_title = new System.Windows.Forms.Label();
            this.notes_lbl = new System.Windows.Forms.Label();
            this.notes_title = new System.Windows.Forms.Label();
            this.payment_method_lbl = new System.Windows.Forms.Label();
            this.payment_method_title = new System.Windows.Forms.Label();
            this.payment_status_lbl = new System.Windows.Forms.Label();
            this.payment_status_title = new System.Windows.Forms.Label();
            this.order_status_lbl = new System.Windows.Forms.Label();
            this.order_status_title = new System.Windows.Forms.Label();
            this.total_amount_lbl = new System.Windows.Forms.Label();
            this.total_amount_title = new System.Windows.Forms.Label();
            this.order_date_lbl = new System.Windows.Forms.Label();
            this.order_date_title = new System.Windows.Forms.Label();
            this.order_items_group = new System.Windows.Forms.GroupBox();
            this.order_items_grid = new System.Windows.Forms.DataGridView();
            this.feedback_panel = new System.Windows.Forms.Panel();
            this.submit_feedback_btn = new System.Windows.Forms.Button();
            this.feedback_textbox = new System.Windows.Forms.TextBox();
            this.feedback_lbl = new System.Windows.Forms.Label();
            this.rating_5 = new System.Windows.Forms.RadioButton();
            this.rating_4 = new System.Windows.Forms.RadioButton();
            this.rating_3 = new System.Windows.Forms.RadioButton();
            this.rating_2 = new System.Windows.Forms.RadioButton();
            this.rating_1 = new System.Windows.Forms.RadioButton();
            this.rating_lbl = new System.Windows.Forms.Label();
            this.cancel_order_btn = new System.Windows.Forms.Button();
            this.orderid_combobox = new System.Windows.Forms.ComboBox();
            this.orderid_lbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            this.order_details_group.SuspendLayout();
            this.order_items_group.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.order_items_grid)).BeginInit();
            this.feedback_panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(460, 27);
            this.close_btn.Name = "close_btn";
            this.close_btn.Size = new System.Drawing.Size(30, 30);
            this.close_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.close_btn.TabIndex = 0;
            this.close_btn.TabStop = false;
            this.close_btn.Click += new System.EventHandler(this.close_btn_Click);
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold);
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(20, 27);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(107, 32);
            this.heading.TabIndex = 1;
            this.heading.Text = "Order #";
            // 
            // order_details_group
            // 
            this.order_details_group.Controls.Add(this.shipping_address_lbl);
            this.order_details_group.Controls.Add(this.shipping_address_title);
            this.order_details_group.Controls.Add(this.notes_lbl);
            this.order_details_group.Controls.Add(this.notes_title);
            this.order_details_group.Controls.Add(this.payment_method_lbl);
            this.order_details_group.Controls.Add(this.payment_method_title);
            this.order_details_group.Controls.Add(this.payment_status_lbl);
            this.order_details_group.Controls.Add(this.payment_status_title);
            this.order_details_group.Controls.Add(this.order_status_lbl);
            this.order_details_group.Controls.Add(this.order_status_title);
            this.order_details_group.Controls.Add(this.total_amount_lbl);
            this.order_details_group.Controls.Add(this.total_amount_title);
            this.order_details_group.Controls.Add(this.order_date_lbl);
            this.order_details_group.Controls.Add(this.order_date_title);
            this.order_details_group.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.order_details_group.Location = new System.Drawing.Point(20, 125);
            this.order_details_group.Name = "order_details_group";
            this.order_details_group.Size = new System.Drawing.Size(470, 160);
            this.order_details_group.TabIndex = 2;
            this.order_details_group.TabStop = false;
            this.order_details_group.Text = "Order Details";
            // 
            // shipping_address_lbl
            // 
            this.shipping_address_lbl.AutoSize = true;
            this.shipping_address_lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shipping_address_lbl.Location = new System.Drawing.Point(326, 80);
            this.shipping_address_lbl.Name = "shipping_address_lbl";
            this.shipping_address_lbl.Size = new System.Drawing.Size(0, 20);
            this.shipping_address_lbl.TabIndex = 0;
            // 
            // shipping_address_title
            // 
            this.shipping_address_title.AutoSize = true;
            this.shipping_address_title.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shipping_address_title.Location = new System.Drawing.Point(260, 80);
            this.shipping_address_title.Name = "shipping_address_title";
            this.shipping_address_title.Size = new System.Drawing.Size(67, 20);
            this.shipping_address_title.TabIndex = 1;
            this.shipping_address_title.Text = "Address:";
            // 
            // notes_lbl
            // 
            this.notes_lbl.AutoSize = true;
            this.notes_lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notes_lbl.Location = new System.Drawing.Point(326, 55);
            this.notes_lbl.Name = "notes_lbl";
            this.notes_lbl.Size = new System.Drawing.Size(0, 20);
            this.notes_lbl.TabIndex = 2;
            // 
            // notes_title
            // 
            this.notes_title.AutoSize = true;
            this.notes_title.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notes_title.Location = new System.Drawing.Point(260, 55);
            this.notes_title.Name = "notes_title";
            this.notes_title.Size = new System.Drawing.Size(53, 20);
            this.notes_title.TabIndex = 3;
            this.notes_title.Text = "Notes:";
            // 
            // payment_method_lbl
            // 
            this.payment_method_lbl.AutoSize = true;
            this.payment_method_lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.payment_method_lbl.Location = new System.Drawing.Point(326, 30);
            this.payment_method_lbl.Name = "payment_method_lbl";
            this.payment_method_lbl.Size = new System.Drawing.Size(0, 20);
            this.payment_method_lbl.TabIndex = 4;
            // 
            // payment_method_title
            // 
            this.payment_method_title.AutoSize = true;
            this.payment_method_title.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.payment_method_title.Location = new System.Drawing.Point(260, 30);
            this.payment_method_title.Name = "payment_method_title";
            this.payment_method_title.Size = new System.Drawing.Size(67, 20);
            this.payment_method_title.TabIndex = 5;
            this.payment_method_title.Text = "Method:";
            // 
            // payment_status_lbl
            // 
            this.payment_status_lbl.AutoSize = true;
            this.payment_status_lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.payment_status_lbl.ForeColor = System.Drawing.Color.Black;
            this.payment_status_lbl.Location = new System.Drawing.Point(85, 105);
            this.payment_status_lbl.Name = "payment_status_lbl";
            this.payment_status_lbl.Size = new System.Drawing.Size(0, 20);
            this.payment_status_lbl.TabIndex = 6;
            // 
            // payment_status_title
            // 
            this.payment_status_title.AutoSize = true;
            this.payment_status_title.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.payment_status_title.Location = new System.Drawing.Point(10, 105);
            this.payment_status_title.Name = "payment_status_title";
            this.payment_status_title.Size = new System.Drawing.Size(73, 20);
            this.payment_status_title.TabIndex = 7;
            this.payment_status_title.Text = "Payment:";
            // 
            // order_status_lbl
            // 
            this.order_status_lbl.AutoSize = true;
            this.order_status_lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.order_status_lbl.ForeColor = System.Drawing.Color.Black;
            this.order_status_lbl.Location = new System.Drawing.Point(85, 80);
            this.order_status_lbl.Name = "order_status_lbl";
            this.order_status_lbl.Size = new System.Drawing.Size(0, 20);
            this.order_status_lbl.TabIndex = 8;
            // 
            // order_status_title
            // 
            this.order_status_title.AutoSize = true;
            this.order_status_title.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.order_status_title.Location = new System.Drawing.Point(10, 80);
            this.order_status_title.Name = "order_status_title";
            this.order_status_title.Size = new System.Drawing.Size(54, 20);
            this.order_status_title.TabIndex = 9;
            this.order_status_title.Text = "Status:";
            // 
            // total_amount_lbl
            // 
            this.total_amount_lbl.AutoSize = true;
            this.total_amount_lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.total_amount_lbl.ForeColor = System.Drawing.Color.Black;
            this.total_amount_lbl.Location = new System.Drawing.Point(85, 55);
            this.total_amount_lbl.Name = "total_amount_lbl";
            this.total_amount_lbl.Size = new System.Drawing.Size(0, 20);
            this.total_amount_lbl.TabIndex = 10;
            // 
            // total_amount_title
            // 
            this.total_amount_title.AutoSize = true;
            this.total_amount_title.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.total_amount_title.Location = new System.Drawing.Point(10, 55);
            this.total_amount_title.Name = "total_amount_title";
            this.total_amount_title.Size = new System.Drawing.Size(46, 20);
            this.total_amount_title.TabIndex = 11;
            this.total_amount_title.Text = "Total:";
            // 
            // order_date_lbl
            // 
            this.order_date_lbl.AutoSize = true;
            this.order_date_lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.order_date_lbl.ForeColor = System.Drawing.Color.Black;
            this.order_date_lbl.Location = new System.Drawing.Point(85, 30);
            this.order_date_lbl.Name = "order_date_lbl";
            this.order_date_lbl.Size = new System.Drawing.Size(0, 20);
            this.order_date_lbl.TabIndex = 12;
            // 
            // order_date_title
            // 
            this.order_date_title.AutoSize = true;
            this.order_date_title.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.order_date_title.Location = new System.Drawing.Point(10, 30);
            this.order_date_title.Name = "order_date_title";
            this.order_date_title.Size = new System.Drawing.Size(45, 20);
            this.order_date_title.TabIndex = 13;
            this.order_date_title.Text = "Date:";
            // 
            // order_items_group
            // 
            this.order_items_group.Controls.Add(this.order_items_grid);
            this.order_items_group.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.order_items_group.Location = new System.Drawing.Point(20, 295);
            this.order_items_group.Name = "order_items_group";
            this.order_items_group.Size = new System.Drawing.Size(470, 130);
            this.order_items_group.TabIndex = 3;
            this.order_items_group.TabStop = false;
            this.order_items_group.Text = "Order Items";
            // 
            // order_items_grid
            // 
            this.order_items_grid.AllowUserToAddRows = false;
            this.order_items_grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.order_items_grid.BackgroundColor = System.Drawing.Color.White;
            this.order_items_grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.order_items_grid.ColumnHeadersHeight = 29;
            this.order_items_grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.order_items_grid.Location = new System.Drawing.Point(3, 21);
            this.order_items_grid.Name = "order_items_grid";
            this.order_items_grid.ReadOnly = true;
            this.order_items_grid.RowHeadersVisible = false;
            this.order_items_grid.RowHeadersWidth = 51;
            this.order_items_grid.Size = new System.Drawing.Size(464, 106);
            this.order_items_grid.TabIndex = 0;
            // 
            // feedback_panel
            // 
            this.feedback_panel.Controls.Add(this.submit_feedback_btn);
            this.feedback_panel.Controls.Add(this.feedback_textbox);
            this.feedback_panel.Controls.Add(this.feedback_lbl);
            this.feedback_panel.Controls.Add(this.rating_5);
            this.feedback_panel.Controls.Add(this.rating_4);
            this.feedback_panel.Controls.Add(this.rating_3);
            this.feedback_panel.Controls.Add(this.rating_2);
            this.feedback_panel.Controls.Add(this.rating_1);
            this.feedback_panel.Controls.Add(this.rating_lbl);
            this.feedback_panel.Location = new System.Drawing.Point(20, 435);
            this.feedback_panel.Name = "feedback_panel";
            this.feedback_panel.Size = new System.Drawing.Size(470, 120);
            this.feedback_panel.TabIndex = 4;
            this.feedback_panel.Visible = false;
            // 
            // submit_feedback_btn
            // 
            this.submit_feedback_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.submit_feedback_btn.FlatAppearance.BorderSize = 0;
            this.submit_feedback_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.submit_feedback_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.submit_feedback_btn.ForeColor = System.Drawing.Color.White;
            this.submit_feedback_btn.Location = new System.Drawing.Point(370, 65);
            this.submit_feedback_btn.Name = "submit_feedback_btn";
            this.submit_feedback_btn.Size = new System.Drawing.Size(100, 40);
            this.submit_feedback_btn.TabIndex = 2;
            this.submit_feedback_btn.Text = "Submit";
            this.submit_feedback_btn.UseVisualStyleBackColor = false;
            this.submit_feedback_btn.Click += new System.EventHandler(this.submit_feedback_btn_Click);
            // 
            // feedback_textbox
            // 
            this.feedback_textbox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.feedback_textbox.Location = new System.Drawing.Point(0, 65);
            this.feedback_textbox.Multiline = true;
            this.feedback_textbox.Name = "feedback_textbox";
            this.feedback_textbox.Size = new System.Drawing.Size(350, 40);
            this.feedback_textbox.TabIndex = 1;
            // 
            // feedback_lbl
            // 
            this.feedback_lbl.AutoSize = true;
            this.feedback_lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.feedback_lbl.Location = new System.Drawing.Point(0, 40);
            this.feedback_lbl.Name = "feedback_lbl";
            this.feedback_lbl.Size = new System.Drawing.Size(82, 20);
            this.feedback_lbl.TabIndex = 3;
            this.feedback_lbl.Text = "Comment:";
            // 
            // rating_5
            // 
            this.rating_5.AutoSize = true;
            this.rating_5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rating_5.Location = new System.Drawing.Point(230, 10);
            this.rating_5.Name = "rating_5";
            this.rating_5.Size = new System.Drawing.Size(95, 24);
            this.rating_5.TabIndex = 4;
            this.rating_5.Text = "★★★★★";
            this.rating_5.UseVisualStyleBackColor = true;
            // 
            // rating_4
            // 
            this.rating_4.AutoSize = true;
            this.rating_4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rating_4.Location = new System.Drawing.Point(190, 10);
            this.rating_4.Name = "rating_4";
            this.rating_4.Size = new System.Drawing.Size(82, 24);
            this.rating_4.TabIndex = 5;
            this.rating_4.Text = "★★★★";
            this.rating_4.UseVisualStyleBackColor = true;
            // 
            // rating_3
            // 
            this.rating_3.AutoSize = true;
            this.rating_3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rating_3.Location = new System.Drawing.Point(150, 10);
            this.rating_3.Name = "rating_3";
            this.rating_3.Size = new System.Drawing.Size(69, 24);
            this.rating_3.TabIndex = 6;
            this.rating_3.Text = "★★★";
            this.rating_3.UseVisualStyleBackColor = true;
            // 
            // rating_2
            // 
            this.rating_2.AutoSize = true;
            this.rating_2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rating_2.Location = new System.Drawing.Point(110, 10);
            this.rating_2.Name = "rating_2";
            this.rating_2.Size = new System.Drawing.Size(56, 24);
            this.rating_2.TabIndex = 7;
            this.rating_2.Text = "★★";
            this.rating_2.UseVisualStyleBackColor = true;
            // 
            // rating_1
            // 
            this.rating_1.AutoSize = true;
            this.rating_1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rating_1.Location = new System.Drawing.Point(70, 10);
            this.rating_1.Name = "rating_1";
            this.rating_1.Size = new System.Drawing.Size(43, 24);
            this.rating_1.TabIndex = 8;
            this.rating_1.Text = "★";
            this.rating_1.UseVisualStyleBackColor = true;
            // 
            // rating_lbl
            // 
            this.rating_lbl.AutoSize = true;
            this.rating_lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.rating_lbl.Location = new System.Drawing.Point(0, 10);
            this.rating_lbl.Name = "rating_lbl";
            this.rating_lbl.Size = new System.Drawing.Size(59, 20);
            this.rating_lbl.TabIndex = 9;
            this.rating_lbl.Text = "Rating:";
            // 
            // cancel_order_btn
            // 
            this.cancel_order_btn.BackColor = System.Drawing.Color.DarkRed;
            this.cancel_order_btn.FlatAppearance.BorderSize = 0;
            this.cancel_order_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancel_order_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.cancel_order_btn.ForeColor = System.Drawing.Color.White;
            this.cancel_order_btn.Location = new System.Drawing.Point(340, 561);
            this.cancel_order_btn.Name = "cancel_order_btn";
            this.cancel_order_btn.Size = new System.Drawing.Size(150, 36);
            this.cancel_order_btn.TabIndex = 5;
            this.cancel_order_btn.Text = "Cancel Order";
            this.cancel_order_btn.UseVisualStyleBackColor = false;
            this.cancel_order_btn.Click += new System.EventHandler(this.cancel_order_btn_Click);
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
            this.orderid_combobox.Location = new System.Drawing.Point(104, 81);
            this.orderid_combobox.MaxDropDownItems = 3;
            this.orderid_combobox.Name = "orderid_combobox";
            this.orderid_combobox.Size = new System.Drawing.Size(200, 28);
            this.orderid_combobox.TabIndex = 29;
            // 
            // orderid_lbl
            // 
            this.orderid_lbl.AutoSize = true;
            this.orderid_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderid_lbl.Location = new System.Drawing.Point(22, 82);
            this.orderid_lbl.Name = "orderid_lbl";
            this.orderid_lbl.Size = new System.Drawing.Size(76, 23);
            this.orderid_lbl.TabIndex = 28;
            this.orderid_lbl.Text = "Order ID";
            // 
            // CustomerOrderEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.orderid_combobox);
            this.Controls.Add(this.orderid_lbl);
            this.Controls.Add(this.cancel_order_btn);
            this.Controls.Add(this.feedback_panel);
            this.Controls.Add(this.order_items_group);
            this.Controls.Add(this.order_details_group);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.close_btn);
            this.Name = "CustomerOrderEdit";
            this.Size = new System.Drawing.Size(510, 630);
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
            this.order_details_group.ResumeLayout(false);
            this.order_details_group.PerformLayout();
            this.order_items_group.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.order_items_grid)).EndInit();
            this.feedback_panel.ResumeLayout(false);
            this.feedback_panel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.PictureBox close_btn;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.GroupBox order_details_group;
        private System.Windows.Forms.Label order_date_lbl;
        private System.Windows.Forms.Label order_date_title;
        private System.Windows.Forms.Label total_amount_lbl;
        private System.Windows.Forms.Label total_amount_title;
        private System.Windows.Forms.Label order_status_lbl;
        private System.Windows.Forms.Label order_status_title;
        private System.Windows.Forms.Label payment_status_lbl;
        private System.Windows.Forms.Label payment_status_title;
        private System.Windows.Forms.Label payment_method_lbl;
        private System.Windows.Forms.Label payment_method_title;
        private System.Windows.Forms.Label notes_lbl;
        private System.Windows.Forms.Label notes_title;
        private System.Windows.Forms.Label shipping_address_lbl;
        private System.Windows.Forms.Label shipping_address_title;
        private System.Windows.Forms.GroupBox order_items_group;
        private System.Windows.Forms.DataGridView order_items_grid;
        private System.Windows.Forms.Panel feedback_panel;
        private System.Windows.Forms.Label rating_lbl;
        private System.Windows.Forms.RadioButton rating_1;
        private System.Windows.Forms.RadioButton rating_2;
        private System.Windows.Forms.RadioButton rating_3;
        private System.Windows.Forms.RadioButton rating_4;
        private System.Windows.Forms.RadioButton rating_5;
        private System.Windows.Forms.TextBox feedback_textbox;
        private System.Windows.Forms.Label feedback_lbl;
        private System.Windows.Forms.Button submit_feedback_btn;
        private System.Windows.Forms.Button cancel_order_btn;
        private System.Windows.Forms.ComboBox orderid_combobox;
        private System.Windows.Forms.Label orderid_lbl;
    }
}