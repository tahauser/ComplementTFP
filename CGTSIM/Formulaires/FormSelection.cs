using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using CustomExtentions;
using CustomLibrary;

namespace CGTSIM
{
    public partial class FormSelection : FormDialog
    {
        // On défini le répertoire de tranfert pour l'importation SQL
        public const string SqlFilePath = @"C:\SqlTemp";
        
        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        // On crée le formulaire d'affichage
        FormBrowse formBrowse = new FormBrowse();

        SqlDataAdapter da;
        DataTable dt, dtModule, dtGroupList;
        Form formPrint;

        int dernierLot, selectedBloc, columnDisplayed;
        string section, cmdText;

        public FormSelection()
        {
            InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On ajuste la position des blocs
            groupBox2.Top = groupBox3.Top = groupBox4.Top = groupBox5.Top = groupBox5a.Top = groupBox6.Top = groupBox7.Top = 75;

            // On ajuste la hauteur du formulaire
            Height = 250;

            // On trouve l'année scolaire courante
            DateTime current = new DateTime(DateTime.Today.Year, 6, 30);

            if (DateTime.Today <= current)
                current = current.AddYears(-1);

            // On extrait la liste des groupes à partir du répertoire
            DirectoryInfo di = new DirectoryInfo(CGTSIM.Properties.Settings.Default.GroupFolder);
            DirectoryInfo[] subDirs = di.GetDirectories("gr*");

            if (subDirs.Length == 0)
                ntbGroupe.MaxValue = ntbGroupe.MinValue = ntbGroupe.Value = 0;
            else
            {
                ntbGroupe.MaxValue = ntbGroupe.Value = int.Parse(subDirs[subDirs.Length - 1].ToString().RemoveAllCharacters());
                ntbGroupe.MinValue = int.Parse(subDirs[0].ToString().RemoveAllCharacters());
            }
 
            // On trouve le dernier lot de facture
            dernierLot = Complement.Utilitaire.DernierLot();

            // On affiche les valeurs par défaut
            ntbAnnee.Value = current.Year;
            ntbAnnee.MaxValue = current.Year + 1;
            lblDate.Text = Complement.Utilitaire.DateFacturation((int)ntbAnnee.Value).ToString("yyyy/MM/dd");
            dtpEcheance.Value = DateTime.Today;
            dtpDebut.Value = Complement.Utilitaire.DateFacturation((int)ntbAnnee.Value);
            dtpFin.Value = dtpDebut.Value.AddMonths(3);
            dtpImposition.Value = DateTime.Today;

            // On charge les évènements du formulaire
            Load += new System.EventHandler(FormSelection_Load);
            TextChanged += new System.EventHandler(FormSelection_TextChanged);
        }

        private void FormSelection_Load(object sender, EventArgs e)
        {
            FormSelection_Refresh();
        }

        private void FormSelection_TextChanged(object sender, EventArgs e)
        {
            FormSelection_Refresh();
        }

        private void FormSelection_Refresh()
        {
            // On récupère le bouton appelant
            Text = ((FormMain)MdiParent).ribbon.Tag.ToString();
            
            if (Text == "Facturation originale")
                section = "FactOrig";
            else if (Text == "Facturation supplémentaire")
                section = "FactSupp";
            else if (Text == "Encaissement")
                section = "Encaissement";
            else
                section = "Recouvrement";

            // On initialise la commande SQL
            cmdText = string.Format("SELECT Bloc, Module, StoredProc, ReportName, DefaultPath FROM Complement WHERE Section = '{0}' AND Statut = 1 ORDER BY Ordre", section);

            // On initialise la liste déroulante des modules"
            da = new SqlDataAdapter(cmdText, con);
            dtModule = new DataTable();
            da.Fill(dtModule);

            cboModule.DataSource = dtModule;
            cboModule.DisplayMember = "Module";

            // On rafraîchit le formulaire
            cboModule_SelectionChangeCommitted(null, null);
        }

        private void cboModule_SelectionChangeCommitted(object sender, EventArgs e)
        {
            gfcSource.DefaultDir = ((DataRowView)cboModule.SelectedItem)["DefaultPath"].ToString();

            if (string.IsNullOrWhiteSpace(gfcSource.DefaultDir))
                gfcSource.DefaultDir = Path.GetTempPath();

            selectedBloc = (int)((DataRowView)cboModule.SelectedItem)["Bloc"];

            groupBox1.Visible = groupBox1a.Visible = groupBox2.Visible = groupBox3.Visible = groupBox4.Visible = groupBox5.Visible = groupBox5a.Visible = groupBox6.Visible = groupBox7.Visible = false;

            // On affiche le bloc relatif au module sélectionné
            switch (selectedBloc)
            {
                case 10:
                    groupBox1.Visible = groupBox1a.Visible = true;
                    groupBox1.Width = 150;
                    break;

                case 11:
                case 12:
                case 13:
                    groupBox1.Visible = true;
                    groupBox1.Width = 420;
                    break;

                case 14:
                    groupBox1.Visible = true;
                    groupBox1.Width = 420;
                    groupBox4.Visible = true;
                    groupBox4.Text = "Versement unique";
                    lblSource.Text = "Fichier texte";
                    break;

                case 20:
                    groupBox2.Visible = true;
                    break;

                case 30:
                    groupBox3.Visible = true;
                    break;

                case 40:
                case 41:
                    groupBox4.Visible = true;

                    if (selectedBloc == 40)
                    {
                        groupBox4.Text = "Autres propriétés";
                        lblSource.Text = "Fichier texte";
                    }
                    else if (selectedBloc == 41)
                    {
                        groupBox4.Text = "Paiements rejetés";
                        lblSource.Text = "Fichier DPE";
                    }

                    break;

                case 50:
                    groupBox5.Visible = groupBox5a.Visible = true;
                    ntbMajoration.Visible = lblMajoration.Visible = true;
                    groupBox5.Width = 230;
                    groupBox5.Text = "Date de référence";
                    dtpDate.Value = Complement.Utilitaire.DateFacturation((int)ntbAnnee.Value);
                    break;

                case 51:
                case 52:
                    groupBox5.Visible = true;
                    ntbMajoration.Visible = lblMajoration.Visible = false;
                    groupBox5.Width = 420;

                    if (selectedBloc == 51)
                    {
                        groupBox5.Text = "Date du rôle";
                        dtpDate.Value = new DateTime(DateTime.Today.Year, 1, 1);
                    }
                    else if (selectedBloc == 52)
                    {
                        groupBox5.Text = "Date de départ";
                        dtpDate.Value = DateTime.Today;
                    }

                    break;

                case 60:
                    groupBox6.Visible = true;
                    lblLotDeb.Text = "Lot";
                    lblLotFin.Visible = ntbLot.Visible = false;
                    dtpImposition.Visible = lblImposition.Visible = true;
                    break;

                case 61:
                case 62:
                case 63:
                    groupBox6.Visible = true;
                    ntbLot.Visible = lblLotFin.Visible = false;
                    dtpImposition.Visible = lblImposition.Visible = false;

                    if (selectedBloc == 61)
                    {
                        lblLotDeb.Text = "Lot";
                        ntbAmount.MaxValue = ntbAmount.Value = dernierLot;
                    }
                    else if (selectedBloc == 62)
                    {
                        lblLotDeb.Text = "Lot début";
                        lblLotFin.Left = ntbLot.Left = 100;
                        ntbLot.Visible = lblLotFin.Visible = true;
                        ntbAmount.MaxValue = ntbAmount.Value = ntbLot.MaxValue = ntbLot.Value = dernierLot;
                    }
                    else if (selectedBloc == 63)
                    {
                        groupBox6.Text = "Montant maximum imposable";
                        lblLotDeb.Text = "Montant";
                        ntbAmount.MaxValue = ntbAmount.Value = 60;
                    }

                    break;

                case 70:
                    groupBox7.Visible = true;
                    ftbCategorie.Visible = lblCategorie.Visible = true;
                    break;
            }
        }

        private void ntbAnnee_Validated(object sender, EventArgs e)
        {
            int valeur = (int)((CustomControl.NumericTextBox)sender).Value;

            lblDate.Text = Complement.Utilitaire.DateFacturation(valeur).ToString("yyyy/MM/dd");

            if (int.Parse(ntbAnnee.Text) > int.Parse(lblDate.Text.Substring(0, 4)))
            {
                MessageBox.Show(string.Format("Il n'y a pas de facture originale pour l'année {0}.", ntbAnnee.Text), Application.ProductName + " - " + Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ntbAnnee.Text = lblDate.Text.Substring(0, 4);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (selectedBloc >= 40 && selectedBloc <= 41)
            {
                if (gfcSource.txtFichier.Text.ToString() == string.Empty)
                {
                    MessageBox.Show("Vous devez indiquer le fichier à traiter.", Application.ProductName + " - " + Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                FileInfo fi = new FileInfo(gfcSource.txtFichier.Text);
                string ext = fi.Extension.ToUpper();

                if ((selectedBloc == 40 && ext != ".TXT") || (selectedBloc == 41 && ext != ".DPE"))
                {
                    MessageBox.Show("Le format du fichier est invalide.", Application.ProductName + " - " + Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand(((DataRowView)cboModule.SelectedItem)["StoredProc"].ToString(), con);

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 300;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            columnDisplayed = int.MaxValue;

            // On configure les paramètres requis par la procédure stockée
            switch (selectedBloc)
            {
                case 10:
                    sql.Parameters.AddWithValue("@DateFact", Complement.Utilitaire.DateFacturation((int)ntbAnnee.Value));
                    sql.Parameters.AddWithValue("@Debut", dtpDebut.Value);
                    sql.Parameters.AddWithValue("@Fin", dtpFin.Value);
                    break;

//                case 11:
//                    sql.Parameters.AddWithValue("@DateFact", Complement.Utilitaire.DateFacturation((int)ntbAnnee.Value));
//                    sql.Parameters.AddWithValue("@TxtFile", CopyFileToServer(gfcSource.txtFichier.Text));
//                    break;

                case 11:
                case 12:
                case 13:
                    sql.Parameters.AddWithValue("@DateFact", Complement.Utilitaire.DateFacturation((int)ntbAnnee.Value));
                    break;

                case 20:
                    sql.Parameters.AddWithValue("@Echeance", dtpEcheance.Value);
                    sql.Parameters.AddWithValue("@Solde", ntbSolde.Value);
                    break;

                case 30:
                    TrouveGroupe((int)ntbGroupe.Value);
                    sql.Parameters.AddWithValue("@GroupList", dtGroupList);
                    break;

                case 40:
                    // Il faut que le fichier d'entrée soit sous la forme 0000000000 pas " ni de - ni de ,
                    // Lire le fichier, le nettoyer puis le réécrire
                    sql.Parameters.AddWithValue("@TxtFile", CopyFileToServer(gfcSource.txtFichier.Text));
                    break;

                case 41:
                    columnDisplayed = 4;
                    sql.Parameters.AddWithValue("@TxtFile", CopyFileToServer(gfcSource.txtFichier.Text));
                    sql.Parameters.AddWithValue("@FmtFile", CopyFileToServer(CGTSIM.Properties.Settings.Default.FormatFile));
                    sql.Parameters.AddWithValue("@AncienneVille", CGTSIM.Properties.Settings.Default.AncienneVille);
                    break;

                case 50:
                    sql.Parameters.AddWithValue("@Date", dtpDate.Value);
                    sql.Parameters.AddWithValue("@Majoration", ntbMajoration.Value);
                    sql.Parameters.AddWithValue("@Secteur", rdbSecteur1.Checked ? 1 : 2);
                    break;

                case 51:
                    sql.Parameters.AddWithValue("@DateRole", dtpDate.Value);
                    break;

                case 52:
                    sql.Parameters.AddWithValue("@Date", dtpDate.Value);
                    break;

                case 60:
                    sql.Parameters.AddWithValue("@Lot", ntbAmount.Value);
                    sql.Parameters.AddWithValue("@Date", dtpImposition.Value);
                    break;

                case 61:
                    sql.Parameters.AddWithValue("@Lot", ntbAmount.Value);
                    break;

                case 62:
                    sql.Parameters.AddWithValue("@LotDeb", ntbAmount.Value);
                    sql.Parameters.AddWithValue("@LotFin", ntbLot.Value);
                    break;

                case 63:
                    sql.Parameters.AddWithValue("@Montant", ntbAmount.Value);
                    break;

                case 70:
                    sql.Parameters.AddWithValue("@Categorie", ftbCategorie.Text); 
                    break;
            }

            sql.Parameters.AddWithValue("@LienCourant", CGTSIM.Properties.Settings.Default.LienCourant);
            sql.Parameters.Add(par);

            WaitWindow.Set();

            // On remplit la "DataTable"
            dt = new DataTable();
            da = new SqlDataAdapter(sql);
            da.Fill(dt);

            WaitWindow.Clear();
            
            // On crée le formulaire d'affichage
            FormBrowse formBrowse = new FormBrowse();

            // On ajuste les propriétés du formulaire "formBrowse"
            formBrowse.Text = ((DataRowView)cboModule.SelectedItem)["Module"].ToString();
            formBrowse.DisplayTable = dt;
            formBrowse.DisplayColumn = columnDisplayed;
            formBrowse.FilePath = Path.GetTempPath();
            formBrowse.FileName = ((DataRowView)cboModule.SelectedItem)["StoredProc"].ToString();
            formBrowse.ShowPrintButton = (string.IsNullOrEmpty(((DataRowView)cboModule.SelectedItem)["ReportName"].ToString()) ? false : true);
            formBrowse.btnPrint.Click += new System.EventHandler(FormSelection_btnPrint);
            formBrowse.ShowDialog();

            // On vérifie si un traitement doit être fait après l'affichage
            switch (selectedBloc)
            {
                case 41:

                    try
                    {
                        // On crée le fichier texte des mauvais numéros
                        string fileName = Path.GetDirectoryName(gfcSource.txtFichier.Text) + "\\Mauvais_numeros\\" + Path.GetFileNameWithoutExtension(gfcSource.txtFichier.Text) + ".txt";

                        using (StreamWriter writer = new StreamWriter(fileName))
                        {
                            for (int row = 0; row < dt.Rows.Count; row++)
                            {
                                for (int col = 0; col < dt.Columns.Count; col++)
                                {
                                    if (dt.Columns[col].ColumnName == "Reference")
                                    {
                                        writer.Write("50" + dt.Rows[row].ItemArray[col].ToString().Substring(9,8));
                                        writer.WriteLine();
                                    }
                                }
                            }

                            writer.Close();
                            writer.Dispose();
                        }

                        if (MessageBox.Show("Désirez-vous imprimer le rapport de mauvais numéros pour la BNC?", Application.ProductName + " - Production du fichier BNC", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            LaunchReport("RapportFichierBNC.rdlc", string.Empty, string.Empty);
                    }
                    
                    catch
                    {
                        MessageBox.Show("Un problème a été signalé par l'application.\r\nLe fichier des mauvais numéros ne peut être produit.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
    
                    break;

            }
        }

        private string CopyFileToServer(string localFile)
        {
            // On identifie la machine et le répertoire local
            string sqlServer = CGTSIM.Properties.Settings.Default.CurrentDataSource;
            string localPath = SqlFilePath.Substring(2);

            if (!sqlServer.StartsWith(Environment.MachineName))
                localPath = string.Concat(@"\\", sqlServer.Substring(0, sqlServer.LastIndexOf('\\')), localPath);

            // On identifie le fichier à traiter
            string remoteFile = string.Concat(localPath, @"\", Path.GetFileName(localFile.Replace("'", "")));

            // On copie le fichier de travail sur le répertoire du serveur SQL
            File.Copy(localFile, remoteFile, true);

            return remoteFile;
        }

        private void FormSelection_btnPrint(object sender, EventArgs e)
        {
            LaunchReport(((DataRowView)cboModule.SelectedItem)["ReportName"].ToString(), ((DataRowView)cboModule.SelectedItem)["Module"].ToString(), Path.GetFileName(gfcSource.txtFichier.Text));
        }

        private void LaunchReport(string report, string title, string subTitle)
        {
            try
            {
                formPrint = new FormPreviewReport(dt, report, title, subTitle);
                formPrint.ShowDialog();
            }

            catch
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLe rapport ne peut pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void TrouveGroupe(int groupeDepart)
        {
            int groupeFin = groupeDepart;
            string repertoire;
            string[] fileName;

            dtGroupList = new DataTable();
            dtGroupList.Columns.Add("Groupe");
            dtGroupList.Columns.Add("Fichier");

            while (true)
            {
                repertoire = Path.Combine(CGTSIM.Properties.Settings.Default.GroupFolder, "gr" + groupeFin.ToString());

                if (!Directory.Exists(repertoire))
                    break;

                fileName = Directory.GetFiles(repertoire, "CEFO????.10");

                if (fileName.Length == 0)
                    break;

                DataRow drGroup = dtGroupList.NewRow();
                drGroup[0] = groupeFin.ToString();
                drGroup[1] = Path.Combine(repertoire, fileName[0]);
                dtGroupList.Rows.Add(drGroup);

                groupeFin++;
            }
        }

    }
}
