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
    public partial class HistoryOrderForm : Form
    {
        LKSSMKSALESDataContext db = new LKSSMKSALESDataContext();
        string id;
        public HistoryOrderForm()
        {
            InitializeComponent();
        }

        private void HistoryOrderForm_Load(object sender, EventArgs e)
        {
            showdata();
        }


        void showdata()
        {
            var query = db.salesheaders.Where(x => x.Customer.Name.Contains(tbSearch.Text)|| x.Date.ToString().Contains(tbSearch.Text)|| x.PaymentType.Contains(tbSearch.Text)).ToList()
                .Select(x => new
                {
                    x.Id,
                    customer = x.Customer.Name,
                    x.Date,
                    x.PaymentType
                }).ToList();

            dgvData.DataSource = query;

            dgvData.Columns["id"].Visible = false;
            dgvData.Columns["Date"].HeaderText = "Transaction date";
            dgvData.Columns["PaymentType"].HeaderText = "Payment Type";
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            showdata();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = dgvData.Rows[e.RowIndex].Cells["id"].Value.ToString();
                var query = db.salesheaders.FirstOrDefault(x => x.Id == id);

                if (query != null)
                {
                    lblcust.Text = $"{query.Customer.Name} ({query.Date.ToString("yyyy/MM/dd")})";
                   
                    var total = 0;

                    var querydetail = db.SalesDetails.Where(x => x.SalesHeaderId == query.Id);

                    flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
                    flowLayoutPanel1.AutoScroll = true;
                    flowLayoutPanel1.AutoSize = true;
                    flowLayoutPanel1.Controls.Clear();

                    foreach (var x in querydetail)
                    {
                        total += (x.Qty * x.Price);

                        flowLayoutPanel1.Controls.Add(new UcHistory(x));

                    }
                    lbltotal.Text = $"Total : Rp{total.ToString("N0").Replace(",", ".")}";
                }
            }
        }
    }
}
