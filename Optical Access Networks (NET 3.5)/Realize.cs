using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Optical_Access_Networks__NET_3._5_
{
    public partial class RealizeWin : Form
    {
        

        public RealizeWin()
        {
            InitializeComponent();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_continue_Click(object sender, EventArgs e)
        {
            RealSchem realSchem = new RealSchem();
            realSchem.Show();
            this.Close();
            
        }

    }
}
