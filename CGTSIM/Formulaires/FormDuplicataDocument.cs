using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.Windows.Forms;
using CustomExtentions;
using AcrobatTools;

namespace CGTSIM
{
    public partial class FormDuplicataDocument : FormDialog
    {
        // On défini les constantes
        private const string LOGO = "Filigrane\\Logo_seulement.pdf";
        private const string MARK = "Filigrane\\Filigrane_seulement.pdf";

        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        SqlDataAdapter da;
        DataTable dtFacture, dtReleve, dtResult;

        // On trouve les répertoires des archives
        string[] dir = CGTSIM.Properties.Settings.Default.DuplicataDocument.Split(';');
        string repArch;

        public FormDuplicataDocument()
        {
            InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On charge les évènements du formulaire
            Load += new System.EventHandler(FormDuplicataDocument_Load);
        }

        private void FormDuplicataDocument_Load(object sender, EventArgs e)
        {
            // On charge les années disponibles pour les factures 
            da = new SqlDataAdapter("SELECT DISTINCT Annee FROM FactureReference ORDER BY Annee DESC", con);
            dtFacture = new DataTable();
            da.Fill(dtFacture);

            // On charge les années disponibles pour les relevés 
            da = new SqlDataAdapter("SELECT DISTINCT Annee FROM ReleveReference ORDER BY Annee DESC", con);
            dtReleve = new DataTable();
            da.Fill(dtReleve);

            da.Dispose();

            radioButtonType_CheckedChanged(null, null);
        }

        private void radioButtonType_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                listAnnee.DataSource = dtFacture;
                lblMontant.Enabled = ntbMontant.Enabled = true;
                chkAll.Text = "Toutes les factures de l'intervenant";

                repArch = dir[0];
            }
            else
            {
                listAnnee.DataSource = dtReleve;
                lblMontant.Enabled = ntbMontant.Enabled = false;
                chkAll.Text = "Tous les relevés de l'intervenant";

                repArch = dir[1];
            }

            listAnnee.DisplayMember = listAnnee.ValueMember = "Annee";
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                lblIntExt.Enabled = ntbIntExt.Enabled = true;
                lblDossier.Enabled = ftbDossier.Enabled = chkAll.Enabled = false;
                SelectNextControl(radioButton3, true, true, true, true);
            }
            else
            {
                lblIntExt.Enabled = ntbIntExt.Enabled = false;
                lblDossier.Enabled = ftbDossier.Enabled = chkAll.Enabled = true;
                SelectNextControl(radioButton4, true, true, true, true);
            }
        }

        private void selection_TextChanged(object sender, EventArgs e)
        {
            if (ntbIntExt.Value == 0 && ftbDossier.Text == string.Empty)
                lblMontant.Enabled = ntbMontant.Enabled = true;
            else
                lblMontant.Enabled = ntbMontant.Enabled = false;
        }

        private void selection_Validating(object sender, CancelEventArgs e)
        {
            if (ntbIntExt.Value == 0 && ftbDossier.Text == string.Empty)
            {
                e.Cancel = false;
                return;
            }
            
            SqlCommand sql = new SqlCommand();
            string msg;

            if (sender.GetType() == typeof(CustomControl.NumericTextBox))
            {
                sql.CommandText = string.Format("SELECT COUNT(*) FROM FactureDetail WHERE FactureDetail.No_intext = {0}", ntbIntExt.Value);
                msg = "Numéro d'intervenant externe inexistant.";
            }
            else
            {
                sql.CommandText = string.Format("SELECT COUNT(*) FROM FactureDetail WHERE FactureDetail.No_dossier = '{0}'", ftbDossier.Text);
                msg = "Numéro de dossier inexistant.";
            }

            sql.Connection = con;
            sql.Connection.Open();

            if ((int)sql.ExecuteScalar() == 0)
            {
                MessageBox.Show(msg, Application.ProductName + " - Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Cancel = true;
            }

            e.Cancel = false;

            sql.Connection.Close();
            sql.Dispose();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (ntbIntExt.Value == 0 && ftbDossier.Text == string.Empty && ntbMontant.Value == 0)
            {
                MessageBox.Show("Vous devez saisir un numéro d'intervenant externe, un numéro de dossier ou un montant.", Application.ProductName + " - Duplicata", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (listAnnee.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vous devez choisir au moins une année dans la liste.", Application.ProductName + " - Duplicata", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            StringBuilder selectedYear = new StringBuilder("");

            // On crée une chaîne à partir des éléments sélectionnés de la liste des années
            foreach (DataRowView dr in listAnnee.SelectedItems)
            {
                selectedYear.Append("'");
                selectedYear.Append(dr["Annee"].ToString());
                selectedYear.Append("',");
            }

            selectedYear.Remove(selectedYear.Length - 1, 1);    // On enlève la dernière virgule

            string sqlString, whereClause;
            decimal allIntExt = 0;

            // On trouve le numéro d'intervenant à partir de la dernière facture ou du dernier relevé
            if (chkAll.Checked)
            {
                SqlCommand sql = new SqlCommand(string.Format("SELECT TOP 1 No_intext FROM FactureDetail WHERE FactureDetail.Annee IN ({0}) AND FactureDetail.No_dossier = '{1}'", selectedYear.ToString(), ftbDossier.Text), con);

                sql.Connection.Open();
                allIntExt = (decimal)sql.ExecuteScalar();
                sql.Connection.Close();

                sql.Dispose();
            }

            // On identifie la requête et on définit la clause WHERE
            if (radioButton1.Checked)
            {
                sqlString = "SELECT FactureDetail.Annee, Fichier, Page AS Debut, Page AS Fin FROM FactureDetail JOIN FactureReference ON FactureDetail.Annee = FactureReference.Annee AND FactureDetail.Reference = FactureReference.Reference WHERE FactureDetail.Annee IN ({0}) AND {1}";

                if (ntbIntExt.Value > 0 || allIntExt > 0)
                    whereClause = string.Format("No_intext = {0}", (ntbIntExt.Value + allIntExt).ToString());
                else if (ftbDossier.Text != string.Empty)
                    whereClause = string.Format("No_dossier = '{0}'", ftbDossier.Text);
                else
                    whereClause = string.Format("Total = {0} OR Versement1 = {0} OR Versement2 = {0}", ntbMontant.Text.Replace(',', '.'));
            }
            else
            {
                sqlString = "SELECT ReleveDetail.Annee, Fichier, Debut, Fin FROM ReleveDetail JOIN ReleveReference ON ReleveDetail.Annee = ReleveReference.Annee AND ReleveDetail.Reference = ReleveReference.Reference WHERE ReleveDetail.Annee IN ({0}) AND {1}";

                if (ntbIntExt.Value > 0 || allIntExt > 0)
                    whereClause = string.Format("No_intext = {0}", (ntbIntExt.Value + allIntExt).ToString());
                else
                    whereClause = string.Format("No_dossier = '{0}'", ftbDossier.Text);
            }

            // On lance la requête pour trouver les documents
            da = new SqlDataAdapter(string.Format(sqlString, selectedYear, whereClause), con);
            dtResult = new DataTable();
            da.Fill(dtResult);
            da.Dispose();

            if (dtResult.Rows.Count == 0)
            {
                string message = (radioButton1.Checked ? "Aucune facture ne répond aux critères indiqués." : "Aucun relevé ne répond aux critères indiqués.");
                MessageBox.Show(message, Application.ProductName + " - Duplicata", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string pdfFile, tmpFile = null;
            int debut, fin;

            List<string> fileList = new List<string>(new string[] { });

            // On ouvre l'application Acrobat
            Acrobat acro = new Acrobat();

            for (int x = 0; x < dtResult.Rows.Count; x++)
            {
                // On initialise le fichier temporaire
                if (ntbIntExt.Value > 0 || allIntExt > 0)
                    tmpFile = (ntbIntExt.Value + allIntExt).ToString();
                else if (ftbDossier.Text != string.Empty)
                    tmpFile = ftbDossier.Text;
                else
                    tmpFile = "Montant";

                // On initialise le chemin complet des fichiers source et destination
                tmpFile = Path.Combine(CGTSIM.Properties.Settings.Default.ExtractedPDF, tmpFile + "_" + (x + 1).ToString().PadLeft(3, '0')) + ".pdf";
                pdfFile = Path.Combine(radioButton1.Checked ? dir[0] : dir[1], dtResult.Rows[x].ItemArray[0].ToString(), dtResult.Rows[x].ItemArray[1].ToString());

                if (!File.Exists(pdfFile))
                {
                    MessageBox.Show(string.Format("Le fichier PDF suivant est introuvable.\r\n{0}", pdfFile), Application.ProductName + " - Duplicata", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    fileList.Clear();
                    break;
                }

                // On ajoute le fichier temporaire à la liste des fichiers
                fileList.Add(tmpFile);

                debut = (int)dtResult.Rows[x].ItemArray[2] - 1;
                fin = (int)dtResult.Rows[x].ItemArray[3] - 1;

                // On extrait les pages
                acro.ExtractPages(pdfFile, debut, fin, tmpFile);
            }

            string outFile = tmpFile.Substring(0, tmpFile.Length - 8) + ".pdf";

            if (fileList.Count > 0)
            {
                // On fusionne tous les fichiers
                acro.MergeFiles(fileList, outFile, true);

                // On ajoute un filigrane avec ou sans logo
                if (radioButton6.Checked)
                    acro.AddWatermark(outFile, Path.Combine(repArch, MARK));
                else if (radioButton7.Checked)
                    acro.AddWatermark(outFile, Path.Combine(repArch, MARK), Path.Combine(repArch, LOGO));
            }

            // On ferme l'application
            acro.Dispose();

            // On affiche le document final.
            if (File.Exists(outFile))
                Process.Start(outFile);
        }

    }
}
