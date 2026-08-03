namespace SmartMed.Customer_Panels
{
    partial class CustomerOrder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerOrder));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.search_panel = new System.Windows.Forms.Panel();
            this.order_edit_btn = new System.Windows.Forms.Button();
            this.clear_btn = new System.Windows.Forms.Button();
            this.filter_combobox = new System.Windows.Forms.ComboBox();
            this.search_btn = new System.Windows.Forms.PictureBox();
            this.search_textbox = new System.Windows.Forms.TextBox();
            this.top_panel = new System.Windows.Forms.Panel();
            this.heading = new System.Windows.Forms.Label();
            this.order_table = new System.Windows.Forms.DataGridView();
            this.search_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.search_btn)).BeginInit();
            this.top_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.order_table)).BeginInit();
            this.SuspendLayout();
            // 
            // search_panel
            // 
            this.search_panel.Controls.Add(this.order_edit_btn);
            this.search_panel.Controls.Add(this.clear_btn);
            this.search_panel.Controls.Add(this.filter_combobox);
            this.search_panel.Controls.Add(this.search_btn);
            this.search_panel.Controls.Add(this.search_textbox);
            this.search_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.search_panel.Location = new System.Drawing.Point(0, 80);
            this.search_panel.Name = "search_panel";
            this.search_panel.Size = new System.Drawing.Size(1256, 80);
            this.search_panel.TabIndex = 15;
            // 
            // order_edit_btn
            // 
            this.order_edit_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.order_edit_btn.FlatAppearance.BorderSize = 0;
            this.order_edit_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.order_edit_btn.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.order_edit_btn.ForeColor = System.Drawing.Color.White;
            this.order_edit_btn.Location = new System.Drawing.Point(1086, 21);
            this.order_edit_btn.Name = "order_edit_btn";
            this.order_edit_btn.Size = new System.Drawing.Size(120, 40);
            this.order_edit_btn.TabIndex = 6;
            this.order_edit_btn.Text = "Edit";
            this.order_edit_btn.UseVisualStyleBackColor = false;
            this.order_edit_btn.Click += new System.EventHandler(this.order_edit_btn_Click);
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
            this.filter_combobox.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.filter_combobox.ForeColor = System.Drawing.Color.Black;
            this.filter_combobox.FormattingEnabled = true;
            this.filter_combobox.IntegralHeight = false;
            this.filter_combobox.Items.AddRange(new object[] {
            "Delivered",
            "Pending",
            "Under Review",
            "Ready for Pickup",
            "Paid",
            "Cancelled"});
            this.filter_combobox.Location = new System.Drawing.Point(489, 20);
            this.filter_combobox.Name = "filter_combobox";
            this.filter_combobox.Size = new System.Drawing.Size(150, 25);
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
            this.top_panel.Controls.Add(this.heading);
            this.top_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.top_panel.Location = new System.Drawing.Point(0, 0);
            this.top_panel.Name = "top_panel";
            this.top_panel.Size = new System.Drawing.Size(1256, 80);
            this.top_panel.TabIndex = 14;
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(20, 24);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(84, 32);
            this.heading.TabIndex = 3;
            this.heading.Text = "Order";
            // 
            // order_table
            // 
            this.order_table.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(2);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.MintCream;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.order_table.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.order_table.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.order_table.BackgroundColor = System.Drawing.Color.White;
            this.order_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.order_table.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.order_table.ColumnHeadersHeight = 29;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(2);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.MintCream;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.order_table.DefaultCellStyle = dataGridViewCellStyle2;
            this.order_table.Location = new System.Drawing.Point(26, 175);
            this.order_table.Name = "order_table";
            this.order_table.RowHeadersWidth = 51;
            this.order_table.RowTemplate.Height = 30;
            this.order_table.Size = new System.Drawing.Size(1180, 520);
            this.order_table.TabIndex = 17;
            // 
            // CustomerOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1256, 753);
            this.Controls.Add(this.order_table);
            this.Controls.Add(this.search_panel);
            this.Controls.Add(this.top_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CustomerOrder";
            this.Text = "CustomerOrder";
            this.search_panel.ResumeLayout(false);
            this.search_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.search_btn)).EndInit();
            this.top_panel.ResumeLayout(false);
            this.top_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.order_table)).EndInit();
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
        private System.Windows.Forms.DataGridView order_table;
        private System.Windows.Forms.Button order_edit_btn;
    }
}