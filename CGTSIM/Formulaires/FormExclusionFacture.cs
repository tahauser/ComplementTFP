using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using CustomLibrary;
using HtmlTools; 

namespace CGTSIM
{
    public partial class FormExclusionFacture : FormDialog
    {
        private const string htmlFile = @"C:\Temp\ExclusionFacture.html";

        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        // On identifie le rapport HTML
        HtmlReport logHtml = null;

        public FormExclusionFacture()
        {
            InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);
            
            // On identifie la commande SQL
            SqlCommand sql = new SqlCommand("PremierVersement", con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 120;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres
            sql.Parameters.AddWithValue("@DateFact", Complement.Utilitaire.DateFacturation(DateTime.Today.Year));
            sql.Parameters.AddWithValue("@LienCourant", CGTSIM.Properties.Settings.Default.LienCourant);
            sql.Parameters.Add(par);

            WaitWindow.Set();

            // On ouvre la connexion
            sql.Connection.Open();

            // On lance la requête
            object date = sql.ExecuteScalar();

            if (date != null)
                dtpVersement.Value = (DateTime)date;

            // On ferme la connexion
            sql.Connection.Close();
            sql.Dispose();

            // On défini les autres valeurs par défaut
            dtpFacturation.Value = DateTime.Today;

            WaitWindow.Clear();
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                groupBox2.Visible = lblVersement.Visible = dtpVersement.Visible = true;
                lblFacture.Top = 55;
                dtpFacturation.Top = 50;
                groupBox2.Height = 90;
                groupBox3.Top = 195;
                Height = 405;
            }
            else if (radioButton2.Checked)
            {
                groupBox2.Visible = false;
                groupBox3.Top = 100;
                Height = 310;
            }
            else
            {
                groupBox2.Visible = true;
                lblVersement.Visible = dtpVersement.Visible = false;
                lblFacture.Top = 25;
                dtpFacturation.Top = 20;
                groupBox2.Height = 60;
                groupBox3.Top = 165;
                Height = 375;
            }

//            getFileControl.txtFichier.Text = putFileControl.txtFichier.Text = "";
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (getFileControl.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez d'abord indiquer le fichier de départ.", Application.ProductName + " - Exclusion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (putFileControl.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez indiquer le fichier de résultat.", Application.ProductName + " - Exclusion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (getFileControl.txtFichier.Text == putFileControl.txtFichier.Text)
            {
                MessageBox.Show("Assurez-vous que le fichier résultat porte un nom\r\ndifférent du fichier de départ.", Application.ProductName + " - Exclusion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // On lie le fichier de départ dans une matrice
            string[] fileArray = File.ReadAllLines(getFileControl.txtFichier.Text);

            for (int i = 0; i < fileArray.Length; i++)
                fileArray[i] = fileArray[i].Replace("'", "").Replace("\"", "").Replace("-", "").Replace(";", "");

            // On initialise le "HashSet" des fichiers de départ et de résultat
            HashSet<string> hSetDepart = new HashSet<string>(fileArray);
            HashSet<string> hSetResult = new HashSet<string>();

            int total = hSetDepart.Count;

            // On initialise le rapport HTML
            logHtml = new HtmlReport();

            logHtml.ColumnCount = 4;
            logHtml.HtmlTitle = "Journal de suivi";
            logHtml.OutputFile = htmlFile;

            // On crée l'entête du document
            logHtml.WriteHtmlHeader("Compte rendu de l'exclusion des factures", "Suivi des transactions");

            // On crée les entêtes de colonne
            logHtml.WriteHtmlCellHeader("Fichier");
            logHtml.WriteHtmlCellHeader("Lignes");
            logHtml.WriteHtmlCellHeader("Rejets");
            logHtml.WriteHtmlCellHeader("Total");

            // On inscrit les données de départ
            logHtml.WriteHtmlCellData(getFileControl.txtFichier.Text);
            logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);

            // On charge les exclusions
            SqlCommand sql = new SqlCommand(radioButton1.Checked ? "EcheanceEntre" : "EcheanceApres", con);

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 120;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            if (radioButton1.Checked)
                sql.Parameters.AddWithValue("@Date1", dtpVersement.Value);

            sql.Parameters.AddWithValue("@Date2", dtpFacturation.Value);
            sql.Parameters.AddWithValue("@LienCourant", CGTSIM.Properties.Settings.Default.LienCourant);
            sql.Parameters.Add(par);

            WaitWindow.Set("Extraction des factures");

            try
            {
                sql.Connection.Open();

                // On charge la liste avec le "DataReader"
                using (SqlDataReader reader = sql.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    while (reader.Read())
                        hSetResult.Add(reader[0].ToString());

                    reader.Close();
                    reader.Dispose();
                }
            }

            catch
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nL'extraction des factures est annulée.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            finally
            {
                sql.Connection.Close();
                sql.Dispose();
            }

            WaitWindow.Clear();

            if (hSetResult.Count > 0)
            {
                // On met à jour le fichier résultat
                hSetDepart.ExceptWith(hSetResult);

                // On copie le résultat dans le fichier final
                using (StreamWriter stream = new StreamWriter(putFileControl.txtFichier.Text))
                {
                    foreach (string item in hSetDepart)
                        stream.WriteLine(item);

                    stream.Close();
                }

                // On ajoute les données des factures excluses
                logHtml.WriteHtmlCellData("Exclusion des factures");
                logHtml.WriteHtmlCellData(hSetResult.Count.ToString(), HtmlReport.TextAlignment.Right, false);
                logHtml.WriteHtmlCellData((hSetResult.Count - (total - hSetDepart.Count)).ToString(), HtmlReport.TextAlignment.Right, false);
                logHtml.WriteHtmlCellData((total - hSetDepart.Count).ToString(), HtmlReport.TextAlignment.Right, false);

                // On ajoute les données du fichier résultat
                logHtml.WriteHtmlCellData(putFileControl.txtFichier.Text);
                logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
                logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
                logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);
            }

            // On enregistre le document HTML
            logHtml.HtmlDocToFile();

            // On ouvre le document HTML
            logHtml.HtmlOpenFile(htmlFile);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // On désactive les validations pour éviter les messages d'erreur
            AutoValidate = AutoValidate.Disable;

            // On dispose du wrapper IE
            logHtml.Dispose();

            // On ferme le formulaire
            Close();
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            // On ouvre le document HTML
            logHtml.HtmlOpenFile(htmlFile);
        }

        private void btnAide_Click(object sender, EventArgs e)
        {
            // On ouvre le document d'aide
            if (File.Exists(Properties.Settings.Default.DocumentAide))
                Process.Start(Properties.Settings.Default.DocumentAide);
            else
                MessageBox.Show("Le document d'aide est introuvable.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

    }
}
