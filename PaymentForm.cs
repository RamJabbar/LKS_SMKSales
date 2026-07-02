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
    public partial class PaymentForm : Form
    {
        LKSSMKSALESDataContext db = new LKSSMKSALESDataContext();
        

        public PaymentForm()
        {
            InitializeComponent();
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            lblTotal.Text = SalesForm1.totalprice.ToString("N0").Replace(",", ".");
            btnPay.Enabled = false;
            tbCardNum.Enabled = false;
            lblId.Text = generateId();
            
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if(tbCustId.Text== "")
            {
                MessageBox.Show("field customer id must be filled");
                return;
            }
            
            var query = db.Customers.FirstOrDefault(x => x.Id == tbCustId.Text);

            if (query == null)
            {
                MessageBox.Show("Customer not found");
                return;
            }

            btnPay.Enabled = true;
        }

        string generateId()
        {
            var query = db.salesheaders.OrderByDescending(x => x.Id).FirstOrDefault()?.Id;
            var substring = query != null ? (Convert.ToInt32(query.Substring(6))+1):1;
            var id = $"{DateTime.Now.Year}{DateTime.Now.Month}{substring.ToString().PadLeft(5, '0')}";
            return id;
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            var querycheck = db.Customers.FirstOrDefault(x => x.Id == tbCustId.Text);

            if (querycheck == null)
            {
                MessageBox.Show("customer not found");
                return;
            }

            if (!rbcard.Checked && !rbcash.Checked)
            {
                MessageBox.Show("Paytment type must be select");
                return;
            }

            if (rbcard.Checked && (tbCardNum.Text == ""||tbCardNum.Text.Length != 16))
            {
                MessageBox.Show(" Card Number field must be filled and number length must be 16 digit long");
                return;
            }

            var queryHeader = new salesheader();
            queryHeader.Id = generateId();
            queryHeader.AdministratorId = LoginForm.administrator1.Id;
            queryHeader.CustomerId = tbCustId.Text;
            queryHeader.Date = DateTime.Now;

            if (rbcard.Checked)
            {
                queryHeader.CardNumber = tbCardNum.Text;
                queryHeader.PaymentType = rbcard.Text;
            }
            else
            {
                queryHeader.PaymentType = rbcash.Text;
            }

            db.salesheaders.InsertOnSubmit(queryHeader);
            db.SubmitChanges();

            foreach(DataGridViewRow row in SalesForm1.dgv.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    var querydetail = new SalesDetail();
                    querydetail.SalesHeaderId = queryHeader.Id;
                    querydetail.MerchandiseId = row.Cells[0].Value.ToString();
                    querydetail.Qty = Convert.ToInt32(row.Cells[3].Value);
                    querydetail.Price = Convert.ToInt32(row.Cells[4].Value);

                    db.SalesDetails.InsertOnSubmit(querydetail);
                    db.SubmitChanges();

                    var queryMerchandise = db.Merchandises.FirstOrDefault(x => x.Id == row.Cells[0].Value);

                    if(queryMerchandise != null)
                    {
                        queryMerchandise.Stock -= Convert.ToInt32(row.Cells[3].Value);
                        db.SubmitChanges();
                    }
                }
            }
            db.SubmitChanges();
            MessageBox.Show("Payment success!!!!!!!!!");
            Hide();

        }

        private void rbcard_CheckedChanged(object sender, EventArgs e)
        {
            if (rbcard.Checked)
            {
                tbCardNum.Enabled = true;
            }
            else
            {
                tbCardNum.Enabled = false;
            }
        }

        private void lblId_Click(object sender, EventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {
                
        }
    }
}
