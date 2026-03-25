using System;
using System.Windows.Forms;

namespace GreenLife
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new GreenLife.UI.LoginForm());
        }
    }
}