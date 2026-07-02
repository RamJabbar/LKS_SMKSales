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
    public partial class ManageModelForm : Form
    {

        LKSSMKSALESDataContext db = new LKSSMKSALESDataContext();
            int id = -1;
        public ManageModelForm()
        {
            InitializeComponent();
        }

        private void ManageModelForm_Load(object sender, EventArgs e)
        {
            tbID.Enabled = false;
            enablefieldbutton(false);
            generateid();
            showdata();

        }

        void enablebutton(bool x)
        {
            btnInsert.Enabled =
            btnDelete.Enabled =
            btnUpdate.Enabled = x;
            btnSave.Enabled =
            btnCancel.Enabled = !x;
        }

        void enablefield(bool x)
        {
        
            tbName.Enabled = !x;
        }

        void clearfield()
        { 
            tbName.Clear();

        }

        void enablefieldbutton(bool x)
        {
            enablefield(!x);
            enablebutton(!x);
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           

        }

        void showdata()
        {
            var query = db.Models.Where(x => x.Name.Contains(tbSearch.Text)).ToList()
                .Select(x => new
                {
                    Id =x.Id,
                    x.Name
                }).ToList();

            dgvData.DataSource = query;

        }

   

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            showdata();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            id = -1;
            enablefieldbutton(true);
            clearfield();
            generateid();
        }

        void generateid()
        {
            var query = db.Models.OrderByDescending(x => x.Id).FirstOrDefault()?.Id;
            tbID.Text = (Convert.ToInt32(query) + 1).ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (id == -1)
            {
                MessageBox.Show("Select data first");
                return;
            }
            enablefieldbutton(true);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if(id == -1)
            {
                MessageBox.Show("delete data successfully");
            }
            DialogResult result = MessageBox.Show(
                "are you sure want delete this model?",
                "confirm to delete",
                MessageBoxButtons.YesNo
              );

            if (result == DialogResult.Yes) {
                var query = db.Models.FirstOrDefault(x => x.Id == id);

              
                    db.Models.DeleteOnSubmit(query);
                    db.SubmitChanges();
                    enablebutton(true);
                    enablefield(true);

                    btnDelete.Enabled = false;
                

            
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(tbName.Text == "")
            {
                MessageBox.Show("All field must be filled");
                return;
            }

            if (id != -1) { 
                var queryupdate = db.Models.FirstOrDefault(x => x.Id == id);

                if (queryupdate != null)
                {
                    queryupdate.Name = tbName.Text;

                    db.SubmitChanges();
                    MessageBox.Show("Update data successfully");
                    enablefieldbutton(false);
                    clearfield();
                    generateid();
                    showdata();
                    id = -1;
                    return;
                }

            }
            var querynew = new Model();
            querynew.Name = tbName.Text;


            db.Models.InsertOnSubmit(querynew);
            db.SubmitChanges();
            MessageBox.Show("Insert data successfully");
            enablefieldbutton(false);
            clearfield();
            generateid();
            showdata();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            enablefieldbutton(false);
            clearfield();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(dgvData.Rows[e.RowIndex].Cells["id"].Value);
                var query = db.Models.FirstOrDefault(x => x.Id == id);

                if (query != null)
                {
                    tbID.Text = query.Id.ToString();
                    tbName.Text = query.Name;
                }
            }
          
        }
    }
}
