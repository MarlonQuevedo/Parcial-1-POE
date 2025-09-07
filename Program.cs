using System;
using System.Windows.Forms;

namespace Parcial_1_POE
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmReservas());
        }
    }
}
