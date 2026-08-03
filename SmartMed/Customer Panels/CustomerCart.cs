using SmartMed.Customer_Cards;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMed.Customer_Panels
{
    public partial class CustomerCart : Form
    {
        private string connectionString;
        private int currentUserId;
        private List<int> selectedCartItems = new List<int>();
        private decimal orderTotal = 0;
        private bool isUpdating = false; // Prevent recursive events
        private bool isClearing = false;

        public CustomerCart()
        {
            InitializeComponent();

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            var cs = ConfigurationManager.ConnectionStrings["DBConnectionString"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
            {
                MessageBox.Show("Missing 'DBConnectionString' in App.config", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Enabled = false;
                return;
            }
            connectionString = cs.ConnectionString;
            currentUserId = SessionManager.CurrentUserId;

            LoadCart();
        }

        #region Load Cart
        private void LoadCart()
        {
            try
            {
                if (isClearing) return;

                int customerId = GetCustomerId();

                if (customerId == 0)
                {
                    MessageBox.Show("Unable to identify your customer account. Please contact support.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string query = @"
                    SELECT 
                        ci.cartitem_id,
                        ci.quantity,
                        p.product_id,
                        p.name AS product_name,
                        p.price AS original_price,
                        CASE 
                            WHEN d.discount_percentage IS NOT NULL AND d.end_date >= GETDATE() 
                            THEN p.price * (1 - d.discount_percentage / 100)
                            ELSE p.price
                        END AS discounted_price,
                        ci.quantity * CASE 
                            WHEN d.discount_percentage IS NOT NULL AND d.end_date >= GETDATE() 
                            THEN p.price * (1 - d.discount_percentage / 100)
                            ELSE p.price
                        END AS total_price
                    FROM CartItem ci
                    INNER JOIN Product p ON ci.product_id = p.product_id
                    INNER JOIN Cart c ON ci.cart_id = c.cart_id
                    LEFT JOIN Discount d ON p.product_id = d.product_id
                    WHERE c.customer_id = @customerId
                    ORDER BY ci.cartitem_id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", customerId);
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Clear the DataGridView properly
                    cart_table.DataSource = null;
                    cart_table.Columns.Clear();
                    cart_table.Rows.Clear();

                    // If there are items, bind them
                    if (dt.Rows.Count > 0)
                    {
                        cart_table.DataSource = dt;
                        FormatCartTableWithItems();
                    }
                    else
                    {
                        // Just show the empty message
                        ShowEmptyCartMessage();
                    }

                    UpdateTotalAmount();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading cart: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatCartTableWithItems()
        {
            if (cart_table.Columns.Count > 0)
            {
                // Hide ID columns
                if (cart_table.Columns["cartitem_id"] != null)
                    cart_table.Columns["cartitem_id"].Visible = false;
                if (cart_table.Columns["product_id"] != null)
                    cart_table.Columns["product_id"].Visible = false;
                if (cart_table.Columns["original_price"] != null)
                    cart_table.Columns["original_price"].Visible = false;
                if (cart_table.Columns["discount_percentage"] != null)
                    cart_table.Columns["discount_percentage"].Visible = false;
                if (cart_table.Columns["end_date"] != null)
                    cart_table.Columns["end_date"].Visible = false;

                // Set headers
                if (cart_table.Columns["product_name"] != null)
                    cart_table.Columns["product_name"].HeaderText = "Product";
                if (cart_table.Columns["quantity"] != null)
                {
                    cart_table.Columns["quantity"].HeaderText = "Quantity";
                    cart_table.Columns["quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    cart_table.Columns["quantity"].ReadOnly = false;
                }
                if (cart_table.Columns["discounted_price"] != null)
                {
                    cart_table.Columns["discounted_price"].HeaderText = "Price";
                    cart_table.Columns["discounted_price"].DefaultCellStyle.Format = "F2";
                }
                if (cart_table.Columns["total_price"] != null)
                {
                    cart_table.Columns["total_price"].HeaderText = "Total";
                    cart_table.Columns["total_price"].DefaultCellStyle.Format = "F2";
                }

                // Remove existing columns if they exist
                if (cart_table.Columns["Remove"] != null)
                    cart_table.Columns.Remove("Remove");
                if (cart_table.Columns["Select"] != null)
                    cart_table.Columns.Remove("Select");

                // Add Select column (Checkbox)
                DataGridViewCheckBoxColumn selectColumn = new DataGridViewCheckBoxColumn();
                selectColumn.Name = "Select";
                selectColumn.HeaderText = "Select";
                selectColumn.Width = 50;
                selectColumn.FalseValue = false;
                selectColumn.TrueValue = true;
                cart_table.Columns.Add(selectColumn);

                // Add Remove button
                DataGridViewButtonColumn removeColumn = new DataGridViewButtonColumn();
                removeColumn.Name = "Remove";
                removeColumn.HeaderText = "Remove";
                removeColumn.Text = "✕";
                removeColumn.UseColumnTextForButtonValue = true;
                removeColumn.Width = 50;
                cart_table.Columns.Add(removeColumn);

                // Add discount indicator column
                if (cart_table.Columns["discount_percentage"] != null && cart_table.Columns["end_date"] != null)
                {
                    foreach (DataGridViewRow row in cart_table.Rows)
                    {
                        if (row.Cells["discount_percentage"].Value != null && row.Cells["end_date"].Value != null)
                        {
                            decimal discount = Convert.ToDecimal(row.Cells["discount_percentage"].Value);
                            DateTime endDate = Convert.ToDateTime(row.Cells["end_date"].Value);

                            if (discount > 0 && endDate >= DateTime.Now)
                            {
                                // Add a visual indicator for discounted items
                                row.Cells["discounted_price"].Style.ForeColor = Color.DarkRed;
                                row.Cells["discounted_price"].Style.Font = new Font(row.Cells["discounted_price"].Style.Font, FontStyle.Bold);
                            }
                        }
                    }
                }

                // Wire up events
                cart_table.CellClick -= cart_table_CellClick;
                cart_table.CellClick += cart_table_CellClick;
                cart_table.CellEndEdit -= cart_table_CellEndEdit;
                cart_table.CellEndEdit += cart_table_CellEndEdit;
                cart_table.CellValueChanged -= cart_table_CellValueChanged;
                cart_table.CellValueChanged += cart_table_CellValueChanged;
                cart_table.CurrentCellDirtyStateChanged -= cart_table_CurrentCellDirtyStateChanged;
                cart_table.CurrentCellDirtyStateChanged += cart_table_CurrentCellDirtyStateChanged;

                if (cart_table.Rows.Count == 0)
                {
                    ShowEmptyCartMessage();
                }
            }
        }

        private void ShowEmptyCartMessage()
        {
            cart_table.Rows.Clear();
            cart_table.Columns.Clear();
            cart_table.Columns.Add("Message", "Message");
            cart_table.Rows.Add("Your cart is empty. Start shopping!");
            cart_table.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
        #endregion

        #region Get Customer ID
        private int GetCustomerId()
        {
            try
            {
                string query = "SELECT customer_id FROM Customer WHERE user_id = @userId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", currentUserId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting customer ID: {ex.Message}");
            }
            return 0;
        }
        #endregion

        #region Handle Checkbox Changes Properly
        private void cart_table_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (cart_table.IsCurrentCellDirty && cart_table.CurrentCell.ColumnIndex == cart_table.Columns["Select"].Index)
            {
                cart_table.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void cart_table_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Only process if it's the Select column and not during update
            if (isUpdating) return;
            if (e.ColumnIndex != cart_table.Columns["Select"].Index || e.RowIndex < 0) return;

            isUpdating = true;

            try
            {
                DataGridViewRow row = cart_table.Rows[e.RowIndex];
                bool isSelected = row.Cells["Select"].Value != null && (bool)row.Cells["Select"].Value;
                int cartItemId = Convert.ToInt32(row.Cells["cartitem_id"].Value);
                int productId = Convert.ToInt32(row.Cells["product_id"].Value);
                string productName = row.Cells["product_name"].Value.ToString();
                int quantity = Convert.ToInt32(row.Cells["quantity"].Value);
                decimal unitPrice = Convert.ToDecimal(row.Cells["discounted_price"].Value);
                decimal totalPrice = unitPrice * quantity;

                if (isSelected)
                {
                    // Add to order panel if not already added
                    if (!selectedCartItems.Contains(cartItemId))
                    {
                        selectedCartItems.Add(cartItemId);
                        AddOrderCard(cartItemId, productId, productName, quantity, totalPrice);
                    }
                }
                else
                {
                    // Remove from order panel
                    selectedCartItems.Remove(cartItemId);
                    RemoveOrderCard(cartItemId);
                }

                UpdateOrderTotal();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CellValueChanged: {ex.Message}");
            }
            finally
            {
                isUpdating = false;
            }
        }
        #endregion

        #region Add/Remove Order Cards
        private void AddOrderCard(int cartItemId, int productId, string productName, int quantity, decimal totalPrice)
        {
            Order orderCard = new Order();
            orderCard.SetOrderData(cartItemId, productId, productName, quantity, totalPrice);
            orderCard.Width = order_product_panel.Width - 20;
            orderCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            order_product_panel.Controls.Add(orderCard);
            RelayoutOrderCards();
        }

        private void RemoveOrderCard(int cartItemId)
        {
            foreach (Control control in order_product_panel.Controls)
            {
                if (control is Order orderCard && orderCard.GetCartItemId() == cartItemId)
                {
                    order_product_panel.Controls.Remove(orderCard);
                    orderCard.Dispose();
                    break;
                }
            }

            RelayoutOrderCards();
        }

        private void RelayoutOrderCards()
        {
            int yPosition = 10;
            foreach (Control control in order_product_panel.Controls)
            {
                if (control is Order)
                {
                    control.Location = new Point(10, yPosition);
                    yPosition += control.Height + 5;
                }
            }
        }
        #endregion

        #region Quantity Update
        private void cart_table_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == cart_table.Columns["quantity"].Index && e.RowIndex >= 0)
            {
                DataGridViewRow row = cart_table.Rows[e.RowIndex];
                int cartItemId = Convert.ToInt32(row.Cells["cartitem_id"].Value);
                string newQuantityText = row.Cells["quantity"].Value?.ToString();

                if (string.IsNullOrEmpty(newQuantityText) || !int.TryParse(newQuantityText, out int newQuantity) || newQuantity <= 0)
                {
                    MessageBox.Show("Please enter a valid quantity (greater than 0).", "Invalid Quantity",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    row.Cells["quantity"].Value = 1;
                    return;
                }

                // Update quantity in database
                UpdateCartItemQuantity(cartItemId, newQuantity);

                // Update total price for this row
                decimal price = Convert.ToDecimal(row.Cells["discounted_price"].Value);
                row.Cells["total_price"].Value = price * newQuantity;

                UpdateTotalAmount();
            }
        }

        private void UpdateCartItemQuantity(int cartItemId, int quantity)
        {
            try
            {
                string query = "UPDATE CartItem SET quantity = @quantity WHERE cartitem_id = @cartItemId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@cartItemId", cartItemId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating quantity: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Remove Item
        private void cart_table_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == cart_table.Columns["Remove"].Index && e.RowIndex >= 0)
            {
                DataGridViewRow row = cart_table.Rows[e.RowIndex];
                int cartItemId = Convert.ToInt32(row.Cells["cartitem_id"].Value);
                string productName = row.Cells["product_name"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Remove '{productName}' from your cart?",
                    "Remove Item",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    RemoveCartItem(cartItemId);
                }
            }
        }

        private void RemoveCartItem(int cartItemId)
        {
            try
            {
                string query = "DELETE FROM CartItem WHERE cartitem_id = @cartItemId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@cartItemId", cartItemId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing item: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Update Order Total
        private void UpdateOrderTotal()
        {
            orderTotal = 0;
            foreach (Control control in order_product_panel.Controls)
            {
                if (control is Order orderCard)
                {
                    orderTotal += orderCard.GetPrice();
                }
            }
            price_lbl.Text = orderTotal.ToString("F2");
        }

        private void clear_btn_Click(object sender, EventArgs e)
        {
            ClearOrderPanelOnly();
        }
        #endregion

        #region Order Button
        private void order_btn_Click(object sender, EventArgs e)
        {
            if (order_product_panel.Controls.Count == 0)
            {
                MessageBox.Show("Please select at least one product to order.", "No Items Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<OrderItemData> orderItems = new List<OrderItemData>();
            List<int> prescriptionProducts = new List<int>();
            List<string> productNames = new List<string>();

            foreach (Control control in order_product_panel.Controls)
            {
                if (control is Order orderCard)
                {
                    int productId = orderCard.GetProductId();
                    string productName = orderCard.ProductLabelText.Split('x')[0].Trim();
                    int quantity = orderCard.GetQuantity();
                    decimal totalPrice = orderCard.GetPrice();
                    bool requiresPrescription = IsPrescriptionRequired(productId);

                    // Get the unit price and discount from the database
                    (decimal unitPrice, decimal discount) = GetProductPriceAndDiscount(productId);

                    orderItems.Add(new OrderItemData
                    {
                        ProductId = productId,
                        ProductName = productName,
                        Quantity = quantity,
                        UnitPrice = unitPrice,
                        DiscountApplied = discount,
                        TotalPrice = totalPrice,
                        PrescriptionRequired = requiresPrescription
                    });

                    if (requiresPrescription)
                    {
                        prescriptionProducts.Add(productId);
                        productNames.Add(productName);
                    }
                }
            }

            if (prescriptionProducts.Count > 0)
            {
                string productList = string.Join(", ", productNames);
                MessageBox.Show(
                    $"The following products require a prescription:\n\n{productList}\n\nYou will be redirected to upload your prescription.",
                    "Prescription Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Open prescription upload card
                PrescriptionUpload prescriptionUpload = new PrescriptionUpload(orderItems);
                prescriptionUpload.Location = new Point(
                    (this.ClientSize.Width - prescriptionUpload.Width) / 2,
                    (this.ClientSize.Height - prescriptionUpload.Height) / 2
                );
                this.Controls.Add(prescriptionUpload);
                prescriptionUpload.BringToFront();
                prescriptionUpload.Visible = true;
                prescriptionUpload.Focus();
            }
            else
            {
                Payment payment = new Payment(orderItems, orderTotal);
                payment.Location = new Point(
                    (this.ClientSize.Width - payment.Width) / 2,
                    (this.ClientSize.Height - payment.Height) / 2
                );
                this.Controls.Add(payment);
                payment.BringToFront();
                payment.Visible = true;
                payment.Focus();
            }
        }

        private bool IsPrescriptionRequired(int productId)
        {
            try
            {
                string query = "SELECT prescription_required FROM Product WHERE product_id = @productId";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", productId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        try
                        {
                            bool boolResult = Convert.ToBoolean(result);
                            return boolResult;
                        }
                        catch
                        {
                            // If Convert fails, try integer parsing
                            if (result is int intVal)
                            {
                                return intVal == 1;
                            }
                            else
                            {
                                string strVal = result.ToString().ToLower();
                                return strVal == "1" || strVal == "true";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking prescription requirement: {ex.Message}");
            }
            return false;
        }

        private (decimal unitPrice, decimal discount) GetProductPriceAndDiscount(int productId)
        {
            try
            {
                string query = @"
            SELECT 
                CASE 
                    WHEN d.discount_percentage IS NOT NULL AND d.end_date >= GETDATE() AND d.start_date <= GETDATE()
                    THEN p.price * (1 - d.discount_percentage / 100)
                    ELSE p.price
                END AS unit_price,
                ISNULL(d.discount_percentage, 0) AS discount_applied
            FROM Product p
            LEFT JOIN Discount d ON p.product_id = d.product_id
            WHERE p.product_id = @productId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", productId);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            decimal unitPrice = Convert.ToDecimal(reader["unit_price"]);
                            decimal discount = Convert.ToDecimal(reader["discount_applied"]);
                            return (unitPrice, discount);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting product price and discount: {ex.Message}");
            }
            return (0, 0);
        }
        #endregion

        #region Update Total Amount
        private void UpdateTotalAmount()
        {
            try
            {
                int customerId = GetCustomerId();

                if (customerId == 0)
                {
                    price_lbl.Text = "0.00";
                    return;
                }

                string query = @"
                    SELECT ISNULL(SUM(
                        ci.quantity * 
                        CASE 
                            WHEN d.discount_percentage IS NOT NULL AND d.end_date >= GETDATE() 
                            THEN p.price * (1 - d.discount_percentage / 100)
                            ELSE p.price
                        END
                    ), 0) AS total
                    FROM CartItem ci
                    INNER JOIN Product p ON ci.product_id = p.product_id
                    INNER JOIN Cart c ON ci.cart_id = c.cart_id
                    LEFT JOIN Discount d ON p.product_id = d.product_id
                    WHERE c.customer_id = @customerId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", customerId);
                    conn.Open();
                    decimal total = Convert.ToDecimal(cmd.ExecuteScalar());
                    price_lbl.Text = total.ToString("F2");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating total: {ex.Message}");
            }
        }
        #endregion

        #region Clear Order Panel
        public void ClearOrderPanelOnly()
        {
            try
            {
                // Only try to uncheck if the Select column exists AND the table has rows
                if (cart_table.Columns.Contains("Select") && cart_table.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row in cart_table.Rows)
                    {
                        if (row.Cells["Select"] != null && row.Cells["Select"].Value != null)
                        {
                            row.Cells["Select"].Value = false;
                        }
                    }
                }

                // Clear UI elements only
                selectedCartItems.Clear();
                order_product_panel.Controls.Clear();
                orderTotal = 0;
                price_lbl.Text = "0.00";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ClearOrderPanelOnly: {ex.Message}");
            }
        }
        #endregion

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (!isUpdating)
            {
                LoadCart();
            }
        }
    }
}