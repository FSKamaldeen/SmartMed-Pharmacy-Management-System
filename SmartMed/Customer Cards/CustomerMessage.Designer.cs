namespace SmartMed.Customer_Cards
{
    partial class CustomerMessage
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
            this.msg_title = new System.Windows.Forms.Label();
            this.read_status = new System.Windows.Forms.Label();
            this.msg_date = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // msg_title
            // 
            this.msg_title.AutoSize = true;
            this.msg_title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.msg_title.Location = new System.Drawing.Point(86, 14);
            this.msg_title.Name = "msg_title";
            this.msg_title.Size = new System.Drawing.Size(100, 20);
            this.msg_title.TabIndex = 3;
            this.msg_title.Text = "Message Title";
            // 
            // read_status
            // 
            this.read_status.AutoSize = true;
            this.read_status.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.read_status.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.read_status.Location = new System.Drawing.Point(-1, -2);
            this.read_status.Name = "read_status";
            this.read_status.Padding = new System.Windows.Forms.Padding(24, 18, 24, 16);
            this.read_status.Size = new System.Drawing.Size(62, 50);
            this.read_status.TabIndex = 2;
            this.read_status.Text = "2";
            // 
            // msg_date
            // 
            this.msg_date.AutoSize = true;
            this.msg_date.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.msg_date.Location = new System.Drawing.Point(375, 14);
            this.msg_date.Name = "msg_date";
            this.msg_date.Size = new System.Drawing.Size(42, 20);
            this.msg_date.TabIndex = 4;
            this.msg_date.Text = "Date";
            this.msg_date.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // CustomerMessage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.msg_date);
            this.Controls.Add(this.msg_title);
            this.Controls.Add(this.read_status);
            this.Name = "CustomerMessage";
            this.Size = new System.Drawing.Size(518, 48);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label msg_title;
        private System.Windows.Forms.Label read_status;
        private System.Windows.Forms.Label msg_date;
    }
}
