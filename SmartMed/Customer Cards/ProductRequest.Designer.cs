namespace SmartMed.Cards
{
    partial class ProductRequest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductRequest));
            this.close_btn = new System.Windows.Forms.PictureBox();
            this.send_request_btn = new System.Windows.Forms.Button();
            this.name_lbl = new System.Windows.Forms.Label();
            this.name_textbox = new System.Windows.Forms.TextBox();
            this.notes_lbl = new System.Windows.Forms.Label();
            this.notes_textbox = new System.Windows.Forms.TextBox();
            this.title_lbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            this.SuspendLayout();
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(361, 34);
            this.close_btn.Name = "close_btn";
            this.close_btn.Size = new System.Drawing.Size(40, 40);
            this.close_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.close_btn.TabIndex = 11;
            this.close_btn.TabStop = false;
            this.close_btn.Click += new System.EventHandler(this.close_btn_Click);
            // 
            // send_request_btn
            // 
            this.send_request_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.send_request_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.send_request_btn.FlatAppearance.BorderSize = 0;
            this.send_request_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.send_request_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.send_request_btn.ForeColor = System.Drawing.Color.White;
            this.send_request_btn.Location = new System.Drawing.Point(251, 314);
            this.send_request_btn.Name = "send_request_btn";
            this.send_request_btn.Size = new System.Drawing.Size(150, 36);
            this.send_request_btn.TabIndex = 42;
            this.send_request_btn.Text = "Send Request";
            this.send_request_btn.UseVisualStyleBackColor = false;
            this.send_request_btn.Click += new System.EventHandler(this.send_request_btn_Click);
            // 
            // name_lbl
            // 
            this.name_lbl.AutoSize = true;
            this.name_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_lbl.Location = new System.Drawing.Point(27, 89);
            this.name_lbl.Name = "name_lbl";
            this.name_lbl.Size = new System.Drawing.Size(121, 23);
            this.name_lbl.TabIndex = 44;
            this.name_lbl.Text = "Product Name";
            // 
            // name_textbox
            // 
            this.name_textbox.BackColor = System.Drawing.Color.White;
            this.name_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.name_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_textbox.ForeColor = System.Drawing.Color.Black;
            this.name_textbox.Location = new System.Drawing.Point(31, 121);
            this.name_textbox.Name = "name_textbox";
            this.name_textbox.Size = new System.Drawing.Size(370, 27);
            this.name_textbox.TabIndex = 43;
            // 
            // notes_lbl
            // 
            this.notes_lbl.AutoSize = true;
            this.notes_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notes_lbl.Location = new System.Drawing.Point(27, 162);
            this.notes_lbl.Name = "notes_lbl";
            this.notes_lbl.Size = new System.Drawing.Size(55, 23);
            this.notes_lbl.TabIndex = 46;
            this.notes_lbl.Text = "Notes";
            // 
            // notes_textbox
            // 
            this.notes_textbox.BackColor = System.Drawing.Color.White;
            this.notes_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.notes_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notes_textbox.ForeColor = System.Drawing.Color.Black;
            this.notes_textbox.Location = new System.Drawing.Point(31, 194);
            this.notes_textbox.Multiline = true;
            this.notes_textbox.Name = "notes_textbox";
            this.notes_textbox.Size = new System.Drawing.Size(370, 100);
            this.notes_textbox.TabIndex = 45;
            // 
            // title_lbl
            // 
            this.title_lbl.AutoSize = true;
            this.title_lbl.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title_lbl.Location = new System.Drawing.Point(27, 34);
            this.title_lbl.Name = "title_lbl";
            this.title_lbl.Size = new System.Drawing.Size(153, 25);
            this.title_lbl.TabIndex = 47;
            this.title_lbl.Text = "Request Product";
            // 
            // ProductRequest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.title_lbl);
            this.Controls.Add(this.notes_lbl);
            this.Controls.Add(this.notes_textbox);
            this.Controls.Add(this.name_lbl);
            this.Controls.Add(this.name_textbox);
            this.Controls.Add(this.send_request_btn);
            this.Controls.Add(this.close_btn);
            this.Name = "ProductRequest";
            this.Size = new System.Drawing.Size(430, 380);
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox close_btn;
        private System.Windows.Forms.Button send_request_btn;
        private System.Windows.Forms.Label name_lbl;
        private System.Windows.Forms.TextBox name_textbox;
        private System.Windows.Forms.Label notes_lbl;
        private System.Windows.Forms.TextBox notes_textbox;
        private System.Windows.Forms.Label title_lbl;
    }
}
