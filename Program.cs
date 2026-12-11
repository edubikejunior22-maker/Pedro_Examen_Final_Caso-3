using System;
using System.Windows.Forms;

namespace Pedro_Examen_Final
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmPrestamos());
        }
    }
}