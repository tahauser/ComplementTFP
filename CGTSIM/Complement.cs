using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CGTSIM;

namespace Complement
{
    public class Utilitaire
    {
        public static void AskIntExt(Form main)
        {
            decimal intExt = 0;

            // On affiche un formulaire pour choisir l'intervenant externe
            FormPrompt formPrompt = new FormPrompt("Accès TFP Internet", "Intervenant Externe", "###0000000", intExt);

            if (formPrompt.ShowDialog() != DialogResult.OK)
                return;

            intExt = formPrompt.resultDecimal[0];

            if (intExt == 0)
                return;

            FormMembreInternet form = new FormMembreInternet(intExt);

            form.MdiParent = main;
            form.Show();
        }

        public static DateTime DateFacturation(int annee)
        {
            // On trouve l'année scolaire courante
            DateTime current = new DateTime(annee, 6, 30);

            // On crée la connexion
            SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

            // On récupère la date de facturation
            //SqlCommand sql = new SqlCommand(string.Format("SELECT MAX(Tfp_f_fact.DATE_FACT) FROM {0}.dbo.TFP_F_FACT WHERE TYPE_FACT = 'ANNUEL' AND Tfp_f_fact.DATE_FACT BETWEEN @DateDeb AND @DateFin", CGTSIM.Properties.Settings.Default.LienCourant), con);
            SqlCommand sql = new SqlCommand(string.Format("SELECT MAX(Tfp_f_fact.DATE_FACT) FROM {0}.dbo.TFP_F_FACT WHERE TYPE_FACT = 'ANNUEL' AND Tfp_f_fact.DATE_FACT < @DateFin", CGTSIM.Properties.Settings.Default.LienCourant), con);

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.Text;
            //sql.Parameters.AddWithValue("@DateDeb", new DateTime(current.Year, current.Month, 1));
            sql.Parameters.AddWithValue("@DateFin", new DateTime(current.Year, current.Month + 2, 1).AddDays(-1));
            sql.Parameters.Add(par);

            try
            {
                sql.Connection.Open();
                current = (DateTime)sql.ExecuteScalar();
            }

            catch
            {
                current = DateTime.MinValue;
            }

            finally
            {
                sql.Connection.Close();
                sql.Dispose();
            }

            return current;
        }

        public static int DernierLot()
        {
            // On crée la connexion
            SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

            // On défini la requête
            SqlCommand sql = new SqlCommand(string.Format("SELECT MAX(NO_LOT_FACT) FROM {0}.dbo.TFP_F_FACT_LOT", CGTSIM.Properties.Settings.Default.LienCourant), con);

            // On configure les paramètres de la requête
            sql.CommandType = CommandType.Text;

            // On exécute la requête
            sql.Connection.Open();
            int nombre = (int)sql.ExecuteScalar();
            sql.Connection.Close();
            sql.Dispose();

            return nombre;
        }
    }
}
