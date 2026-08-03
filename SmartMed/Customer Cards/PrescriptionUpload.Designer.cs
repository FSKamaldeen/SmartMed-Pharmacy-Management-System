namespace SmartMed.Customer_Cards
{
    partial class PrescriptionUpload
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrescriptionUpload));
            this.close_btn = new System.Windows.Forms.PictureBox();
            this.heading = new System.Windows.Forms.Label();
            this.product_list_lbl = new System.Windows.Forms.Label();
            this.image_picbox = new System.Windows.Forms.PictureBox();
            this.browse_btn = new System.Windows.Forms.Button();
            this.upload_btn = new System.Windows.Forms.Button();
            this.upload_status_lbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.image_picbox)).BeginInit();
            this.SuspendLayout();
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(440, 21);
            this.close_btn.Name = "close_btn";
            this.close_btn.Size = new System.Drawing.Size(40, 40);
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
            this.heading.Location = new System.Drawing.Point(20, 21);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(261, 32);
            this.heading.TabIndex = 1;
            this.heading.Text = "Prescription Upload";
            // 
            // product_list_lbl
            // 
            this.product_list_lbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.product_list_lbl.Location = new System.Drawing.Point(20, 66);
            this.product_list_lbl.Name = "product_list_lbl";
            this.product_list_lbl.Size = new System.Drawing.Size(460, 80);
            this.product_list_lbl.TabIndex = 2;
            this.product_list_lbl.Text = "Products requiring prescription:";
            // 
            // image_picbox
            // 
            this.image_picbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.image_picbox.Location = new System.Drawing.Point(20, 156);
            this.image_picbox.Name = "image_picbox";
            this.image_picbox.Size = new System.Drawing.Size(250, 200);
            this.image_picbox.TabIndex = 3;
            this.image_picbox.TabStop = false;
            // 
            // browse_btn
            // 
            this.browse_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.browse_btn.FlatAppearance.BorderSize = 0;
            this.browse_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.browse_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.browse_btn.ForeColor = System.Drawing.Color.White;
            this.browse_btn.Location = new System.Drawing.Point(290, 156);
            this.browse_btn.Name = "browse_btn";
            this.browse_btn.Size = new System.Drawing.Size(190, 40);
            this.browse_btn.TabIndex = 4;
            this.browse_btn.Text = "Browse Image";
            this.browse_btn.UseVisualStyleBackColor = false;
            this.browse_btn.Click += new System.EventHandler(this.browse_btn_Click);
            // 
            // upload_btn
            // 
            this.upload_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.upload_btn.FlatAppearance.BorderSize = 0;
            this.upload_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.upload_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.upload_btn.ForeColor = System.Drawing.Color.White;
            this.upload_btn.Location = new System.Drawing.Point(380, 389);
            this.upload_btn.Name = "upload_btn";
            this.upload_btn.Size = new System.Drawing.Size(100, 40);
            this.upload_btn.TabIndex = 6;
            this.upload_btn.Text = "Upload";
            this.upload_btn.UseVisualStyleBackColor = false;
            this.upload_btn.Click += new System.EventHandler(this.upload_btn_Click);
            // 
            // upload_status_lbl
            // 
            this.upload_status_lbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.upload_status_lbl.ForeColor = System.Drawing.Color.Gray;
            this.upload_status_lbl.Location = new System.Drawing.Point(290, 206);
            this.upload_status_lbl.Name = "upload_status_lbl";
            this.upload_status_lbl.Size = new System.Drawing.Size(190, 30);
            this.upload_status_lbl.TabIndex = 5;
            this.upload_status_lbl.Text = "No image selected";
            this.upload_status_lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PrescriptionUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.upload_btn);
            this.Controls.Add(this.upload_status_lbl);
            this.Controls.Add(this.browse_btn);
            this.Controls.Add(this.image_picbox);
            this.Controls.Add(this.product_list_lbl);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.close_btn);
            this.Name = "PrescriptionUpload";
            this.Size = new System.Drawing.Size(500, 450);
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.image_picbox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.PictureBox close_btn;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Label product_list_lbl;
        private System.Windows.Forms.PictureBox image_picbox;
        private System.Windows.Forms.Button browse_btn;
        private System.Windows.Forms.Button upload_btn;
        private System.Windows.Forms.Label upload_status_lbl;
    }
}