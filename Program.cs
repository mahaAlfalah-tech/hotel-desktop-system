using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Warm up database connection & migrations in background so LoginForm opens immediately
            System.Threading.Tasks.Task.Run(() =>
            {
                try { DatabaseHelper.WarmUp(); } catch { }
            });
            
            Application.Run(new LoginForm());

        }
    }
}
