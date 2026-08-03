using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMed.Customer_Cards
{
    public partial class Order : UserControl
    {
        private int cartItemId;
        private int productId;
        private int quantity;
        private decimal price;

        public Order()
        {
            InitializeComponent();
        }

        public void SetOrderData(int cartItemId, int productId, string productName, int quantity, decimal price)
        {
            this.cartItemId = cartItemId;
            this.productId = productId;
            this.quantity = quantity;
            this.price = price;

            product_lbl.Text = $"{productName} x {quantity}";
            price_lbl.Text = price.ToString("F2");
        }

        public int GetCartItemId()
        {
            return cartItemId;
        }

        public int GetProductId()
        {
            return productId;
        }

        public int GetQuantity()
        {
            return quantity;
        }

        public decimal GetPrice()
        {
            return price;
        }

        public string ProductLabelText
        {
            get { return product_lbl.Text; }
        }

        private void close_btn_Click(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }
    }
}
