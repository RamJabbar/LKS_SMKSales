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
        public ManageMerchandiseForm()
        {
            InitializeComponent();
        }

        private void ManageMerchandiseForm_Load(object sender, EventArgs e)
        {

        }

        void enablebutton(bool x)
        {
            btnInsert.Enabled =
            btnDelete.Enabled =
            btnUpdate.Enabled = !x;
            btnSave.Enabled =
            btnCancel.Enabled = x;
        }
    }
}
