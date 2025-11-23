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
    public partial class AllowWin : Form
    {
        public event Action<bool> OnCorrectAllow;

        public AllowWin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OnCorrectAllow?.Invoke(true);
            this.Close();
        }
    }
}
