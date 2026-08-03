using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartMed.Admin_Panels
{
    partial class AdminDash
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDash));
            this.heading = new System.Windows.Forms.Label();
            this.notification_btn = new System.Windows.Forms.PictureBox();
            this.top_panel = new System.Windows.Forms.Panel();
            this.refresh_btn = new System.Windows.Forms.PictureBox();
            this.summary_panel = new System.Windows.Forms.Panel();
            this.active_orders_card = new System.Windows.Forms.Panel();
            this.activeOrders_lbl = new System.Windows.Forms.Label();
            this.activeOrders_title = new System.Windows.Forms.Label();
            this.total_stock_card = new System.Windows.Forms.Panel();
            this.totalStock_lbl = new System.Windows.Forms.Label();
            this.totalStock_title = new System.Windows.Forms.Label();
            this.low_stock_card = new System.Windows.Forms.Panel();
            this.lowStock_lbl = new System.Windows.Forms.Label();
            this.lowStock_title = new System.Windows.Forms.Label();
            this.total_sale_card = new System.Windows.Forms.Panel();
            this.totalSales_lbl = new System.Windows.Forms.Label();
            this.totalSales_title = new System.Windows.Forms.Label();
            this.stock_monitoring_panel = new System.Windows.Forms.Panel();
            this.inStock_group = new System.Windows.Forms.GroupBox();
            this.inStock_grid = new System.Windows.Forms.DataGridView();
            this.outOfStock_group = new System.Windows.Forms.GroupBox();
            this.outOfStock_grid = new System.Windows.Forms.DataGridView();
            this.expiring_group = new System.Windows.Forms.GroupBox();
            this.expiring_grid = new System.Windows.Forms.DataGridView();
            this.discounted_group = new System.Windows.Forms.GroupBox();
            this.discounted_grid = new System.Windows.Forms.DataGridView();
            this.recent_orders_panel = new System.Windows.Forms.Panel();
            this.recent_orders_group = new System.Windows.Forms.GroupBox();
            this.exportOrdersBtn = new System.Windows.Forms.Button();
            this.recent_orders_grid = new System.Windows.Forms.DataGridView();
            this.reports_panel = new System.Windows.Forms.Panel();
            this.sales_group = new System.Windows.Forms.GroupBox();
            this.exportSalesBtn = new System.Windows.Forms.Button();
            this.sales_grid = new System.Windows.Forms.DataGridView();
            this.stock_report_group = new System.Windows.Forms.GroupBox();
            this.exportStockBtn = new System.Windows.Forms.Button();
            this.stock_report_grid = new System.Windows.Forms.DataGridView();
            this.main_panel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.notification_btn)).BeginInit();
            this.top_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.refresh_btn)).BeginInit();
            this.summary_panel.SuspendLayout();
            this.active_orders_card.SuspendLayout();
            this.total_stock_card.SuspendLayout();
            this.low_stock_card.SuspendLayout();
            this.total_sale_card.SuspendLayout();
            this.stock_monitoring_panel.SuspendLayout();
            this.inStock_group.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inStock_grid)).BeginInit();
            this.outOfStock_group.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.outOfStock_grid)).BeginInit();
            this.expiring_group.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expiring_grid)).BeginInit();
            this.discounted_group.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.discounted_grid)).BeginInit();
            this.recent_orders_panel.SuspendLayout();
            this.recent_orders_group.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.recent_orders_grid)).BeginInit();
            this.reports_panel.SuspendLayout();
            this.sales_group.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sales_grid)).BeginInit();
            this.stock_report_group.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stock_report_grid)).BeginInit();
            this.main_panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(61)))), ((int)(((byte)(81)))));
            this.heading.Location = new System.Drawing.Point(28, 23);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(147, 32);
            this.heading.TabIndex = 3;
            this.heading.Text = "Dashboard";
            // 
            // notification_btn
            // 
            this.notification_btn.Image = ((System.Drawing.Image)(resources.GetObject("notification_btn.Image")));
            this.notification_btn.Location = new System.Drawing.Point(1176, 15);
            this.notification_btn.Name = "notification_btn";
            this.notification_btn.Size = new System.Drawing.Size(50, 50);
            this.notification_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.notification_btn.TabIndex = 5;
            this.notification_btn.TabStop = false;
            this.notification_btn.Click += new System.EventHandler(this.notification_btn_Click);
            // 
            // top_panel
            // 
            this.top_panel.BackColor = System.Drawing.Color.Transparent;
            this.top_panel.Controls.Add(this.refresh_btn);
            this.top_panel.Controls.Add(this.heading);
            this.top_panel.Controls.Add(this.notification_btn);
            this.top_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.top_panel.Location = new System.Drawing.Point(0, 0);
            this.top_panel.Name = "top_panel";
            this.top_panel.Size = new System.Drawing.Size(1256, 80);
            this.top_panel.TabIndex = 6;
            // 
            // refresh_btn
            // 
            this.refresh_btn.Image = ((System.Drawing.Image)(resources.GetObject("refresh_btn.Image")));
            this.refresh_btn.Location = new System.Drawing.Point(1100, 15);
            this.refresh_btn.Name = "refresh_btn";
            this.refresh_btn.Size = new System.Drawing.Size(50, 50);
            this.refresh_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.refresh_btn.TabIndex = 7;
            this.refresh_btn.TabStop = false;
            this.refresh_btn.Click += new System.EventHandler(this.refresh_btn_Click);
            // 
            // summary_panel
            // 
            this.summary_panel.BackColor = System.Drawing.Color.Transparent;
            this.summary_panel.Controls.Add(this.active_orders_card);
            this.summary_panel.Controls.Add(this.total_stock_card);
            this.summary_panel.Controls.Add(this.low_stock_card);
            this.summary_panel.Controls.Add(this.total_sale_card);
            this.summary_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.summary_panel.Location = new System.Drawing.Point(0, 80);
            this.summary_panel.Name = "summary_panel";
            this.summary_panel.Size = new System.Drawing.Size(1256, 120);
            this.summary_panel.TabIndex = 7;
            // 
            // active_orders_card
            // 
            this.active_orders_card.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.active_orders_card.Controls.Add(this.activeOrders_lbl);
            this.active_orders_card.Controls.Add(this.activeOrders_title);
            this.active_orders_card.Location = new System.Drawing.Point(669, 18);
            this.active_orders_card.Name = "active_orders_card";
            this.active_orders_card.Size = new System.Drawing.Size(240, 70);
            this.active_orders_card.TabIndex = 10;
            // 
            // activeOrders_lbl
            // 
            this.activeOrders_lbl.AutoSize = true;
            this.activeOrders_lbl.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.activeOrders_lbl.ForeColor = System.Drawing.Color.White;
            this.activeOrders_lbl.Location = new System.Drawing.Point(25, 40);
            this.activeOrders_lbl.Name = "activeOrders_lbl";
            this.activeOrders_lbl.Size = new System.Drawing.Size(20, 23);
            this.activeOrders_lbl.TabIndex = 9;
            this.activeOrders_lbl.Text = "0";
            // 
            // activeOrders_title
            // 
            this.activeOrders_title.AutoSize = true;
            this.activeOrders_title.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.activeOrders_title.ForeColor = System.Drawing.Color.White;
            this.activeOrders_title.Location = new System.Drawing.Point(20, 9);
            this.activeOrders_title.Name = "activeOrders_title";
            this.activeOrders_title.Size = new System.Drawing.Size(119, 23);
            this.activeOrders_title.TabIndex = 8;
            this.activeOrders_title.Text = "Active Orders";
            // 
            // total_stock_card
            // 
            this.total_stock_card.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.total_stock_card.Controls.Add(this.totalStock_lbl);
            this.total_stock_card.Controls.Add(this.totalStock_title);
            this.total_stock_card.Location = new System.Drawing.Point(352, 18);
            this.total_stock_card.Name = "total_stock_card";
            this.total_stock_card.Size = new System.Drawing.Size(240, 70);
            this.total_stock_card.TabIndex = 11;
            // 
            // totalStock_lbl
            // 
            this.totalStock_lbl.AutoSize = true;
            this.totalStock_lbl.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalStock_lbl.ForeColor = System.Drawing.Color.White;
            this.totalStock_lbl.Location = new System.Drawing.Point(25, 40);
            this.totalStock_lbl.Name = "totalStock_lbl";
            this.totalStock_lbl.Size = new System.Drawing.Size(20, 23);
            this.totalStock_lbl.TabIndex = 9;
            this.totalStock_lbl.Text = "0";
            // 
            // totalStock_title
            // 
            this.totalStock_title.AutoSize = true;
            this.totalStock_title.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalStock_title.ForeColor = System.Drawing.Color.White;
            this.totalStock_title.Location = new System.Drawing.Point(20, 9);
            this.totalStock_title.Name = "totalStock_title";
            this.totalStock_title.Size = new System.Drawing.Size(99, 23);
            this.totalStock_title.TabIndex = 8;
            this.totalStock_title.Text = "Total Stock";
            // 
            // low_stock_card
            // 
            this.low_stock_card.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.low_stock_card.Controls.Add(this.lowStock_lbl);
            this.low_stock_card.Controls.Add(this.lowStock_title);
            this.low_stock_card.Location = new System.Drawing.Point(986, 18);
            this.low_stock_card.Name = "low_stock_card";
            this.low_stock_card.Size = new System.Drawing.Size(240, 70);
            this.low_stock_card.TabIndex = 10;
            // 
            // lowStock_lbl
            // 
            this.lowStock_lbl.AutoSize = true;
            this.lowStock_lbl.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lowStock_lbl.ForeColor = System.Drawing.Color.White;
            this.lowStock_lbl.Location = new System.Drawing.Point(26, 40);
            this.lowStock_lbl.Name = "lowStock_lbl";
            this.lowStock_lbl.Size = new System.Drawing.Size(20, 23);
            this.lowStock_lbl.TabIndex = 9;
            this.lowStock_lbl.Text = "0";
            // 
            // lowStock_title
            // 
            this.lowStock_title.AutoSize = true;
            this.lowStock_title.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lowStock_title.ForeColor = System.Drawing.Color.White;
            this.lowStock_title.Location = new System.Drawing.Point(21, 9);
            this.lowStock_title.Name = "lowStock_title";
            this.lowStock_title.Size = new System.Drawing.Size(93, 23);
            this.lowStock_title.TabIndex = 8;
            this.lowStock_title.Text = "Low Stock";
            // 
            // total_sale_card
            // 
            this.total_sale_card.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.total_sale_card.Controls.Add(this.totalSales_lbl);
            this.total_sale_card.Controls.Add(this.totalSales_title);
            this.total_sale_card.Location = new System.Drawing.Point(34, 18);
            this.total_sale_card.Name = "total_sale_card";
            this.total_sale_card.Size = new System.Drawing.Size(240, 70);
            this.total_sale_card.TabIndex = 8;
            // 
            // totalSales_lbl
            // 
            this.totalSales_lbl.AutoSize = true;
            this.totalSales_lbl.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalSales_lbl.ForeColor = System.Drawing.Color.White;
            this.totalSales_lbl.Location = new System.Drawing.Point(26, 40);
            this.totalSales_lbl.Name = "totalSales_lbl";
            this.totalSales_lbl.Size = new System.Drawing.Size(45, 23);
            this.totalSales_lbl.TabIndex = 9;
            this.totalSales_lbl.Text = "0.00";
            // 
            // totalSales_title
            // 
            this.totalSales_title.AutoSize = true;
            this.totalSales_title.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalSales_title.ForeColor = System.Drawing.Color.White;
            this.totalSales_title.Location = new System.Drawing.Point(21, 9);
            this.totalSales_title.Name = "totalSales_title";
            this.totalSales_title.Size = new System.Drawing.Size(94, 23);
            this.totalSales_title.TabIndex = 8;
            this.totalSales_title.Text = "Total Sales";
            // 
            // stock_monitoring_panel
            // 
            this.stock_monitoring_panel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.stock_monitoring_panel.Controls.Add(this.inStock_group);
            this.stock_monitoring_panel.Controls.Add(this.outOfStock_group);
            this.stock_monitoring_panel.Controls.Add(this.expiring_group);
            this.stock_monitoring_panel.Controls.Add(this.discounted_group);
            this.stock_monitoring_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.stock_monitoring_panel.Location = new System.Drawing.Point(0, 651);
            this.stock_monitoring_panel.Name = "stock_monitoring_panel";
            this.stock_monitoring_panel.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.stock_monitoring_panel.Size = new System.Drawing.Size(1235, 760);
            this.stock_monitoring_panel.TabIndex = 1;
            // 
            // inStock_group
            // 
            this.inStock_group.Controls.Add(this.inStock_grid);
            this.inStock_group.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.inStock_group.Location = new System.Drawing.Point(20, 39);
            this.inStock_group.Name = "inStock_group";
            this.inStock_group.Size = new System.Drawing.Size(590, 300);
            this.inStock_group.TabIndex = 0;
            this.inStock_group.TabStop = false;
            this.inStock_group.Text = "In Stock";
            // 
            // inStock_grid
            // 
            this.inStock_grid.AllowUserToAddRows = false;
            this.inStock_grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.inStock_grid.BackgroundColor = System.Drawing.Color.White;
            this.inStock_grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.inStock_grid.ColumnHeadersHeight = 29;
            this.inStock_grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inStock_grid.Location = new System.Drawing.Point(3, 26);
            this.inStock_grid.Name = "inStock_grid";
            this.inStock_grid.ReadOnly = true;
            this.inStock_grid.RowHeadersVisible = false;
            this.inStock_grid.RowHeadersWidth = 51;
            this.inStock_grid.Size = new System.Drawing.Size(584, 271);
            this.inStock_grid.TabIndex = 0;
            // 
            // outOfStock_group
            // 
            this.outOfStock_group.Controls.Add(this.outOfStock_grid);
            this.outOfStock_group.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.outOfStock_group.Location = new System.Drawing.Point(630, 39);
            this.outOfStock_group.Name = "outOfStock_group";
            this.outOfStock_group.Size = new System.Drawing.Size(590, 300);
            this.outOfStock_group.TabIndex = 1;
            this.outOfStock_group.TabStop = false;
            this.outOfStock_group.Text = "Out of Stock";
            // 
            // outOfStock_grid
            // 
            this.outOfStock_grid.AllowUserToAddRows = false;
            this.outOfStock_grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.outOfStock_grid.BackgroundColor = System.Drawing.Color.White;
            this.outOfStock_grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.outOfStock_grid.ColumnHeadersHeight = 29;
            this.outOfStock_grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outOfStock_grid.Location = new System.Drawing.Point(3, 26);
            this.outOfStock_grid.Name = "outOfStock_grid";
            this.outOfStock_grid.ReadOnly = true;
            this.outOfStock_grid.RowHeadersVisible = false;
            this.outOfStock_grid.RowHeadersWidth = 51;
            this.outOfStock_grid.Size = new System.Drawing.Size(584, 271);
            this.outOfStock_grid.TabIndex = 0;
            // 
            // expiring_group
            // 
            this.expiring_group.Controls.Add(this.expiring_grid);
            this.expiring_group.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.expiring_group.Location = new System.Drawing.Point(20, 391);
            this.expiring_group.Name = "expiring_group";
            this.expiring_group.Size = new System.Drawing.Size(590, 300);
            this.expiring_group.TabIndex = 2;
            this.expiring_group.TabStop = false;
            this.expiring_group.Text = "Expiring Soon";
            // 
            // expiring_grid
            // 
            this.expiring_grid.AllowUserToAddRows = false;
            this.expiring_grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.expiring_grid.BackgroundColor = System.Drawing.Color.White;
            this.expiring_grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.expiring_grid.ColumnHeadersHeight = 29;
            this.expiring_grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.expiring_grid.Location = new System.Drawing.Point(3, 26);
            this.expiring_grid.Name = "expiring_grid";
            this.expiring_grid.ReadOnly = true;
            this.expiring_grid.RowHeadersVisible = false;
            this.expiring_grid.RowHeadersWidth = 51;
            this.expiring_grid.Size = new System.Drawing.Size(584, 271);
            this.expiring_grid.TabIndex = 0;
            // 
            // discounted_group
            // 
            this.discounted_group.Controls.Add(this.discounted_grid);
            this.discounted_group.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.discounted_group.Location = new System.Drawing.Point(630, 391);
            this.discounted_group.Name = "discounted_group";
            this.discounted_group.Size = new System.Drawing.Size(590, 300);
            this.discounted_group.TabIndex = 3;
            this.discounted_group.TabStop = false;
            this.discounted_group.Text = "Discounted";
            // 
            // discounted_grid
            // 
            this.discounted_grid.AllowUserToAddRows = false;
            this.discounted_grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.discounted_grid.BackgroundColor = System.Drawing.Color.White;
            this.discounted_grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.discounted_grid.ColumnHeadersHeight = 29;
            this.discounted_grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.discounted_grid.Location = new System.Drawing.Point(3, 26);
            this.discounted_grid.Name = "discounted_grid";
            this.discounted_grid.ReadOnly = true;
            this.discounted_grid.RowHeadersVisible = false;
            this.discounted_grid.RowHeadersWidth = 51;
            this.discounted_grid.Size = new System.Drawing.Size(584, 271);
            this.discounted_grid.TabIndex = 0;
            // 
            // recent_orders_panel
            // 
            this.recent_orders_panel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.recent_orders_panel.Controls.Add(this.recent_orders_group);
            this.recent_orders_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.recent_orders_panel.Location = new System.Drawing.Point(0, 351);
            this.recent_orders_panel.Name = "recent_orders_panel";
            this.recent_orders_panel.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.recent_orders_panel.Size = new System.Drawing.Size(1235, 300);
            this.recent_orders_panel.TabIndex = 2;
            // 
            // recent_orders_group
            // 
            this.recent_orders_group.Controls.Add(this.exportOrdersBtn);
            this.recent_orders_group.Controls.Add(this.recent_orders_grid);
            this.recent_orders_group.Dock = System.Windows.Forms.DockStyle.Fill;
            this.recent_orders_group.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.recent_orders_group.Location = new System.Drawing.Point(20, 10);
            this.recent_orders_group.Name = "recent_orders_group";
            this.recent_orders_group.Size = new System.Drawing.Size(1195, 270);
            this.recent_orders_group.TabIndex = 0;
            this.recent_orders_group.TabStop = false;
            this.recent_orders_group.Text = "Orders";
            // 
            // exportOrdersBtn
            // 
            this.exportOrdersBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            this.exportOrdersBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exportOrdersBtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.exportOrdersBtn.ForeColor = System.Drawing.Color.White;
            this.exportOrdersBtn.Location = new System.Drawing.Point(1080, 5);
            this.exportOrdersBtn.Name = "exportOrdersBtn";
            this.exportOrdersBtn.Size = new System.Drawing.Size(100, 30);
            this.exportOrdersBtn.TabIndex = 0;
            this.exportOrdersBtn.Text = "Export";
            this.exportOrdersBtn.UseVisualStyleBackColor = false;
            this.exportOrdersBtn.Click += new System.EventHandler(this.exportOrdersBtn_Click);
            // 
            // recent_orders_grid
            // 
            this.recent_orders_grid.AllowUserToAddRows = false;
            this.recent_orders_grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.recent_orders_grid.BackgroundColor = System.Drawing.Color.White;
            this.recent_orders_grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.recent_orders_grid.ColumnHeadersHeight = 29;
            this.recent_orders_grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.recent_orders_grid.Location = new System.Drawing.Point(3, 26);
            this.recent_orders_grid.Name = "recent_orders_grid";
            this.recent_orders_grid.ReadOnly = true;
            this.recent_orders_grid.RowHeadersVisible = false;
            this.recent_orders_grid.RowHeadersWidth = 51;
            this.recent_orders_grid.Size = new System.Drawing.Size(1189, 241);
            this.recent_orders_grid.TabIndex = 1;
            // 
            // reports_panel
            // 
            this.reports_panel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.reports_panel.Controls.Add(this.sales_group);
            this.reports_panel.Controls.Add(this.stock_report_group);
            this.reports_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.reports_panel.Location = new System.Drawing.Point(0, 0);
            this.reports_panel.Name = "reports_panel";
            this.reports_panel.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.reports_panel.Size = new System.Drawing.Size(1235, 351);
            this.reports_panel.TabIndex = 3;
            // 
            // sales_group
            // 
            this.sales_group.Controls.Add(this.exportSalesBtn);
            this.sales_group.Controls.Add(this.sales_grid);
            this.sales_group.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.sales_group.Location = new System.Drawing.Point(20, 23);
            this.sales_group.Name = "sales_group";
            this.sales_group.Size = new System.Drawing.Size(590, 300);
            this.sales_group.TabIndex = 0;
            this.sales_group.TabStop = false;
            this.sales_group.Text = "Sales Report (Monthly)";
            // 
            // exportSalesBtn
            // 
            this.exportSalesBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            this.exportSalesBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exportSalesBtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.exportSalesBtn.ForeColor = System.Drawing.Color.White;
            this.exportSalesBtn.Location = new System.Drawing.Point(470, -2);
            this.exportSalesBtn.Name = "exportSalesBtn";
            this.exportSalesBtn.Size = new System.Drawing.Size(100, 30);
            this.exportSalesBtn.TabIndex = 0;
            this.exportSalesBtn.Text = "Export";
            this.exportSalesBtn.UseVisualStyleBackColor = false;
            this.exportSalesBtn.Click += new System.EventHandler(this.exportSalesReportBtn_Click);
            // 
            // sales_grid
            // 
            this.sales_grid.AllowUserToAddRows = false;
            this.sales_grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.sales_grid.BackgroundColor = System.Drawing.Color.White;
            this.sales_grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sales_grid.ColumnHeadersHeight = 29;
            this.sales_grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sales_grid.Location = new System.Drawing.Point(3, 26);
            this.sales_grid.Name = "sales_grid";
            this.sales_grid.ReadOnly = true;
            this.sales_grid.RowHeadersVisible = false;
            this.sales_grid.RowHeadersWidth = 51;
            this.sales_grid.Size = new System.Drawing.Size(584, 271);
            this.sales_grid.TabIndex = 1;
            // 
            // stock_report_group
            // 
            this.stock_report_group.Controls.Add(this.exportStockBtn);
            this.stock_report_group.Controls.Add(this.stock_report_grid);
            this.stock_report_group.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.stock_report_group.Location = new System.Drawing.Point(630, 23);
            this.stock_report_group.Name = "stock_report_group";
            this.stock_report_group.Size = new System.Drawing.Size(590, 300);
            this.stock_report_group.TabIndex = 1;
            this.stock_report_group.TabStop = false;
            this.stock_report_group.Text = "Stock Report (By Category)";
            // 
            // exportStockBtn
            // 
            this.exportStockBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(155)))), ((int)(((byte)(145)))));
            this.exportStockBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exportStockBtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.exportStockBtn.ForeColor = System.Drawing.Color.White;
            this.exportStockBtn.Location = new System.Drawing.Point(470, 0);
            this.exportStockBtn.Name = "exportStockBtn";
            this.exportStockBtn.Size = new System.Drawing.Size(100, 30);
            this.exportStockBtn.TabIndex = 0;
            this.exportStockBtn.Text = "Export";
            this.exportStockBtn.UseVisualStyleBackColor = false;
            this.exportStockBtn.Click += new System.EventHandler(this.exportStockReportBtn_Click);
            // 
            // stock_report_grid
            // 
            this.stock_report_grid.AllowUserToAddRows = false;
            this.stock_report_grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.stock_report_grid.BackgroundColor = System.Drawing.Color.White;
            this.stock_report_grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.stock_report_grid.ColumnHeadersHeight = 29;
            this.stock_report_grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stock_report_grid.Location = new System.Drawing.Point(3, 26);
            this.stock_report_grid.Name = "stock_report_grid";
            this.stock_report_grid.ReadOnly = true;
            this.stock_report_grid.RowHeadersVisible = false;
            this.stock_report_grid.RowHeadersWidth = 51;
            this.stock_report_grid.Size = new System.Drawing.Size(584, 271);
            this.stock_report_grid.TabIndex = 1;
            // 
            // main_panel
            // 
            this.main_panel.AutoScroll = true;
            this.main_panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.main_panel.Controls.Add(this.stock_monitoring_panel);
            this.main_panel.Controls.Add(this.recent_orders_panel);
            this.main_panel.Controls.Add(this.reports_panel);
            this.main_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.main_panel.Location = new System.Drawing.Point(0, 200);
            this.main_panel.Name = "main_panel";
            this.main_panel.Size = new System.Drawing.Size(1256, 506);
            this.main_panel.TabIndex = 1;
            // 
            // AdminDash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1256, 706);
            this.Controls.Add(this.main_panel);
            this.Controls.Add(this.summary_panel);
            this.Controls.Add(this.top_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AdminDash";
            this.Text = "AdminDash";
            ((System.ComponentModel.ISupportInitialize)(this.notification_btn)).EndInit();
            this.top_panel.ResumeLayout(false);
            this.top_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.refresh_btn)).EndInit();
            this.summary_panel.ResumeLayout(false);
            this.active_orders_card.ResumeLayout(false);
            this.active_orders_card.PerformLayout();
            this.total_stock_card.ResumeLayout(false);
            this.total_stock_card.PerformLayout();
            this.low_stock_card.ResumeLayout(false);
            this.low_stock_card.PerformLayout();
            this.total_sale_card.ResumeLayout(false);
            this.total_sale_card.PerformLayout();
            this.stock_monitoring_panel.ResumeLayout(false);
            this.inStock_group.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.inStock_grid)).EndInit();
            this.outOfStock_group.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.outOfStock_grid)).EndInit();
            this.expiring_group.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.expiring_grid)).EndInit();
            this.discounted_group.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.discounted_grid)).EndInit();
            this.recent_orders_panel.ResumeLayout(false);
            this.recent_orders_group.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.recent_orders_grid)).EndInit();
            this.reports_panel.ResumeLayout(false);
            this.sales_group.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.sales_grid)).EndInit();
            this.stock_report_group.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.stock_report_grid)).EndInit();
            this.main_panel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Label heading;
        private PictureBox notification_btn;
        private Panel top_panel;
        private Panel summary_panel;
        private Panel total_sale_card;
        private Panel active_orders_card;
        private Label activeOrders_lbl;
        private Label activeOrders_title;
        private Panel total_stock_card;
        private Label totalStock_lbl;
        private Label totalStock_title;
        private Panel low_stock_card;
        private Label lowStock_lbl;
        private Label lowStock_title;
        private Label totalSales_lbl;
        private Label totalSales_title;
        private Panel main_panel;
        private Panel stock_monitoring_panel;
        private GroupBox inStock_group;
        private DataGridView inStock_grid;
        private GroupBox outOfStock_group;
        private DataGridView outOfStock_grid;
        private GroupBox expiring_group;
        private DataGridView expiring_grid;
        private GroupBox discounted_group;
        private DataGridView discounted_grid;
        private Panel recent_orders_panel;
        private GroupBox recent_orders_group;
        private DataGridView recent_orders_grid;
        private Button exportOrdersBtn;
        private Panel reports_panel;
        private GroupBox sales_group;
        private DataGridView sales_grid;
        private Button exportSalesBtn;
        private GroupBox stock_report_group;
        private DataGridView stock_report_grid;
        private Button exportStockBtn;
        private PictureBox refresh_btn;
    }
}