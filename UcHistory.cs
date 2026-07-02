using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_SMKSales
{
    public partial class UcHistory : UserControl
    {
        public UcHistory(SalesDetail salesDetail)
        {
            InitializeComponent();
            lblname.Text = salesDetail.Merchandise.Name;
            lblqty.Text = $"Quantity: {salesDetail.Qty}";

            if (salesDetail.Merchandise.ImagePath == null) return;
            else
            {
                pbPhoto.Image = Image.FromFile($@"C:\Users\RAMA\Downloads\Merchandise Picture\Merchandise Picture/{salesDetail.Merchandise.ImagePath}");
            }
        }
    }
}
