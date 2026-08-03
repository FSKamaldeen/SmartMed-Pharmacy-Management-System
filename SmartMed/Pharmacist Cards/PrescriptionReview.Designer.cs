namespace SmartMed.Cards
{
    partial class PrescriptionReview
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrescriptionReview));
            this.prescription_image = new System.Windows.Forms.PictureBox();
            this.message_lbl = new System.Windows.Forms.Label();
            this.message_textbox = new System.Windows.Forms.TextBox();
            this.cancel_btn = new System.Windows.Forms.Button();
            this.send_btn = new System.Windows.Forms.Button();
            this.review_title = new System.Windows.Forms.Label();
            this.accept_radio = new System.Windows.Forms.RadioButton();
            this.reject_radio = new System.Windows.Forms.RadioButton();
            this.close_btn = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.prescription_image)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            this.SuspendLayout();
            // 
            // prescription_image
            // 
            this.prescription_image.Location = new System.Drawing.Point(25, 23);
            this.prescription_image.Name = "prescription_image";
            this.prescription_image.Size = new System.Drawing.Size(250, 310);
            this.prescription_image.TabIndex = 0;
            this.prescription_image.TabStop = false;
            this.prescription_image.Click += new System.EventHandler(this.prescription_image_Click);
            // 
            // message_lbl
            // 
            this.message_lbl.AutoSize = true;
            this.message_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.message_lbl.Location = new System.Drawing.Point(309, 107);
            this.message_lbl.Name = "message_lbl";
            this.message_lbl.Size = new System.Drawing.Size(77, 23);
            this.message_lbl.TabIndex = 22;
            this.message_lbl.Text = "Message";
            // 
            // message_textbox
            // 
            this.message_textbox.BackColor = System.Drawing.Color.White;
            this.message_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.message_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.message_textbox.ForeColor = System.Drawing.Color.Black;
            this.message_textbox.Location = new System.Drawing.Point(313, 142);
            this.message_textbox.Multiline = true;
            this.message_textbox.Name = "message_textbox";
            this.message_textbox.Size = new System.Drawing.Size(250, 120);
            this.message_textbox.TabIndex = 21;
            // 
            // cancel_btn
            // 
            this.cancel_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.cancel_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cancel_btn.FlatAppearance.BorderSize = 0;
            this.cancel_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancel_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancel_btn.ForeColor = System.Drawing.Color.White;
            this.cancel_btn.Location = new System.Drawing.Point(345, 297);
            this.cancel_btn.Name = "cancel_btn";
            this.cancel_btn.Size = new System.Drawing.Size(100, 36);
            this.cancel_btn.TabIndex = 30;
            this.cancel_btn.Text = "Cancel";
            this.cancel_btn.UseVisualStyleBackColor = false;
            this.cancel_btn.Click += new System.EventHandler(this.cancel_btn_Click);
            // 
            // send_btn
            // 
            this.send_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.send_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.send_btn.FlatAppearance.BorderSize = 0;
            this.send_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.send_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.send_btn.ForeColor = System.Drawing.Color.White;
            this.send_btn.Location = new System.Drawing.Point(464, 297);
            this.send_btn.Name = "send_btn";
            this.send_btn.Size = new System.Drawing.Size(100, 36);
            this.send_btn.TabIndex = 29;
            this.send_btn.Text = "Send";
            this.send_btn.UseVisualStyleBackColor = false;
            this.send_btn.Click += new System.EventHandler(this.send_btn_Click);
            // 
            // review_title
            // 
            this.review_title.AutoSize = true;
            this.review_title.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.review_title.Location = new System.Drawing.Point(310, 23);
            this.review_title.Name = "review_title";
            this.review_title.Size = new System.Drawing.Size(65, 23);
            this.review_title.TabIndex = 31;
            this.review_title.Text = "Review";
            // 
            // accept_radio
            // 
            this.accept_radio.AutoSize = true;
            this.accept_radio.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.accept_radio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.accept_radio.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.accept_radio.Location = new System.Drawing.Point(313, 59);
            this.accept_radio.Name = "accept_radio";
            this.accept_radio.Size = new System.Drawing.Size(82, 27);
            this.accept_radio.TabIndex = 32;
            this.accept_radio.TabStop = true;
            this.accept_radio.Text = "Accept";
            this.accept_radio.UseVisualStyleBackColor = true;
            // 
            // reject_radio
            // 
            this.reject_radio.AutoSize = true;
            this.reject_radio.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.reject_radio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reject_radio.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reject_radio.Location = new System.Drawing.Point(429, 59);
            this.reject_radio.Name = "reject_radio";
            this.reject_radio.Size = new System.Drawing.Size(76, 27);
            this.reject_radio.TabIndex = 33;
            this.reject_radio.TabStop = true;
            this.reject_radio.Text = "Reject";
            this.reject_radio.UseVisualStyleBackColor = true;
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(533, 16);
            this.close_btn.Name = "close_btn";
            this.close_btn.Size = new System.Drawing.Size(40, 40);
            this.close_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.close_btn.TabIndex = 34;
            this.close_btn.TabStop = false;
            this.close_btn.Click += new System.EventHandler(this.close_btn_Click);
            // 
            // PrescriptionReview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.close_btn);
            this.Controls.Add(this.reject_radio);
            this.Controls.Add(this.accept_radio);
            this.Controls.Add(this.review_title);
            this.Controls.Add(this.cancel_btn);
            this.Controls.Add(this.send_btn);
            this.Controls.Add(this.message_lbl);
            this.Controls.Add(this.message_textbox);
            this.Controls.Add(this.prescription_image);
            this.Name = "PrescriptionReview";
            this.Size = new System.Drawing.Size(600, 360);
            ((System.ComponentModel.ISupportInitialize)(this.prescription_image)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox prescription_image;
        private System.Windows.Forms.Label message_lbl;
        private System.Windows.Forms.TextBox message_textbox;
        private System.Windows.Forms.Button cancel_btn;
        private System.Windows.Forms.Button send_btn;
        private System.Windows.Forms.Label review_title;
        private System.Windows.Forms.RadioButton accept_radio;
        private System.Windows.Forms.RadioButton reject_radio;
        private System.Windows.Forms.PictureBox close_btn;
    }
}
