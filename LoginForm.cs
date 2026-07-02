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

        public static Administrator administrator1;

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var administrator = db.Administrators.FirstOrDefault(x => x.Email == tbEmail.Text && x.Password == tbPass.Text);

            if (administrator == null)
            {
                MessageBox.Show("Please Try Again, Your Data is not Valid!");
            }
            else
            {
                administrator1 = administrator;
                MainForm main = new MainForm();
                main.Show();
                this.Hide();
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            tbPass.UseSystemPasswordChar = true;
            tbEmail.Text = "ktoner0@topsy.com";
            tbPass.Text = "lO8LLrrnpmY";
        }
    }
}
