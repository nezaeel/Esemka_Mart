using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EsemkaMart
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void memberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MemberForm frmmember = new MemberForm();
            frmmember.Show();
            this.Hide();
        }

        private void promoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManagePromo frmpromo = new ManagePromo();
            frmpromo.Show();
            this.Hide();
        }
    }
}
