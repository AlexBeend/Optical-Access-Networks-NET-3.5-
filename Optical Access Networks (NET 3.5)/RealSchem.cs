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
    public partial class RealSchem : Form
    {
        public RealSchem()
        {
            InitializeComponent();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            RealizeWin realizeWin = new RealizeWin();
            realizeWin.Show();
            this.Close();
           
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
