using Battleships.UI;
using System;
using System.Windows.Forms;

namespace Battleships
{
    static class Program
    {
        // Головна точка входу програми.
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
