using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using CustomLibrary;
using HtmlTools;
using System.Linq;
namespace CGTSIM
{
    public partial class FormHorsCanada : FormDialog
    {
        private const string htmlFile = @"C:\Temp\HorsCanada.html";

        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        // On identifie le rapport HTML
        HtmlReport logHtml = null;
        
        public FormHorsCanada()
        {
            InitializeComponent();

            // On identifie les répertoires par défaut
            getFileControl.DefaultDir = putFileControl1.DefaultDir = putFileControl2.DefaultDir = CGTSIM.Properties.Settings.Default.RepertoireRappel;
        }

        private void getFileControl_Validated(object sender, EventArgs e)
        {
            // On change les répertoires par défaut
            if (getFileControl.txtFichier.Text != string.Empty)
                putFileControl1.DefaultDir = putFileControl2.DefaultDir = Path.GetDirectoryName(getFileControl.txtFichier.Text);
        }

        private void putFileControl_Validating(object sender, CancelEventArgs e)
        {
            if (((CustomControl.PutFileControl)sender).FileAlreadyExist && MessageBox.Show("Le fichier spécifié existe déjà.\r\nDésirez-vous le remplacer?", Application.ProductName + " - Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // On identifie la machine et le répertoire local
            string sqlServer = CGTSIM.Properties.Settings.Default.CurrentDataSource;
            string localPath = @"C:\SqlTemp";

            // On vérifie si le répertoire temporaire de transfert de fichier pour SQL existe
            if (!Directory.Exists(localPath))
            {
                MessageBox.Show(string.Format("Le répertoire de transfert SQL '{0}' n'existe pas.\r\nIl doit être créé avant de continuer.", localPath), Application.ProductName + " - Importation des formulaires", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (getFileControl.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez d'abord indiquer le fichier de départ.", Application.ProductName + " - Extraction", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (putFileControl1.txtFichier.Text == string.Empty || putFileControl2.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez indiquer les deux fichiers de résultat.", Application.ProductName + " - Extraction", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (getFileControl.txtFichier.Text == putFileControl1.txtFichier.Text || getFileControl.txtFichier.Text == putFileControl2.txtFichier.Text || putFileControl1.txtFichier.Text == putFileControl2.txtFichier.Text)
            {
                MessageBox.Show("Assurez-vous que les fichiers résultats portent un nom\r\ndifférent des deux autres.", Application.ProductName + " - Extraction", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // On lie le fichier de départ dans une matrice
            string[] fileArray = File.ReadAllLines(getFileControl.txtFichier.Text);

            for (int i = 0; i < fileArray.Length; i++)
                fileArray[i] = fileArray[i].Replace("'", "").Replace("\"", "").Replace("-", "").Replace(";", "").Replace(",","");
            List<string> toto = new List<string>(fileArray);
            var valtoto = toto.Where(x => x == "5005203926").FirstOrDefault();
            // On initialise le "HashSet" du fichier de départ
            HashSet<string> hSetDepart = new HashSet<string>(fileArray);

            // On initialise le "HashSet" des fichiers résultats
            HashSet<string> hSetHCan = new HashSet<string>();
            HashSet<string> hSetCan = new HashSet<string>(fileArray);

            // On initialise le rapport HTML
            logHtml = new HtmlReport();

            logHtml.ColumnCount = 4;
            logHtml.HtmlTitle = "Journal de suivi";
            logHtml.OutputFile = htmlFile;

            // On crée l'entête du document
            logHtml.WriteHtmlHeader("Compte rendu de l'extraction des dossiers hors Canada", "Suivi des transactions");

            // On crée les entêtes de colonne
            logHtml.WriteHtmlCellHeader("Fichier");
            logHtml.WriteHtmlCellHeader("Lignes");
            logHtml.WriteHtmlCellHeader("Ajouts");
            logHtml.WriteHtmlCellHeader("Total");

            // On inscrit les données de départ
            logHtml.WriteHtmlCellData(getFileControl.txtFichier.Text);
            logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);

            if (!sqlServer.StartsWith(Environment.MachineName))
                localPath = string.Concat(@"\\", sqlServer.Substring(0, sqlServer.LastIndexOf('\\')), @"\SqlTemp");

            // On identifie le fichier de travail
            string workFile = Path.Combine(localPath, Path.GetFileName(getFileControl.txtFichier.Text));

            // On copie le fichier de travail sur le répertoire du serveur SQL
            File.Copy(getFileControl.txtFichier.Text, workFile, true);

            // On identifie la commande SQL
            SqlCommand sql = new SqlCommand("DossierHorsCanada", con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 120;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres
            sql.Parameters.AddWithValue("@TxtFile", workFile);
            sql.Parameters.AddWithValue("@LienCourant", CGTSIM.Properties.Settings.Default.LienCourant);
            sql.Parameters.Add(par);

            WaitWindow.Set("Extraction des dossiers hors Canada");

            try
            {
                sql.Connection.Open();

                // On charge la liste avec le "DataReader"
                using (SqlDataReader reader = sql.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    while (reader.Read())
                        hSetHCan.Add(reader[0].ToString());

                    reader.Close();
                    reader.Dispose();
                }
            }

            catch
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nL'extraction des dossiers est annulée.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            finally
            {
                sql.Connection.Close();
                sql.Dispose();
            }

            WaitWindow.Clear();

            // On efface le fichier temporaire
            File.Delete(workFile);
            
            if (hSetHCan.Count > 0)
            {
                // On met à jour le fichier résultat (Canada)
                hSetCan.ExceptWith(hSetHCan);

                // On copie le résultat dans le fichier final (Hors Canada)
                using (StreamWriter stream = new StreamWriter(putFileControl1.txtFichier.Text))
                {
                    foreach (string item in hSetHCan)
                        stream.WriteLine(item);

                    stream.Close();
                }

                // On copie le résultat dans le fichier final (Canada)
                using (StreamWriter stream = new StreamWriter(putFileControl2.txtFichier.Text))
                {
                    foreach (string item in hSetCan)
                        stream.WriteLine(item);

                    stream.Close();
                }

                // On ajoute les données traitées du fichier final (Hors Canada)
                logHtml.WriteHtmlCellData(putFileControl1.txtFichier.Text);
                logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
                logHtml.WriteHtmlCellData(hSetHCan.Count.ToString(), HtmlReport.TextAlignment.Right, false);
                logHtml.WriteHtmlCellData(hSetHCan.Count.ToString(), HtmlReport.TextAlignment.Right, false);

                // On ajoute les données traitées du fichier final (Canada)
                logHtml.WriteHtmlCellData(putFileControl2.txtFichier.Text);
                logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
                logHtml.WriteHtmlCellData(hSetCan.Count.ToString(), HtmlReport.TextAlignment.Right, false);
                logHtml.WriteHtmlCellData(hSetCan.Count.ToString(), HtmlReport.TextAlignment.Right, false);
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

    }
}
