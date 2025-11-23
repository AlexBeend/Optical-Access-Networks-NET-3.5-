using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Optical_Access_Networks__NET_3._5_
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GlobalWin());
        }
    }
}
