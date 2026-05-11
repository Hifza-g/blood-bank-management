using BloodManagement.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BloodManagement
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 fm = new Form1();
            fm.Show();
            this.Hide();

        }

        private void addDonarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Add_New_Item add = new Add_New_Item();
            add.Show();
        }

        private void updateDonarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateDonardetails up = new UpdateDonardetails();
            up.Show();
        }

        private void allDonarDeatilsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllDonarDetail detail = new AllDonarDetail();
            detail.Show();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void locationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void increaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stockincrease add = new stockincrease();
            add.Show();
        }

        private void decreaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stockdecrease add = new stockdecrease();
            add.Show();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stock add = new stock();
            add.Show();

        }

        private void deleteDonarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DeleteDonar add = new DeleteDonar();
            add.Show();
        }
    }
}