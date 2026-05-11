using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BloodManagement.Properties
{
    public partial class UpdateDonardetails : Form
    {
        public UpdateDonardetails()
        {
            InitializeComponent();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtN_TextChanged(object sender, EventArgs e)
        {
            if (txtDID.Text == "")
            {
                txtN.Clear();
                txtFN.Clear();
                txtMN.Clear();
                txtDOB.ResetText();
                txtno.Clear();
                txtG.ResetText();
                txtM.Clear();
                txtBG.ResetText();
                txtC.Clear();
                txtA.Clear();
            }
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            txtDID.Clear();

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            
        }
    }
}
