namespace SmartMed.Cards
{
    partial class Notification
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Notification));
            this.notification_title = new System.Windows.Forms.Label();
            this.notification_time = new System.Windows.Forms.Label();
            this.mark_as_read_btn = new System.Windows.Forms.PictureBox();
            this.notification_msg = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.mark_as_read_btn)).BeginInit();
            this.SuspendLayout();
            // 
            // notification_title
            // 
            this.notification_title.AutoSize = true;
            this.notification_title.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notification_title.ForeColor = System.Drawing.Color.Black;
            this.notification_title.Location = new System.Drawing.Point(19, 20);
            this.notification_title.Name = "notification_title";
            this.notification_title.Size = new System.Drawing.Size(0, 17);
            this.notification_title.TabIndex = 0;
            // 
            // notification_time
            // 
            this.notification_time.AutoSize = true;
            this.notification_time.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notification_time.ForeColor = System.Drawing.Color.Black;
            this.notification_time.Location = new System.Drawing.Point(368, 20);
            this.notification_time.Name = "notification_time";
            this.notification_time.Size = new System.Drawing.Size(0, 17);
            this.notification_time.TabIndex = 3;
            // 
            // mark_as_read_btn
            // 
            this.mark_as_read_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.mark_as_read_btn.Image = ((System.Drawing.Image)(resources.GetObject("mark_as_read_btn.Image")));
            this.mark_as_read_btn.Location = new System.Drawing.Point(466, 55);
            this.mark_as_read_btn.Name = "mark_as_read_btn";
            this.mark_as_read_btn.Size = new System.Drawing.Size(30, 30);
            this.mark_as_read_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.mark_as_read_btn.TabIndex = 4;
            this.mark_as_read_btn.TabStop = false;
            this.mark_as_read_btn.Click += new System.EventHandler(this.mark_as_read_btn_Click);
            // 
            // notification_msg
            // 
            this.notification_msg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(231)))), ((int)(((byte)(227)))));
            this.notification_msg.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.notification_msg.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notification_msg.ForeColor = System.Drawing.Color.Black;
            this.notification_msg.Location = new System.Drawing.Point(22, 55);
            this.notification_msg.Multiline = true;
            this.notification_msg.Name = "notification_msg";
            this.notification_msg.Size = new System.Drawing.Size(420, 30);
            this.notification_msg.TabIndex = 5;
            // 
            // Notification
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(231)))), ((int)(((byte)(227)))));
            this.Controls.Add(this.notification_msg);
            this.Controls.Add(this.mark_as_read_btn);
            this.Controls.Add(this.notification_time);
            this.Controls.Add(this.notification_title);
            this.Name = "Notification";
            this.Size = new System.Drawing.Size(520, 100);
            ((System.ComponentModel.ISupportInitialize)(this.mark_as_read_btn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label notification_title;
        private System.Windows.Forms.Label notification_time;
        private System.Windows.Forms.PictureBox mark_as_read_btn;
        private System.Windows.Forms.TextBox notification_msg;
    }
}
