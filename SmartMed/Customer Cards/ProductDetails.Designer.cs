namespace SmartMed.Customer_Cards
{
    partial class ProductDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductDetails));
            this.product_image = new System.Windows.Forms.PictureBox();
            this.title_lbl = new System.Windows.Forms.Label();
            this.add_cart_btn = new System.Windows.Forms.Button();
            this.close_btn = new System.Windows.Forms.PictureBox();
            this.details_textbox = new System.Windows.Forms.TextBox();
            this.generic_name_lbl = new System.Windows.Forms.Label();
            this.dosage_lbl = new System.Windows.Forms.Label();
            this.generic_name = new System.Windows.Forms.Label();
            this.dosage = new System.Windows.Forms.Label();
            this.price = new System.Windows.Forms.Label();
            this.price_lbl = new System.Windows.Forms.Label();
            this.sub_title_lbl = new System.Windows.Forms.Label();
            this.review_panel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.product_image)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            this.SuspendLayout();
            // 
            // product_image
            // 
            this.product_image.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.product_image.Location = new System.Drawing.Point(41, 86);
            this.product_image.Name = "product_image";
            this.product_image.Size = new System.Drawing.Size(200, 200);
            this.product_image.TabIndex = 0;
            this.product_image.TabStop = false;
            // 
            // title_lbl
            // 
            this.title_lbl.AutoSize = true;
            this.title_lbl.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title_lbl.Location = new System.Drawing.Point(36, 30);
            this.title_lbl.Name = "title_lbl";
            this.title_lbl.Size = new System.Drawing.Size(134, 25);
            this.title_lbl.TabIndex = 53;
            this.title_lbl.Text = "Product Name";
            // 
            // add_cart_btn
            // 
            this.add_cart_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.add_cart_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.add_cart_btn.FlatAppearance.BorderSize = 0;
            this.add_cart_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.add_cart_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_cart_btn.ForeColor = System.Drawing.Color.White;
            this.add_cart_btn.Location = new System.Drawing.Point(383, 585);
            this.add_cart_btn.Name = "add_cart_btn";
            this.add_cart_btn.Size = new System.Drawing.Size(140, 36);
            this.add_cart_btn.TabIndex = 52;
            this.add_cart_btn.Text = "Add to Cart";
            this.add_cart_btn.UseVisualStyleBackColor = false;
            this.add_cart_btn.Click += new System.EventHandler(this.add_cart_btn_Click);
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(483, 30);
            this.close_btn.Name = "close_btn";
            this.close_btn.Size = new System.Drawing.Size(40, 40);
            this.close_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.close_btn.TabIndex = 51;
            this.close_btn.TabStop = false;
            this.close_btn.Click += new System.EventHandler(this.close_btn_Click);
            // 
            // details_textbox
            // 
            this.details_textbox.BackColor = System.Drawing.Color.White;
            this.details_textbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.details_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.details_textbox.Location = new System.Drawing.Point(283, 86);
            this.details_textbox.Multiline = true;
            this.details_textbox.Name = "details_textbox";
            this.details_textbox.Size = new System.Drawing.Size(240, 60);
            this.details_textbox.TabIndex = 54;
            // 
            // generic_name_lbl
            // 
            this.generic_name_lbl.AutoSize = true;
            this.generic_name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.generic_name_lbl.Location = new System.Drawing.Point(279, 153);
            this.generic_name_lbl.Name = "generic_name_lbl";
            this.generic_name_lbl.Size = new System.Drawing.Size(110, 20);
            this.generic_name_lbl.TabIndex = 55;
            this.generic_name_lbl.Text = "Generic Name:";
            // 
            // dosage_lbl
            // 
            this.dosage_lbl.AutoSize = true;
            this.dosage_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dosage_lbl.Location = new System.Drawing.Point(279, 180);
            this.dosage_lbl.Name = "dosage_lbl";
            this.dosage_lbl.Size = new System.Drawing.Size(64, 20);
            this.dosage_lbl.TabIndex = 56;
            this.dosage_lbl.Text = "Dosage:";
            // 
            // generic_name
            // 
            this.generic_name.AutoSize = true;
            this.generic_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.generic_name.Location = new System.Drawing.Point(395, 153);
            this.generic_name.Name = "generic_name";
            this.generic_name.Size = new System.Drawing.Size(103, 20);
            this.generic_name.TabIndex = 57;
            this.generic_name.Text = "Generic Name";
            // 
            // dosage
            // 
            this.dosage.AutoSize = true;
            this.dosage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dosage.Location = new System.Drawing.Point(349, 180);
            this.dosage.Name = "dosage";
            this.dosage.Size = new System.Drawing.Size(60, 20);
            this.dosage.TabIndex = 58;
            this.dosage.Text = "Dosage";
            // 
            // price
            // 
            this.price.AutoSize = true;
            this.price.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price.Location = new System.Drawing.Point(332, 206);
            this.price.Name = "price";
            this.price.Size = new System.Drawing.Size(44, 20);
            this.price.TabIndex = 60;
            this.price.Text = "00.00";
            // 
            // price_lbl
            // 
            this.price_lbl.AutoSize = true;
            this.price_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price_lbl.Location = new System.Drawing.Point(279, 206);
            this.price_lbl.Name = "price_lbl";
            this.price_lbl.Size = new System.Drawing.Size(47, 20);
            this.price_lbl.TabIndex = 59;
            this.price_lbl.Text = "Price:";
            // 
            // sub_title_lbl
            // 
            this.sub_title_lbl.AutoSize = true;
            this.sub_title_lbl.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sub_title_lbl.Location = new System.Drawing.Point(36, 300);
            this.sub_title_lbl.Name = "sub_title_lbl";
            this.sub_title_lbl.Size = new System.Drawing.Size(81, 25);
            this.sub_title_lbl.TabIndex = 61;
            this.sub_title_lbl.Text = "Reviews";
            // 
            // review_panel
            // 
            this.review_panel.Location = new System.Drawing.Point(41, 340);
            this.review_panel.Name = "review_panel";
            this.review_panel.Size = new System.Drawing.Size(482, 220);
            this.review_panel.TabIndex = 62;
            // 
            // ProductDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.review_panel);
            this.Controls.Add(this.sub_title_lbl);
            this.Controls.Add(this.price);
            this.Controls.Add(this.price_lbl);
            this.Controls.Add(this.dosage);
            this.Controls.Add(this.generic_name);
            this.Controls.Add(this.dosage_lbl);
            this.Controls.Add(this.generic_name_lbl);
            this.Controls.Add(this.details_textbox);
            this.Controls.Add(this.title_lbl);
            this.Controls.Add(this.add_cart_btn);
            this.Controls.Add(this.close_btn);
            this.Controls.Add(this.product_image);
            this.Name = "ProductDetails";
            this.Size = new System.Drawing.Size(560, 650);
            ((System.ComponentModel.ISupportInitialize)(this.product_image)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox product_image;
        private System.Windows.Forms.Label title_lbl;
        private System.Windows.Forms.Button add_cart_btn;
        private System.Windows.Forms.PictureBox close_btn;
        private System.Windows.Forms.TextBox details_textbox;
        private System.Windows.Forms.Label generic_name_lbl;
        private System.Windows.Forms.Label dosage_lbl;
        private System.Windows.Forms.Label generic_name;
        private System.Windows.Forms.Label dosage;
        private System.Windows.Forms.Label price;
        private System.Windows.Forms.Label price_lbl;
        private System.Windows.Forms.Label sub_title_lbl;
        private System.Windows.Forms.Panel review_panel;
    }
}
