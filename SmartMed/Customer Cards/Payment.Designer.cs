namespace SmartMed.Customer_Cards
{
    partial class Payment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payment));
            this.close_btn = new System.Windows.Forms.PictureBox();
            this.heading = new System.Windows.Forms.Label();
            this.order_summary_lbl = new System.Windows.Forms.Label();
            this.order_summary_heading = new System.Windows.Forms.Label();
            this.total_amount_lbl = new System.Windows.Forms.Label();
            this.total_amount_heading = new System.Windows.Forms.Label();
            this.payment_method_group = new System.Windows.Forms.GroupBox();
            this.cash_radio = new System.Windows.Forms.RadioButton();
            this.card_radio = new System.Windows.Forms.RadioButton();
            this.insurance_radio = new System.Windows.Forms.RadioButton();
            this.card_panel = new System.Windows.Forms.Panel();
            this.card_number_txt = new System.Windows.Forms.TextBox();
            this.card_number_lbl = new System.Windows.Forms.Label();
            this.cvv_txt = new System.Windows.Forms.TextBox();
            this.cvv_lbl = new System.Windows.Forms.Label();
            this.expiry_datepicker = new System.Windows.Forms.DateTimePicker();
            this.expiry_lbl = new System.Windows.Forms.Label();
            this.insurance_panel = new System.Windows.Forms.Panel();
            this.provider_txt = new System.Windows.Forms.TextBox();
            this.provider_lbl = new System.Windows.Forms.Label();
            this.policy_txt = new System.Windows.Forms.TextBox();
            this.policy_lbl = new System.Windows.Forms.Label();
            this.confirm_payment_btn = new System.Windows.Forms.Button();
            this.prescription_warning_lbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).BeginInit();
            this.payment_method_group.SuspendLayout();
            this.card_panel.SuspendLayout();
            this.insurance_panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // close_btn
            // 
            this.close_btn.Image = ((System.Drawing.Image)(resources.GetObject("close_btn.Image")));
            this.close_btn.Location = new System.Drawing.Point(550, 15);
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
            this.heading.Location = new System.Drawing.Point(20, 15);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(123, 32);
            this.heading.TabIndex = 1;
            this.heading.Text = "Payment";
            // 
            // order_summary_lbl
            // 
            this.order_summary_lbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.order_summary_lbl.Location = new System.Drawing.Point(20, 90);
            this.order_summary_lbl.Name = "order_summary_lbl";
            this.order_summary_lbl.Size = new System.Drawing.Size(570, 80);
            this.order_summary_lbl.TabIndex = 3;
            // 
            // order_summary_heading
            // 
            this.order_summary_heading.AutoSize = true;
            this.order_summary_heading.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.order_summary_heading.Location = new System.Drawing.Point(20, 60);
            this.order_summary_heading.Name = "order_summary_heading";
            this.order_summary_heading.Size = new System.Drawing.Size(133, 23);
            this.order_summary_heading.TabIndex = 2;
            this.order_summary_heading.Text = "Order Summary";
            // 
            // total_amount_lbl
            // 
            this.total_amount_lbl.AutoSize = true;
            this.total_amount_lbl.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.total_amount_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.total_amount_lbl.Location = new System.Drawing.Point(140, 176);
            this.total_amount_lbl.Name = "total_amount_lbl";
            this.total_amount_lbl.Size = new System.Drawing.Size(65, 28);
            this.total_amount_lbl.TabIndex = 5;
            this.total_amount_lbl.Text = "00.00";
            // 
            // total_amount_heading
            // 
            this.total_amount_heading.AutoSize = true;
            this.total_amount_heading.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.total_amount_heading.Location = new System.Drawing.Point(20, 180);
            this.total_amount_heading.Name = "total_amount_heading";
            this.total_amount_heading.Size = new System.Drawing.Size(117, 23);
            this.total_amount_heading.TabIndex = 4;
            this.total_amount_heading.Text = "Total Amount:";
            // 
            // payment_method_group
            // 
            this.payment_method_group.Controls.Add(this.cash_radio);
            this.payment_method_group.Controls.Add(this.card_radio);
            this.payment_method_group.Controls.Add(this.insurance_radio);
            this.payment_method_group.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.payment_method_group.Location = new System.Drawing.Point(20, 260);
            this.payment_method_group.Name = "payment_method_group";
            this.payment_method_group.Size = new System.Drawing.Size(570, 50);
            this.payment_method_group.TabIndex = 7;
            this.payment_method_group.TabStop = false;
            this.payment_method_group.Text = "Payment Method";
            // 
            // cash_radio
            // 
            this.cash_radio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cash_radio.Location = new System.Drawing.Point(20, 20);
            this.cash_radio.Name = "cash_radio";
            this.cash_radio.Size = new System.Drawing.Size(70, 24);
            this.cash_radio.TabIndex = 0;
            this.cash_radio.Text = "Cash";
            this.cash_radio.UseVisualStyleBackColor = true;
            // 
            // card_radio
            // 
            this.card_radio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.card_radio.Location = new System.Drawing.Point(100, 20);
            this.card_radio.Name = "card_radio";
            this.card_radio.Size = new System.Drawing.Size(70, 24);
            this.card_radio.TabIndex = 1;
            this.card_radio.Text = "Card";
            this.card_radio.UseVisualStyleBackColor = true;
            // 
            // insurance_radio
            // 
            this.insurance_radio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.insurance_radio.Location = new System.Drawing.Point(180, 20);
            this.insurance_radio.Name = "insurance_radio";
            this.insurance_radio.Size = new System.Drawing.Size(100, 24);
            this.insurance_radio.TabIndex = 2;
            this.insurance_radio.Text = "Insurance";
            this.insurance_radio.UseVisualStyleBackColor = true;
            // 
            // card_panel
            // 
            this.card_panel.Controls.Add(this.card_number_txt);
            this.card_panel.Controls.Add(this.card_number_lbl);
            this.card_panel.Controls.Add(this.cvv_txt);
            this.card_panel.Controls.Add(this.cvv_lbl);
            this.card_panel.Controls.Add(this.expiry_datepicker);
            this.card_panel.Controls.Add(this.expiry_lbl);
            this.card_panel.Location = new System.Drawing.Point(20, 315);
            this.card_panel.Name = "card_panel";
            this.card_panel.Size = new System.Drawing.Size(570, 120);
            this.card_panel.TabIndex = 8;
            this.card_panel.Visible = false;
            // 
            // card_number_txt
            // 
            this.card_number_txt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.card_number_txt.Location = new System.Drawing.Point(0, 35);
            this.card_number_txt.MaxLength = 16;
            this.card_number_txt.Name = "card_number_txt";
            this.card_number_txt.Size = new System.Drawing.Size(250, 27);
            this.card_number_txt.TabIndex = 1;
            // 
            // card_number_lbl
            // 
            this.card_number_lbl.AutoSize = true;
            this.card_number_lbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.card_number_lbl.Location = new System.Drawing.Point(0, 10);
            this.card_number_lbl.Name = "card_number_lbl";
            this.card_number_lbl.Size = new System.Drawing.Size(98, 20);
            this.card_number_lbl.TabIndex = 0;
            this.card_number_lbl.Text = "Card Number";
            // 
            // cvv_txt
            // 
            this.cvv_txt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cvv_txt.Location = new System.Drawing.Point(430, 35);
            this.cvv_txt.MaxLength = 3;
            this.cvv_txt.Name = "cvv_txt";
            this.cvv_txt.Size = new System.Drawing.Size(80, 27);
            this.cvv_txt.TabIndex = 5;
            // 
            // cvv_lbl
            // 
            this.cvv_lbl.AutoSize = true;
            this.cvv_lbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cvv_lbl.Location = new System.Drawing.Point(430, 10);
            this.cvv_lbl.Name = "cvv_lbl";
            this.cvv_lbl.Size = new System.Drawing.Size(36, 20);
            this.cvv_lbl.TabIndex = 4;
            this.cvv_lbl.Text = "CVV";
            // 
            // expiry_datepicker
            // 
            this.expiry_datepicker.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.expiry_datepicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.expiry_datepicker.Location = new System.Drawing.Point(270, 35);
            this.expiry_datepicker.Name = "expiry_datepicker";
            this.expiry_datepicker.Size = new System.Drawing.Size(140, 27);
            this.expiry_datepicker.TabIndex = 3;
            // 
            // expiry_lbl
            // 
            this.expiry_lbl.AutoSize = true;
            this.expiry_lbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.expiry_lbl.Location = new System.Drawing.Point(270, 10);
            this.expiry_lbl.Name = "expiry_lbl";
            this.expiry_lbl.Size = new System.Drawing.Size(49, 20);
            this.expiry_lbl.TabIndex = 2;
            this.expiry_lbl.Text = "Expiry";
            // 
            // insurance_panel
            // 
            this.insurance_panel.Controls.Add(this.provider_txt);
            this.insurance_panel.Controls.Add(this.provider_lbl);
            this.insurance_panel.Controls.Add(this.policy_txt);
            this.insurance_panel.Controls.Add(this.policy_lbl);
            this.insurance_panel.Location = new System.Drawing.Point(20, 315);
            this.insurance_panel.Name = "insurance_panel";
            this.insurance_panel.Size = new System.Drawing.Size(570, 100);
            this.insurance_panel.TabIndex = 9;
            this.insurance_panel.Visible = false;
            // 
            // provider_txt
            // 
            this.provider_txt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.provider_txt.Location = new System.Drawing.Point(0, 35);
            this.provider_txt.Name = "provider_txt";
            this.provider_txt.Size = new System.Drawing.Size(250, 27);
            this.provider_txt.TabIndex = 1;
            // 
            // provider_lbl
            // 
            this.provider_lbl.AutoSize = true;
            this.provider_lbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.provider_lbl.Location = new System.Drawing.Point(0, 10);
            this.provider_lbl.Name = "provider_lbl";
            this.provider_lbl.Size = new System.Drawing.Size(64, 20);
            this.provider_lbl.TabIndex = 0;
            this.provider_lbl.Text = "Provider";
            // 
            // policy_txt
            // 
            this.policy_txt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.policy_txt.Location = new System.Drawing.Point(270, 35);
            this.policy_txt.Name = "policy_txt";
            this.policy_txt.Size = new System.Drawing.Size(200, 27);
            this.policy_txt.TabIndex = 3;
            // 
            // policy_lbl
            // 
            this.policy_lbl.AutoSize = true;
            this.policy_lbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.policy_lbl.Location = new System.Drawing.Point(270, 10);
            this.policy_lbl.Name = "policy_lbl";
            this.policy_lbl.Size = new System.Drawing.Size(105, 20);
            this.policy_lbl.TabIndex = 2;
            this.policy_lbl.Text = "Policy Number";
            // 
            // confirm_payment_btn
            // 
            this.confirm_payment_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.confirm_payment_btn.FlatAppearance.BorderSize = 0;
            this.confirm_payment_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.confirm_payment_btn.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.confirm_payment_btn.ForeColor = System.Drawing.Color.White;
            this.confirm_payment_btn.Location = new System.Drawing.Point(410, 463);
            this.confirm_payment_btn.Name = "confirm_payment_btn";
            this.confirm_payment_btn.Size = new System.Drawing.Size(180, 45);
            this.confirm_payment_btn.TabIndex = 10;
            this.confirm_payment_btn.Text = "Confirm Payment";
            this.confirm_payment_btn.UseVisualStyleBackColor = false;
            this.confirm_payment_btn.Click += new System.EventHandler(this.confirm_payment_btn_Click);
            // 
            // prescription_warning_lbl
            // 
            this.prescription_warning_lbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.prescription_warning_lbl.ForeColor = System.Drawing.Color.OrangeRed;
            this.prescription_warning_lbl.Location = new System.Drawing.Point(20, 215);
            this.prescription_warning_lbl.Name = "prescription_warning_lbl";
            this.prescription_warning_lbl.Size = new System.Drawing.Size(570, 40);
            this.prescription_warning_lbl.TabIndex = 6;
            this.prescription_warning_lbl.Visible = false;
            // 
            // Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.confirm_payment_btn);
            this.Controls.Add(this.insurance_panel);
            this.Controls.Add(this.card_panel);
            this.Controls.Add(this.payment_method_group);
            this.Controls.Add(this.prescription_warning_lbl);
            this.Controls.Add(this.total_amount_lbl);
            this.Controls.Add(this.total_amount_heading);
            this.Controls.Add(this.order_summary_lbl);
            this.Controls.Add(this.order_summary_heading);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.close_btn);
            this.Name = "Payment";
            this.Size = new System.Drawing.Size(610, 530);
            ((System.ComponentModel.ISupportInitialize)(this.close_btn)).EndInit();
            this.payment_method_group.ResumeLayout(false);
            this.card_panel.ResumeLayout(false);
            this.card_panel.PerformLayout();
            this.insurance_panel.ResumeLayout(false);
            this.insurance_panel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.PictureBox close_btn;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Label order_summary_lbl;
        private System.Windows.Forms.Label order_summary_heading;
        private System.Windows.Forms.Label total_amount_lbl;
        private System.Windows.Forms.Label total_amount_heading;
        private System.Windows.Forms.GroupBox payment_method_group;
        private System.Windows.Forms.RadioButton cash_radio;
        private System.Windows.Forms.RadioButton card_radio;
        private System.Windows.Forms.RadioButton insurance_radio;
        private System.Windows.Forms.Panel card_panel;
        private System.Windows.Forms.TextBox card_number_txt;
        private System.Windows.Forms.Label card_number_lbl;
        private System.Windows.Forms.TextBox cvv_txt;
        private System.Windows.Forms.Label cvv_lbl;
        private System.Windows.Forms.DateTimePicker expiry_datepicker;
        private System.Windows.Forms.Label expiry_lbl;
        private System.Windows.Forms.Panel insurance_panel;
        private System.Windows.Forms.TextBox provider_txt;
        private System.Windows.Forms.Label provider_lbl;
        private System.Windows.Forms.TextBox policy_txt;
        private System.Windows.Forms.Label policy_lbl;
        private System.Windows.Forms.Button confirm_payment_btn;
        private System.Windows.Forms.Label prescription_warning_lbl;
    }     
}