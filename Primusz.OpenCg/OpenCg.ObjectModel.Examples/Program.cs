using System;
using System.Windows.Forms;

namespace OpenCg.ObjectModel.Examples
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            System.IO.Directory.SetCurrentDirectory(AppContext.BaseDirectory);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
