using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMed.Cards
{
    public partial class Product : UserControl
    {
        private int productId;

        public Product()
        {
            InitializeComponent();
        }

        public void SetProductData(string name, decimal price, byte[] imageData, string details, int productId, decimal discountPercentage = 0)
        {
            this.productId = productId;
            product_name_lbl.Text = name;

            // Calculate discount price if discount exists
            if (discountPercentage > 0)
            {
                decimal discountedPrice = price - (price * (discountPercentage / 100));
                price_lbl.Text = discountedPrice.ToString("F2");
                price_lbl.ForeColor = System.Drawing.Color.FromArgb(34, 155, 145);

                // Show discount badge
                discount_badge.Visible = true;
                discount_badge.Text = $"-{discountPercentage}%";
            }
            else
            {
                price_lbl.Text = price.ToString("F2");
                price_lbl.ForeColor = System.Drawing.Color.FromArgb(35, 105, 110);
                discount_badge.Visible = false;
            }

            // Load image
            if (imageData != null && imageData.Length > 0)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(imageData))
                    {
                        product_image.Image = Image.FromStream(ms);
                        product_image.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
                catch
                {
                    // Set default image if loading fails
                    product_image.Image = null;
                    product_image.BackColor = Color.LightGray;
                }
            }
            else
            {
                // No image available
                product_image.Image = null;
                product_image.BackColor = Color.LightGray;
            }

            this.Tag = new { ProductId = productId, Name = name, Price = price, Details = details };
        }

        public int GetProductId()
        {
            return productId;
        }
    }
}