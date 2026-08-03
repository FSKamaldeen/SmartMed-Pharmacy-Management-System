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
    public partial class Review : UserControl
    {
        public Review()
        {
            InitializeComponent();
        }

        public void SetReviewData(string customerName, int rating, string comment, DateTime createdAt)
        {
            // Set rating stars
            string stars = "";
            for (int i = 0; i < 5; i++)
            {
                stars += i < rating ? "★" : "☆";
            }
            rating_lbl.Text = stars;

            rating_lbl.ForeColor = System.Drawing.Color.Gold;
            comment_textbox.Text = comment;
            comment_textbox.ReadOnly = true;
            comment_textbox.BackColor = System.Drawing.Color.White;
            date_lbl.Text = createdAt.ToString("dd/MM/yyyy");
        }
    }
}
