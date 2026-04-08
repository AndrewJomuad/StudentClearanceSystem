using System;
using System.Windows.Forms;

namespace StudentClearanceSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Start with the Login Form
            Application.Run(new LoginForm());
        }
    }
}
