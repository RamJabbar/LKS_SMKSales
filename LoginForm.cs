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
    public partial class LoginForm : Form
    {
        LKSSMKSALESDataContext db = new LKSSMKSALESDataContext();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var administrator = db.Administrators.FirstOrDefault(x => x.Email == tbEmail.Text || x.Password == tbPass.Text);

            if (administrator == null)
            {
                MessageBox.Show("“Please Try Again, Your Data is not Valid!");
            }
            else
            {
                MainForm main = new MainForm();
                main.Show();
                this.Hide();
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
