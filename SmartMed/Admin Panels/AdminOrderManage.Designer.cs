namespace SmartMed.Admin_Panels
{
    partial class AdminOrderManage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminOrderManage));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.search_panel = new System.Windows.Forms.Panel();
            this.clear_btn = new System.Windows.Forms.Button();
            this.edit_btn = new System.Windows.Forms.Button();
            this.filter_combobox = new System.Windows.Forms.ComboBox();
            this.search_btn = new System.Windows.Forms.PictureBox();
            this.search_textbox = new System.Windows.Forms.TextBox();
            this.top_panel = new System.Windows.Forms.Panel();
            this.heading = new System.Windows.Forms.Label();
            this.order_management_table = new System.Windows.Forms.DataGridView();
            this.search_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.search_btn)).BeginInit();
            this.top_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.order_management_table)).BeginInit();
            this.SuspendLayout();
            // 
            // search_panel
            // 
            this.search_panel.Controls.Add(this.clear_btn);
            this.search_panel.Controls.Add(this.edit_btn);
            this.search_panel.Controls.Add(this.filter_combobox);
            this.search_panel.Controls.Add(this.search_btn);
            this.search_panel.Controls.Add(this.search_textbox);
            this.search_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.search_panel.Location = new System.Drawing.Point(0, 80);
            this.search_panel.Name = "search_panel";
            this.search_panel.Size = new System.Drawing.Size(1256, 80);
            this.search_panel.TabIndex = 11;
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
            // edit_btn
            // 
            this.edit_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.edit_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.edit_btn.FlatAppearance.BorderSize = 0;
            this.edit_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.edit_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.edit_btn.ForeColor = System.Drawing.Color.White;
            this.edit_btn.Location = new System.Drawing.Point(1126, 21);
            this.edit_btn.Name = "edit_btn";
            this.edit_btn.Size = new System.Drawing.Size(100, 40);
            this.edit_btn.TabIndex = 4;
            this.edit_btn.Text = "Edit";
            this.edit_btn.UseVisualStyleBackColor = false;
            this.edit_btn.Click += new System.EventHandler(this.edit_btn_Click);
            // 
            // filter_combobox
            // 
            this.filter_combobox.BackColor = System.Drawing.Color.White;
            this.filter_combobox.DropDownHeight = 120;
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
            this.top_panel.TabIndex = 10;
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(28, 23);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(252, 32);
            this.heading.TabIndex = 3;
            this.heading.Text = "Order Management";
            // 
            // order_management_table
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(2);
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.MintCream;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.order_management_table.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.order_management_table.BackgroundColor = System.Drawing.Color.White;
            this.order_management_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.order_management_table.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.order_management_table.ColumnHeadersHeight = 29;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.Padding = new System.Windows.Forms.Padding(2);
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.MintCream;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.order_management_table.DefaultCellStyle = dataGridViewCellStyle8;
            this.order_management_table.Location = new System.Drawing.Point(26, 204);
            this.order_management_table.Name = "order_management_table";
            this.order_management_table.RowHeadersWidth = 51;
            this.order_management_table.Size = new System.Drawing.Size(1200, 496);
            this.order_management_table.TabIndex = 12;
            // 
            // AdminOrderManage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1256, 753);
            this.Controls.Add(this.search_panel);
            this.Controls.Add(this.top_panel);
            this.Controls.Add(this.order_management_table);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AdminOrderManage";
            this.Text = "AdminOrderManage";
            this.search_panel.ResumeLayout(false);
            this.search_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.search_btn)).EndInit();
            this.top_panel.ResumeLayout(false);
            this.top_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.order_management_table)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel search_panel;
        private System.Windows.Forms.Button clear_btn;
        private System.Windows.Forms.Button edit_btn;
        private System.Windows.Forms.ComboBox filter_combobox;
        private System.Windows.Forms.PictureBox search_btn;
        private System.Windows.Forms.TextBox search_textbox;
        private System.Windows.Forms.Panel top_panel;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.DataGridView order_management_table;
    }
}