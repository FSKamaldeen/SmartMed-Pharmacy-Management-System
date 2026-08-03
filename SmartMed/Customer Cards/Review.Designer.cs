namespace SmartMed.Customer_Cards
{
    partial class Review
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
            this.rating_lbl = new System.Windows.Forms.Label();
            this.comment_textbox = new System.Windows.Forms.TextBox();
            this.date_lbl = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // rating_lbl
            // 
            this.rating_lbl.AutoSize = true;
            this.rating_lbl.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rating_lbl.ForeColor = System.Drawing.Color.Gold;
            this.rating_lbl.Location = new System.Drawing.Point(13, 11);
            this.rating_lbl.Name = "rating_lbl";
            this.rating_lbl.Size = new System.Drawing.Size(110, 23);
            this.rating_lbl.TabIndex = 0;
            this.rating_lbl.Text = " ★ ★ ★ ★ ★";
            // 
            // comment_textbox
            // 
            this.comment_textbox.BackColor = System.Drawing.Color.White;
            this.comment_textbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.comment_textbox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comment_textbox.Location = new System.Drawing.Point(17, 37);
            this.comment_textbox.Multiline = true;
            this.comment_textbox.Name = "comment_textbox";
            this.comment_textbox.Size = new System.Drawing.Size(400, 20);
            this.comment_textbox.TabIndex = 1;
            // 
            // date_lbl
            // 
            this.date_lbl.AutoSize = true;
            this.date_lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.date_lbl.ForeColor = System.Drawing.Color.Black;
            this.date_lbl.Location = new System.Drawing.Point(347, 11);
            this.date_lbl.Name = "date_lbl";
            this.date_lbl.Size = new System.Drawing.Size(39, 20);
            this.date_lbl.TabIndex = 2;
            this.date_lbl.Text = "date";
            this.date_lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Review
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.date_lbl);
            this.Controls.Add(this.comment_textbox);
            this.Controls.Add(this.rating_lbl);
            this.Name = "Review";
            this.Size = new System.Drawing.Size(450, 70);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label rating_lbl;
        private System.Windows.Forms.TextBox comment_textbox;
        private System.Windows.Forms.Label date_lbl;
    }
}
