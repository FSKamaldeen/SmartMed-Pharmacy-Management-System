namespace SmartMed.Cards
{
    partial class Product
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
            this.product_name_lbl = new System.Windows.Forms.Label();
            this.price_lbl = new System.Windows.Forms.Label();
            this.product_image = new System.Windows.Forms.PictureBox();
            this.discount_badge = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.product_image)).BeginInit();
            this.SuspendLayout();
            // 
            // product_name_lbl
            // 
            this.product_name_lbl.AutoSize = true;
            this.product_name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.product_name_lbl.Location = new System.Drawing.Point(16, 169);
            this.product_name_lbl.MaximumSize = new System.Drawing.Size(140, 40);
            this.product_name_lbl.Name = "product_name_lbl";
            this.product_name_lbl.Size = new System.Drawing.Size(108, 20);
            this.product_name_lbl.TabIndex = 0;
            this.product_name_lbl.Text = "Product Name";
            // 
            // price_lbl
            // 
            this.price_lbl.AutoSize = true;
            this.price_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.price_lbl.Location = new System.Drawing.Point(110, 207);
            this.price_lbl.Name = "price_lbl";
            this.price_lbl.Size = new System.Drawing.Size(50, 23);
            this.price_lbl.TabIndex = 1;
            this.price_lbl.Text = "00.00";
            this.price_lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // product_image
            // 
            this.product_image.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.product_image.Location = new System.Drawing.Point(20, 17);
            this.product_image.Name = "product_image";
            this.product_image.Size = new System.Drawing.Size(140, 140);
            this.product_image.TabIndex = 2;
            this.product_image.TabStop = false;
            // 
            // discount_badge
            // 
            this.discount_badge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.discount_badge.AutoSize = true;
            this.discount_badge.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.discount_badge.ForeColor = System.Drawing.Color.DarkRed;
            this.discount_badge.Location = new System.Drawing.Point(102, 19);
            this.discount_badge.Name = "discount_badge";
            this.discount_badge.Size = new System.Drawing.Size(38, 25);
            this.discount_badge.TabIndex = 3;
            this.discount_badge.Text = "0%";
            this.discount_badge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.discount_badge);
            this.Controls.Add(this.product_image);
            this.Controls.Add(this.price_lbl);
            this.Controls.Add(this.product_name_lbl);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "Product";
            this.Size = new System.Drawing.Size(180, 250);
            ((System.ComponentModel.ISupportInitialize)(this.product_image)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label product_name_lbl;
        private System.Windows.Forms.Label price_lbl;
        private System.Windows.Forms.PictureBox product_image;
        private System.Windows.Forms.Label discount_badge;
    }
}
