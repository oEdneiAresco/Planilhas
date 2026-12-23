using Aldeia.Mercosul.Planilhas.UI;
using QuestPDF.Infrastructure;
using System;
using System.Windows.Forms;

namespace Aldeia.Mercosul.Planilhas
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new frmHome());
        }
    }
}
