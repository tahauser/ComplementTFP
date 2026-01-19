using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using Handlers;

namespace CGTSIM
{
    public interface ICommon
    {
        void RibbonButton_Click(object sender, EventArgs e);
        void ExtraButton_Click(object sender, EventArgs e);
    }

    static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
#if !DEBUG
            // On associe les méthodes pour la gestion des erreurs
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            Application.ThreadException += Application_ThreadException;
#endif
            // Détermine la source de données (logique existante)
            Connection.ConnectDataSource.GetDefaultDataSource();

            short profil = Connection.ConnectApplication.IsValidUser();

            if (profil != 0)
            {
                // Force la culture pour stabiliser les champs date (jj/mm) après migration
                var culture = new CultureInfo("fr-CA");
                CultureInfo.DefaultThreadCurrentCulture = culture;
                CultureInfo.DefaultThreadCurrentUICulture = culture;
                Thread.CurrentThread.CurrentCulture = culture;
                Thread.CurrentThread.CurrentUICulture = culture;

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new FormMain(profil));
            }

            // On retire les méthodes pour la gestion des erreurs
            AppDomain.CurrentDomain.UnhandledException -= CurrentDomain_UnhandledException;
            Application.ThreadException -= Application_ThreadException;
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;

            GrabException.ShowExceptionMessage(ex, System.IO.Path.GetTempPath());
            Application.Exit();
        }

        static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            Exception ex = e.Exception;

            GrabException.ShowExceptionMessage(ex, System.IO.Path.GetTempPath());
            Application.Exit();
        }
    }
}
