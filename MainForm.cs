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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            IsMdiContainer = true;
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();

            this.Hide();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
           Close();
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new ManageCustomerForm();
            f.Show();
            f.MdiParent = this;
        }

        private void modelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new ManageModelForm();
            f.Show();
            f.MdiParent = this;
        }

        private void merchandiseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new ManageMerchandiseForm();
            f.Show();
            f.MdiParent = this;
        }

        private void historyOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new HistoryOrderForm();
            f.Show();
            f.MdiParent = this;
        }

        private void salesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new SalesForm1();
            f.Show();
            f.MdiParent = this;
        }
    }
}
