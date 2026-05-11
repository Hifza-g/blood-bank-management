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
    public partial class Add_New_Item : Form
    {
        public Add_New_Item()
        {
            InitializeComponent();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtG_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnreset_Click(object sender, EventArgs e)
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

        private void btnsave_Click(object sender, EventArgs e)
        {
            if ( txtN.Text!="" && txtFN.Text!="" && txtMN.Text!=""  && txtM.Text!="" && txtA.Text!="" && txtC.Text!="")
            {
                string dname = txtN.Text;
                string fname = txtFN.Text;
                string mname = txtMN.Text;
                string adress = txtA.Text;
                string city = txtC.Text;
                string bg = txtBG.Text;
                string mail = txtM.Text;
                string g = txtG.Text;
                string mn = txtno.Text;
                string dob = txtDOB.Text;
            }
            else
            {
                MessageBox.Show("enter all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
