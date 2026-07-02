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
    public partial class SalesForm1 : Form
    {
        LKSSMKSALESDataContext db = new LKSSMKSALESDataContext();
        string id = "";
        bool isEdit = false;
        public SalesForm1()
        {
            InitializeComponent();
        }

        private void SalesForm1_Load(object sender, EventArgs e)
        {
            showdata();
            tbName.Enabled = tbPrice.Enabled = false;
            enable(false);
        }

        void showdata()
        {
            var query = db.Merchandises.Where(x => x.Id.Contains(tbSearch.Text)|| x.Name.Contains(tbSearch.Text)|| x.Model.Name.Contains(tbSearch.Text)).ToList().
                Select( x => new
                {
                   ID = x.Id,
                   x.Name,
                   model = x.Model.Name,
                   x.Spesification,
                   x.Price
                }).ToList();

            dgvData.DataSource = query;
        }

        void enable(bool x)
        {
            btnAdd.Enabled =
            tbQty.Enabled = x;

        }

        void clearfield() {

            tbName.Clear();
            tbPrice.Clear();
            tbQty.Clear();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = dgvData.Rows[e.RowIndex].Cells["Id"].Value.ToString();

                var query = db.Merchandises.FirstOrDefault(x => x.Id == id);

                if (query != null)
                {
                    tbName.Text = query.Name;
                    tbPrice.Text = query.Price.ToString();

                    if (query.ImagePath == null) return;

                    else
                    {
                        pb.Image = Image.FromFile($@"C:\Users\RAMA\Downloads\Merchandise Picture\Merchandise Picture\{ query.ImagePath}");
                    }
                    enable(true);
                    isEdit = false;
                    btnAdd.Text = "add";
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (id == "")
            {
                MessageBox.Show("select data first");
                return;
            }

            if (tbQty.Text == "")
            {
                MessageBox.Show("qty must be filled");
                return;
            }

            if (tbQty.Text == "0")
            {
                MessageBox.Show("qty  greater than 0");
                return;
            }
            if (!tbQty.Text.All(x => char.IsDigit(x)))
            {
                MessageBox.Show("Field qty must be number");
                return;
            }

            if (isEdit == true)
            {
                foreach (DataGridViewRow row in dgvCart.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == id)
                    {
                        row.Cells[3].Value = tbQty.Text;
                        row.Cells[5].Value = Convert.ToInt32(row.Cells[3].Value) * Convert.ToInt32(row.Cells[4].Value);
                        clearfield();
                        enable(false);
                        counttotal();
                        btnAdd.Text = "Add";
                        isEdit = false;
                        return;
                    }
                }
            }
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == id)
                {
                    row.Cells[3].Value = Convert.ToInt32(row.Cells[3].Value) + Convert.ToInt32(row.Cells[tbQty.Text]);
                    row.Cells[5].Value = Convert.ToInt32(row.Cells[3].Value) * Convert.ToInt32(row.Cells[4].Value);
                    clearfield();
                    enable(false);
                    counttotal();
                    id = "";
                    return;
                }
            }

            var query = db.Merchandises.FirstOrDefault(x => x.Id == id);
            dgvCart.Rows.Add(query.Id, query.Name, query.Model.Name, tbQty.Text, query.Price, (Convert.ToInt32(tbQty.Text) * query.Price), "Remove");
            clearfield();
            enable(false);
            counttotal();
            id = "";
        }

        private void dgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) { 
             id = dgvCart.Rows[e.RowIndex].Cells[0].Value.ToString();
                var query = db.Merchandises.FirstOrDefault(x => x.Id == id);


                if (query != null)
                {
                    tbName.Text = query.Name;
                    tbPrice.Text = query.Price.ToString();

                    if (query.ImagePath == null) return;
                }
                else
                {
                    pb.Image = Image.FromFile($@"C:\Users\RAMA\Downloads\Merchandise Picture\Merchandise Picture\{query.ImagePath}");
                }

                tbQty.Text = dgvCart.Rows[e.RowIndex].Cells[3].Value.ToString();
                enable(true);
                isEdit = true;
                btnAdd.Text = "edit";

            }

            if (e.RowIndex >= 0 && e.ColumnIndex == dgvCart.Columns["btnRemove"].Index)
            {
                dgvCart.Rows.RemoveAt(e.RowIndex);
                enable(false);
                clearfield();
                counttotal();
                id = "";
            }
        }

        public static DataGridView dgv;
        public static int totalprice;

        private void btnBuy_Click(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0 || totalprice == 0)
            {
                MessageBox.Show("data must be minimal 1");
                return;
            }

            dgv = dgvCart;
            new PaymentForm().Show();
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            showdata();
        }

        void counttotal()
        {
            var total = 0 ;
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if(row.Cells[5] != null)
                {
                    total += Convert.ToInt32(row.Cells[5].Value);
                }
            }

            lbltotal.Text = $"Total : {total.ToString("N0").Replace(",", ".")}";
            totalprice = total;

        }

      
    }
}
