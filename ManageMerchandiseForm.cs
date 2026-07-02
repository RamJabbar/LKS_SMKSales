using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LKS_SMKSales
{
    public partial class ManageMerchandiseForm : Form
    {

        LKSSMKSALESDataContext db = new LKSSMKSALESDataContext();
        string id = "";
        public ManageMerchandiseForm()
        {
            InitializeComponent();
        }

        private void ManageMerchandiseForm_Load(object sender, EventArgs e)
        {
            tbId.Enabled = false;
            tbPhoto.Enabled = false;
            enablefieldbutton(false);
            datacbo();
            showdata();
            generateId();
            nudPrice.Minimum = 0;
            nudPrice.Maximum = 99999;
            nudStock.Minimum = 0;
            nudStock.Maximum = 99999;
            
        }

        void enablefield(bool x)
        {
            tbName.Enabled =
            tbSpesification.Enabled =
            nudPrice.Enabled =
            nudStock.Enabled = 
            cboModel.Enabled = !x;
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
           
            tbName.Clear();
            tbSpesification.Clear();
            tbName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
            pb.Image = null;

        }

        void enablefieldbutton(bool x)
        {
            enablefield(!x);
            enablebutton(!x);
        }

        void showdata()
        {
            var query = db.Merchandises.Where(x => x.Id.Contains(tbSearch.Text) || x.Model.Name.Contains(tbSearch.Text)|| x.Name.Contains(tbSearch.Text)).ToList().
                Select(x => new
                {
                    id = x.Id,
                    x.Name,
                    model = x.Model.Name,
                    x.Spesification,
                    x.Price
                }).ToList();

            dgvData.DataSource = query;
         
        }

        void generateId()
        {
            var query = db.Merchandises.OrderByDescending(x => x.Id).FirstOrDefault()?.Id;
            var substring = query != null ? Convert.ToInt32(query.Substring(2)) +1: 1;
            tbId.Text = $"PR{substring.ToString().PadLeft(4, '0')}";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (id == "")
            {
                MessageBox.Show("Select data first");
                return;
            }
            enablefieldbutton(true);

        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (id == "")
            {
                MessageBox.Show("Select data first");
                return;
            }
            
            DialogResult result = MessageBox.Show("Are u sure want dealte this data?", "confirmation",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes) { 
                 var query = db.Merchandises.FirstOrDefault(x => x.Id == id);
                
                    db.Merchandises.DeleteOnSubmit(query);
                    db.SubmitChanges();
                MessageBox.Show("delete data successfully");
                    clearfield();
                    generateId();
                    showdata();
                    id = "";

                }
            
            }
    
        void datacbo()
        {
            cboModel.DataSource = db.Models.ToList();
            cboModel.DisplayMember = "Name";
            cboModel.ValueMember = "Id";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (tbId.Text == "" || tbName.Text == "" || tbSpesification.Text == "" || cboModel.Text == "")
            {
                MessageBox.Show("All field must be filled.");
                return;
            }

            if(nudPrice.Value <= 0)
            {
                MessageBox.Show("Price must be greater than 0.");
                return;
            }

            if (nudStock.Value <= -1) {
                MessageBox.Show("Stock must be greater than -1");
                return;
            }

            if(id != "")
            {
                var queryupdate = db.Merchandises.FirstOrDefault(x => x.Id == id);
                queryupdate.Id = tbId.Text;
                queryupdate.Name = tbName.Text;
                queryupdate.Spesification = tbSpesification.Text;
                queryupdate.ModelId = Convert.ToInt32(cboModel.SelectedValue);
                queryupdate.Price = Convert.ToInt32(nudPrice.Value);
                queryupdate.Stock = Convert.ToInt32(nudStock.Value);


                db.SubmitChanges();
                MessageBox.Show("update data successfully");
                enablefieldbutton(false);
                clearfield();
                generateId();
                showdata();
                id = "";
                return;
            }

            var querynew = new Merchandise();
            querynew.Id = tbId.Text; 
            querynew.Name = tbName.Text;
            querynew.Spesification = tbSpesification.Text;
            querynew.ModelId = Convert.ToInt32(cboModel.SelectedValue);
            querynew.Price = Convert.ToInt32(nudPrice.Value);
            querynew.Stock = Convert.ToInt32(nudStock.Value);

            db.Merchandises.InsertOnSubmit(querynew);
            db.SubmitChanges();
            MessageBox.Show("Insert data successfully");
            clearfield();
            enablefieldbutton(false);
            generateId();
            showdata();
            datacbo();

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
                id = dgvData.Rows[e.RowIndex].Cells["id"].Value.ToString();
                var query = db.Merchandises.FirstOrDefault(x => x.Id == id);

                if (query != null)
                {
                    tbId.Text = query.Id;
                    tbName.Text = query.Name;
                    tbSpesification.Text = query.Spesification;
                    cboModel.SelectedValue = query.ModelId;
                    nudPrice.Value = query.Price;
                    nudStock.Value = query.Stock;
                    cboModel.Text = query.Model.Name;
                    tbPhoto.Text = query.ImagePath;

                    if (query.ImagePath == null) return;

                    else
                    {
                        pb.Image = Image.FromFile($@"C:\Users\RAMA\Downloads\Merchandise Picture\Merchandise Picture/{query.ImagePath}");
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog();

            if (dialog.ShowDialog() == DialogResult.OK) 
            { 
             tbPhoto.Text = dialog.FileName;
             pb.Image = Image.FromFile(dialog.FileName);
            }
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            showdata();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            enablefieldbutton(true);
            clearfield();
            generateId();
            id = "";

        }
    }
}    
