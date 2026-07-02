using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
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
            tbId.Enabled =false;
            enablefieldbutton(false);
            showData();
            generateId();
            

        }

        void enablefield(bool x)
        {
      
            tbName.Enabled = 
            tbHp.Enabled = 
            tbEmail.Enabled = !x;
        }

        void enablebutton(bool x)
        {
            btnInsert.Enabled = 
            btnDelete.Enabled =
            btnUpdate.Enabled = x;
            btnSave.Enabled =
            btnCancel.Enabled = !x;
        }

        void clearfield()
        {
            
            tbEmail.Clear();
            tbHp.Clear();
            tbName.Clear();
        
        }

        void enablefieldbutton (bool x)
        {
            enablefield(!x);
            enablebutton(!x);
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        void showData()
        {
            var query = db.Customers.Where(x => x.Name.Contains(tbSearch.Text) || x.Email.Contains(tbSearch.Text) || x.PhoneNumber.Contains(tbSearch.Text)).ToList()
            .Select(x => new
            {
                Id = x.Id,
                x.Name,
                x.Email,
                x.PhoneNumber
            }).ToList();

            dgvData.DataSource = query;
        }

        void generateId()
        {
            var query = db.Customers.OrderByDescending(x => x.Id).FirstOrDefault()?.Id;
            var substring = query != null ? (Convert.ToInt32(query.Substring(5)) + 1):1;
            tbId.Text = $"M{DateTime.Now.Year}{substring.ToString().PadLeft(5, '0')}";
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            id = "";
            enablefieldbutton(true);
            clearfield();
            generateId();
        

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
           if(id == "")
            {
                MessageBox.Show("Selcet data first");
                return;
            }
            enablefieldbutton(true);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (tbEmail.Text == "" || tbHp.Text == "" || tbName.Text == "")
            {
                MessageBox.Show(" All field must be filled ");
                return;
            }

            if(!tbEmail.Text.Contains("@"))
            {
                MessageBox.Show("Email must be valid format");
                return;
            }

            if (!tbHp.Text.StartsWith("+") || !tbHp.Text.Substring(1).All(char.IsDigit))
            {
                MessageBox.Show("Phone number must be start with \"+\" and another with digit");
                return;
            }

            if (id != "")
            {
                var queryupdate = db.Customers.FirstOrDefault(x => x.Id == id);

                if (queryupdate != null) {
                    queryupdate.Id = tbId.Text;
                    queryupdate.Name = tbName.Text;
                    queryupdate.PhoneNumber = tbHp.Text;
                    queryupdate.Email = tbEmail.Text;

                    db.SubmitChanges();
                    MessageBox.Show("Update Data successfully");
                    enablefieldbutton(false);
                    clearfield();
                    generateId();
                    showData();
                    id = "";
                    return;

                }
            }

            var querynew = new Customer();
            querynew.Id = tbId.Text;
            querynew.Name = tbName.Text;
            querynew.Email = tbEmail.Text;
            querynew.PhoneNumber = tbHp.Text;

            db.Customers.InsertOnSubmit(querynew);
            db.SubmitChanges();
            MessageBox.Show("Insert data successfully");
            enablefieldbutton(false);
            generateId();
            clearfield();
            showData();


        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            enablefieldbutton(false);
            clearfield();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(id == "")
            {
                MessageBox.Show("select data first");
                return;
            }
            DialogResult result = MessageBox.Show(
                "are you sure want delete this customer?", "confirmation",
                MessageBoxButtons.YesNo);


            if(result == DialogResult.Yes)
            {
                var query = db.Customers.FirstOrDefault(x => x.Id == id);
                    db.Customers.DeleteOnSubmit(query);
                    db.SubmitChanges();
                MessageBox.Show("data deleted");
                    clearfield();
                    generateId();
                    showData();
                id = "";
                
            }

        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            showData();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = dgvData.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                var query = db.Customers.FirstOrDefault(x => x.Id == id);

                if (query != null)
                {
                    tbId.Text = query.Id;
                    tbEmail.Text = query.Email;
                    tbName.Text = query.Name;
                    tbHp.Text = query.PhoneNumber;
                }

                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;

            }
        }
    }
}
