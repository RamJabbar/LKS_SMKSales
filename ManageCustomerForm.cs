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
    public partial class ManageCustomerForm : Form
    {

        LKSSMKSALESDataContext db = new LKSSMKSALESDataContext();
        string id = "";
        public ManageCustomerForm()
        {
            InitializeComponent();
        }

        private void ManageCustomerForm_Load(object sender, EventArgs e)
        {
            enablefield(true);
            enablebutton(true);
            showData();
        }

        void enablefield(bool x)
        {
            tbId.Enabled = !x;
            tbName.Enabled = 
            tbHp.Enabled = 
            tbEmail.Enabled = x;
        }

        void enablebutton(bool x)
        {
            btnInsert.Enabled = 
            btnDelete.Enabled =
            btnUpdate.Enabled = !x;
            btnSave.Enabled =
            btnCancel.Enabled = x;
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                id = dgvData.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                var query = db.Customers.FirstOrDefault(x => x.Id == id);
            }
        }

        void showData()
        {
            var query = db.Customers.Where(x => x.Id.Contains(tbId.Text) || x.Name.Contains(tbName.Text) || x.Email.Contains(tbEmail.Text))
            .Select(x => new
            {
                Id = x.Id,
                x.Name,
                x.PhoneNumber,
                x.Email
            }).ToList();

            dgvData.DataSource = query;
        }

        void generateId()
        {
            var query = db.Customers.OrderByDescending(x => x.Id).FirstOrDefault()?.ToString();
            var substring = query != null ? (Convert.ToInt32(query.Substring(5)) + 1) : 1;
            var id = $"M{DateTime.Now.Year}{substring.ToString().PadLeft(5, '0')}";
        }
    }
}
