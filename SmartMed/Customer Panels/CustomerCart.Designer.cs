namespace SmartMed.Customer_Panels
{
    partial class CustomerCart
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.top_panel = new System.Windows.Forms.Panel();
            this.heading = new System.Windows.Forms.Label();
            this.cart_table = new System.Windows.Forms.DataGridView();
            this.order_panel = new System.Windows.Forms.Panel();
            this.order_btn = new System.Windows.Forms.Button();
            this.price_lbl = new System.Windows.Forms.Label();
            this.total_amount_lbl = new System.Windows.Forms.Label();
            this.clear_btn = new System.Windows.Forms.Button();
            this.order_product_panel = new System.Windows.Forms.Panel();
            this.top_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cart_table)).BeginInit();
            this.order_panel.SuspendLayout();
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
            this.top_panel.TabIndex = 14;
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(20, 24);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(68, 32);
            this.heading.TabIndex = 3;
            this.heading.Text = "Cart";
            // 
            // cart_table
            // 
            this.cart_table.AllowUserToAddRows = false;
            this.cart_table.AllowUserToResizeColumns = false;
            this.cart_table.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(2);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.MintCream;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.cart_table.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.cart_table.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.cart_table.BackgroundColor = System.Drawing.Color.White;
            this.cart_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cart_table.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.cart_table.ColumnHeadersHeight = 29;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(2);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.MintCream;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.cart_table.DefaultCellStyle = dataGridViewCellStyle2;
            this.cart_table.Location = new System.Drawing.Point(26, 97);
            this.cart_table.Name = "cart_table";
            this.cart_table.RowHeadersVisible = false;
            this.cart_table.RowHeadersWidth = 51;
            this.cart_table.RowTemplate.Height = 40;
            this.cart_table.Size = new System.Drawing.Size(780, 580);
            this.cart_table.TabIndex = 16;
            // 
            // order_panel
            // 
            this.order_panel.BackColor = System.Drawing.Color.White;
            this.order_panel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.order_panel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.order_panel.Controls.Add(this.order_btn);
            this.order_panel.Controls.Add(this.price_lbl);
            this.order_panel.Controls.Add(this.total_amount_lbl);
            this.order_panel.Controls.Add(this.clear_btn);
            this.order_panel.Controls.Add(this.order_product_panel);
            this.order_panel.Location = new System.Drawing.Point(850, 97);
            this.order_panel.Name = "order_panel";
            this.order_panel.Size = new System.Drawing.Size(365, 600);
            this.order_panel.TabIndex = 17;
            // 
            // order_btn
            // 
            this.order_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.order_btn.FlatAppearance.BorderSize = 0;
            this.order_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.order_btn.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.order_btn.ForeColor = System.Drawing.Color.White;
            this.order_btn.Location = new System.Drawing.Point(223, 539);
            this.order_btn.Name = "order_btn";
            this.order_btn.Size = new System.Drawing.Size(120, 40);
            this.order_btn.TabIndex = 4;
            this.order_btn.Text = "Order";
            this.order_btn.UseVisualStyleBackColor = false;
            this.order_btn.Click += new System.EventHandler(this.order_btn_Click);
            // 
            // price_lbl
            // 
            this.price_lbl.AutoSize = true;
            this.price_lbl.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price_lbl.Location = new System.Drawing.Point(272, 498);
            this.price_lbl.Name = "price_lbl";
            this.price_lbl.Size = new System.Drawing.Size(55, 23);
            this.price_lbl.TabIndex = 3;
            this.price_lbl.Text = "00.00";
            this.price_lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // total_amount_lbl
            // 
            this.total_amount_lbl.AutoSize = true;
            this.total_amount_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.total_amount_lbl.Location = new System.Drawing.Point(14, 498);
            this.total_amount_lbl.Name = "total_amount_lbl";
            this.total_amount_lbl.Size = new System.Drawing.Size(117, 23);
            this.total_amount_lbl.TabIndex = 2;
            this.total_amount_lbl.Text = "Total Amount:";
            // 
            // clear_btn
            // 
            this.clear_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.clear_btn.FlatAppearance.BorderSize = 0;
            this.clear_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clear_btn.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clear_btn.ForeColor = System.Drawing.Color.White;
            this.clear_btn.Location = new System.Drawing.Point(18, 539);
            this.clear_btn.Name = "clear_btn";
            this.clear_btn.Size = new System.Drawing.Size(120, 40);
            this.clear_btn.TabIndex = 1;
            this.clear_btn.Text = "Clear";
            this.clear_btn.UseVisualStyleBackColor = false;
            this.clear_btn.Click += new System.EventHandler(this.clear_btn_Click);
            // 
            // order_product_panel
            // 
            this.order_product_panel.AutoScroll = true;
            this.order_product_panel.Location = new System.Drawing.Point(18, 21);
            this.order_product_panel.Name = "order_product_panel";
            this.order_product_panel.Size = new System.Drawing.Size(325, 460);
            this.order_product_panel.TabIndex = 0;
            // 
            // CustomerCart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1256, 753);
            this.Controls.Add(this.order_panel);
            this.Controls.Add(this.cart_table);
            this.Controls.Add(this.top_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CustomerCart";
            this.Text = "CustomerCart";
            this.top_panel.ResumeLayout(false);
            this.top_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cart_table)).EndInit();
            this.order_panel.ResumeLayout(false);
            this.order_panel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel top_panel;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.DataGridView cart_table;
        private System.Windows.Forms.Panel order_panel;
        private System.Windows.Forms.Label total_amount_lbl;
        private System.Windows.Forms.Button clear_btn;
        private System.Windows.Forms.Panel order_product_panel;
        private System.Windows.Forms.Label price_lbl;
        private System.Windows.Forms.Button order_btn;
    }
}