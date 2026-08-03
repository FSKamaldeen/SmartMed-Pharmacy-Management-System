namespace SmartMed.Cards
{
    partial class PrescriptionDecodeRequest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrescriptionDecodeRequest));
            this.add_image_btn = new System.Windows.Forms.PictureBox();
            this.image_picbox = new System.Windows.Forms.PictureBox();
            this.title_lbl = new System.Windows.Forms.Label();
            this.upload_prescription_btn = new System.Windows.Forms.Button();
            this.close_btn = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.add_image_btn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.image_picbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            this.SuspendLayout();
            // 
            // add_image_btn
            // 
            this.add_image_btn.Image = ((System.Drawing.Image)(resources.GetObject("add_image_btn.Image")));
            this.add_image_btn.Location = new System.Drawing.Point(28, 266);
            this.add_image_btn.Name = "add_image_btn";
            this.add_image_btn.Size = new System.Drawing.Size(400, 40);
            this.add_image_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.add_image_btn.TabIndex = 30;
            this.add_image_btn.TabStop = false;
            this.add_image_btn.Click += new System.EventHandler(this.add_image_btn_Click);
            // 
            // image_picbox
            // 
            this.image_picbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.image_picbox.Location = new System.Drawing.Point(28, 101);
            this.image_picbox.Name = "image_picbox";
            this.image_picbox.Size = new System.Drawing.Size(400, 150);
            this.image_picbox.TabIndex = 29;
            this.image_picbox.TabStop = false;
            // 
            // title_lbl
            // 
            this.title_lbl.AutoSize = true;
            this.title_lbl.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title_lbl.Location = new System.Drawing.Point(23, 33);
            this.title_lbl.Name = "title_lbl";
            this.title_lbl.Size = new System.Drawing.Size(227, 25);
            this.title_lbl.TabIndex = 50;
            this.title_lbl.Text = "Decode your Prescription";
            // 
            // upload_prescription_btn
            // 
            this.upload_prescription_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.upload_prescription_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.upload_prescription_btn.FlatAppearance.BorderSize = 0;
            this.upload_prescription_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.upload_prescription_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.upload_prescription_btn.ForeColor = System.Drawing.Color.White;
            this.upload_prescription_btn.Location = new System.Drawing.Point(253, 336);
            this.upload_prescription_btn.Name = "upload_prescription_btn";
            this.upload_prescription_btn.Size = new System.Drawing.Size(175, 36);
            this.upload_prescription_btn.TabIndex = 49;
            this.upload_prescription_btn.Text = "Upload Prescription";
            this.upload_prescription_btn.UseVisualStyleBackColor = false;
            this.upload_prescription_btn.Click += new System.EventHandler(this.send_request_btn_Click);
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(388, 33);
            this.close_btn.Name = "close_btn";
            this.close_btn.Size = new System.Drawing.Size(40, 40);
            this.close_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.close_btn.TabIndex = 48;
            this.close_btn.TabStop = false;
            this.close_btn.Click += new System.EventHandler(this.close_btn_Click);
            // 
            // PrescriptionDecodeRequest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.title_lbl);
            this.Controls.Add(this.upload_prescription_btn);
            this.Controls.Add(this.close_btn);
            this.Controls.Add(this.add_image_btn);
            this.Controls.Add(this.image_picbox);
            this.Name = "PrescriptionDecodeRequest";
            this.Size = new System.Drawing.Size(460, 400);
            ((System.ComponentModel.ISupportInitialize)(this.add_image_btn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.image_picbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox add_image_btn;
        private System.Windows.Forms.PictureBox image_picbox;
        private System.Windows.Forms.Label title_lbl;
        private System.Windows.Forms.Button upload_prescription_btn;
        private System.Windows.Forms.PictureBox close_btn;
    }
}
