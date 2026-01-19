using CGTSIM.Abstraite;
using CGTSIM.Concrete;
using CustomLibrary;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CGTSIM
{
    public partial class FormMandatSaisie : FormChild
    {
        //string defaultQuery, defaultWhere, defaultOrder;
        private IRemoteViewAdressage remoteViewAdressage;
        private readonly IAffichageRapport affichageRapport;

        public FormMandatSaisie()
        {
            InitializeComponent();
            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On fixe la grandeur minimum de la fenêtre, si différente de "FormChild"
            MinimumSize = Size;

            remoteViewAdressage = new RemoteViewAdressage();
            affichageRapport = new AffichageRapport(remoteViewAdressage); 
            // On charge les évènements du formulaire
            Load += new System.EventHandler(Form_Load);
        }

        private void Form_Load(object sender, EventArgs e)
        {
            cbChoixImpression.SelectedIndex = 0;
            // On crée la connexion
            con = Connection.ConnectApplication.CreateConnection(false);

            // On lie la table au "DataGridView"
            dataTable = new DataTable();
            dataTable = remoteViewAdressage.RetournerDataTableFromListeMandat();
            grdChild.DataSource = dataTable;
            grdChild.AutoGenerateColumns = false;

            // On ouvre la table
            dataAdapter = new SqlDataAdapter("SELECT Id_Lot, Statut FROM Mandat ORDER BY Id_Lot Desc", con);

            // On construit les commandes SQL
            CreateSQLCommand(dataAdapter);
            
            // On initialise le pointeur de la table
            position = (dataTable.Rows.Count == 0 ? -1 : 0);

            // On affiche la première ligne de la table et on rafraîchit le "DataGridView" enfant
            RefreshForm();

            // On ouvre la table
            //dataAdapter = new SqlDataAdapter("", con);
         
            // On désactive le tri par colonne du "DataGridView"
            foreach (DataGridViewColumn column in grdChild.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;

            // On ajuste les colonnes du "DataGridView" (grdDetail)
            // vide

            // On désactive le tri par colonne du "DataGridView" (grdDetail)
            grdChild.Columns["Id_Lot"].HeaderText = "Numéro";

            // On ajoute les gestionnaires d'évènements du "DataGridView" enfant
            // vide

#if DEBUG
            WaitWindow.Set("Loaded");
#endif
        }

        protected override void RefreshForm()
        {
            if (position == -1)
            {
                // On blanchit les contrôles
                ResetControl();
            }
            else
            {
                DataRow dr = dataTable.Rows[position];

                // On rafraîchit le formulaire avec les données de la table
                
                tbNumLot.Text = dr["Id_Lot"].ToString();
                label2.Text = dr["Statut"].ToString();
            }

            // On rafraichît les données des tables enfants
            RefreshDetail();
        }

        protected override void AjouterLigne()
        {
            // On ouvre le fichier texte
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = System.IO.Path.GetTempPath();
            openFileDialog.Filter = "Fichiers texte (*.txt)|*.txt|All files (*.*)|*.*)";
            openFileDialog.RestoreDirectory = true;

            // On ouvre la fenêtre de dialogue pour choisir le fichier
            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            // On ajoute le nouveau lots à partir d'une extraction et non ligne par ligne
            AjouterLot(openFileDialog.FileName);
            return;

            // On active les champs en ajout seulement
            // vide

            // On appelle la classe de base
            // base.AjouterLigne();
        }

        private void AjouterLot(string fileName)
        {
            
            bool cloturerLot = false;
            string statut = (dataTable.Rows.Count==0? "Courant": dataTable.Rows[0]["Statut"].ToString().Trim());
            // On vérifie si le dernier lot est traité
            if (position >= 0 && dataTable.Rows[0]["Statut"].ToString().Trim() == "Courant")
            {
                if (MessageBox.Show("Désirez-vous cloturer le dernier lot?", Application.ProductName + " - Avertissement", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
                    return;

                cloturerLot = true;
            }

            // On informe l'usager qu'un traitement est en cours
            WaitWindow.Set();

            // On construit la table des transactions à partir du fichier texte
            DataTable dtDossier = new DataTable();
            dtDossier.Columns.Add("No_dossier");

            List<string> lines = new List<string>(File.ReadAllLines(fileName));

            // On crée une table à partir des éléments sélectionnés de la liste déroulante
            foreach (string line in lines)
            {
                DataRow drDossier = dtDossier.NewRow();
                drDossier[0] = Regex.Replace(line, "[^0-9]", "");
                dtDossier.Rows.Add(drDossier);
            }

            Int32 count = remoteViewAdressage.CreationLot_MandatCompte(dtDossier);

            
            // On doit forcer la fermeture de la fenêtre avant de continuer
            WaitWindow.Clear();

            // On vérifie si la procédure stockée a retourné une erreur
            if (count > 0)
            {
                MessageBox.Show(string.Format("Une erreur {0} a été signalé par le serveur SQL.\r\nLe traitement ne peut être complété.", count), Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (cloturerLot)
            {
                // On met à jour le statut du lot
                dataTable.Rows[0]["Statut"] = "Cloturé";

                // On met à jour la table
                UpdateDatabase();
            }

            // On recharge la table et on rafraîchit le formulaire
            Form_Load(null, null);
            RefreshRibbonButtons(false);
            DisplayPosition();
        }

        protected override void RefreshDetail()
        {


            // On défini la commande SQL - SELECT
            string selectString = string.Format("SELECT NO_DOSSIER, Adr_civique, Proprio FROM Compte WHERE Id_lot = {0} ORDER BY No_dossier", (dataTable.Rows.Count == 0 ? 0 : dataTable.Rows[position]["Id_lot"]));

            if (detailAdapter == null)
            {
                // On ouvre la table enfant
                detailAdapter = new SqlDataAdapter(selectString, con);

                // On construit les commandes SQL
                //CreateSQLCommand(detailAdapter);
            }
            else
                // On rafraîchit la table enfant
                detailAdapter.SelectCommand = new SqlCommand(selectString, con);

            //// On l'enregistre dans une table locale
            detailTable = new DataTable();

            detailAdapter.FillSchema(detailTable, SchemaType.Source);
            detailAdapter.Fill(detailTable);

            // On ajoute les colonnes temporaires
            // vide

            // On met à jour colonnes temporaires
            // vide

            // On ajuste le "DataGridView"
            grdDetail.AutoGenerateColumns = false;
            grdDetail.DataSource = detailTable;

            // On met à jour les compteurs
            // vide
        }

        protected override void Imprimer()
        {
            int numLot = Int16.Parse(tbNumLot.Text);
            
                
            if (cbChoixImpression.SelectedIndex == 0)
            {
                //AfficherRapportCertificatReg();
                affichageRapport.AfficherRapportCertificatsGroupesWithSubReport(numLot);
            }
            else
                if (cbChoixImpression.SelectedIndex == 1)
                {
                    affichageRapport.AfficherRapportCertificatEndos(numLot);
                }
                else
                    if (cbChoixImpression.SelectedIndex == 2)
                    {
                        affichageRapport.AfficherRapportListeTaxes(numLot);
                    }
                    else
                        if (cbChoixImpression.SelectedIndex == 3)
                        {
                            affichageRapport.AfficherRapportListeFraisJudiciaires(numLot);
                        }
                        else
                                    if (cbChoixImpression.SelectedIndex == 4)
                        {
                            affichageRapport.AfficherRapportListeHuissiers(numLot);
                        }


            Form_Load(null, null);
        }

        private void AfficherRapportListeFraisJudiciaires()
        {
            // On initialise les paramètres du rapport
            int numLot = Int16.Parse(tbNumLot.Text);
            //string title = "Certificat du président";
            //string report = "RapportCertificat.rdlc";

            //// On identifie la procédure stockée
            //SqlCommand sql = new SqlCommand("ps_Liste_CertificatPresident", con);

            //string title = "Certificat du président";
            //string report = "RapportEtatCompteDuGroupe.rdlc";
            string title = "Liste des frais judiciaires";
            string report = "RapportListeFraisJudiciaires.rdlc";

            //string pNo_Parent = "";

            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("ps_Liste_CertificatPresident", con);

            ReportViewer reportViewer1 = new ReportViewer();

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.Parameters.AddWithValue("@Id_lot", numLot);
            sql.Parameters.AddWithValue("@NomHuissier",Properties.Settings.Default.NomHuissier.Trim());
            sql.Parameters.AddWithValue("@NomProcureur",Properties.Settings.Default.NomProcureur.Trim());
            sql.Parameters.Add(par);

            try
            {
                // On remplit la "DataTable"
                DataTable dtDossiers = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(sql);
                da.Fill(dtDossiers);



                ReportDataSource rds = new ReportDataSource();
                ReportParameter[] param = new ReportParameter[4];

                // Paramètres communs à tous les rapports
                param[0] = new ReportParameter("Compagnie", Application.CompanyName);
                param[1] = new ReportParameter("Titre", title);
                param[2] = new ReportParameter("SousTitre", " ");
                param[3] = new ReportParameter("Application", Properties.Resources.ApplicationName + " (" + Connection.ConnectApplication.GetCurrentUser() + ")");
                //param[4] = new ReportParameter("pNo_Parent");

                // On configure le "ReportDataSource"
                rds.Name = "ReportSource";
                rds.Value = dtDossiers;

                // On identifie le répertoire des rapports
                string path = Properties.Settings.Default.ReportFolder;

                // On configure le "ReportViewer"
                reportViewer1.Reset();
                reportViewer1.LocalReport.ReportPath = Path.Combine(path, report);

                if (rds.Name != null)
                    reportViewer1.LocalReport.DataSources.Add(rds);

                reportViewer1.LocalReport.SetParameters(param);

                Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ");
                formPrint.ShowDialog();
            }
            catch (Exception )
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLa liste des frais judiciaires ne peut pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // PrintReport();
            Form_Load(null, null);
        }

        private void AfficherRapportListeTaxes()
        {
            // On initialise les paramètres du rapport
            int numLot = Int16.Parse(tbNumLot.Text);
            //string title = "Certificat du président";
            //string report = "RapportCertificat.rdlc";

            //// On identifie la procédure stockée
            //SqlCommand sql = new SqlCommand("ps_Liste_CertificatPresident", con);

            //string title = "Certificat du président";
            //string report = "RapportEtatCompteDuGroupe.rdlc";
            string title = "Liste des taxes à reçevoir";
            string report = "RapportListeTaxes.rdlc";

            //string pNo_Parent = "";

            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("ps_Liste_CertificatPresident", con);

            ReportViewer reportViewer1 = new ReportViewer();

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.Parameters.AddWithValue("@Id_lot", numLot);
            sql.Parameters.AddWithValue("@NomHuissier", Properties.Settings.Default.NomHuissier.Trim());
            sql.Parameters.AddWithValue("@NomProcureur", Properties.Settings.Default.NomProcureur.Trim());
          
            sql.Parameters.Add(par);

            try
            {
                // On remplit la "DataTable"
                DataTable dtDossiers = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(sql);
                da.Fill(dtDossiers);



                ReportDataSource rds = new ReportDataSource();
                ReportParameter[] param = new ReportParameter[4];

                // Paramètres communs à tous les rapports
                param[0] = new ReportParameter("Compagnie", Application.CompanyName);
                param[1] = new ReportParameter("Titre", title);
                param[2] = new ReportParameter("SousTitre", " ");
                param[3] = new ReportParameter("Application", Properties.Resources.ApplicationName + " (" + Connection.ConnectApplication.GetCurrentUser() + ")");
                //param[4] = new ReportParameter("pNo_Parent");

                // On configure le "ReportDataSource"
                rds.Name = "ReportSource";
                rds.Value = dtDossiers;

                // On identifie le répertoire des rapports
                string path = Properties.Settings.Default.ReportFolder;

                // On configure le "ReportViewer"
                reportViewer1.Reset();
                reportViewer1.LocalReport.ReportPath = Path.Combine(path, report);

                if (rds.Name != null)
                    reportViewer1.LocalReport.DataSources.Add(rds);

                reportViewer1.LocalReport.SetParameters(param);

                Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ");
                formPrint.ShowDialog();
            }
            catch (Exception )
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLa liste des taxes à recevoir ne peut pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // PrintReport();
            Form_Load(null, null);
        }

        private void AfficherRapportCertificatEndos()
        {
            // On initialise les paramètres du rapport
            int numLot = Int16.Parse(tbNumLot.Text);
            //string title = "Certificat du président";
            //string report = "RapportCertificat.rdlc";

            //// On identifie la procédure stockée
            //SqlCommand sql = new SqlCommand("ps_Liste_CertificatPresident", con);

            //string title = "Certificat du président";
            //string report = "RapportEtatCompteDuGroupe.rdlc";
            string title = "Endos Certificat";
            string report = "NewRapportCertificatEndos.rdlc";

            //string pNo_Parent = "";

            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("ps_Liste_CertificatPresident", con);

            ReportViewer reportViewer1 = new ReportViewer();

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.Parameters.AddWithValue("@Id_lot", numLot);
            sql.Parameters.AddWithValue("@NomHuissier", Properties.Settings.Default.NomHuissier.Trim());
            sql.Parameters.AddWithValue("@NomProcureur", Properties.Settings.Default.NomProcureur.Trim());
          
            sql.Parameters.Add(par);

            try
            {
                // On remplit la "DataTable"
                DataTable dtDossiers = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(sql);
                da.Fill(dtDossiers);



                ReportDataSource rds = new ReportDataSource();
                ReportParameter[] param = new ReportParameter[4];

                // Paramètres communs à tous les rapports
                param[0] = new ReportParameter("Compagnie", Application.CompanyName);
                param[1] = new ReportParameter("Titre", title);
                param[2] = new ReportParameter("SousTitre", " ");
                param[3] = new ReportParameter("Application", Properties.Resources.ApplicationName + " (" + Connection.ConnectApplication.GetCurrentUser() + ")");
                //param[4] = new ReportParameter("pNo_Parent");

                // On configure le "ReportDataSource"
                rds.Name = "ReportSource";
                rds.Value = dtDossiers;

                // On identifie le répertoire des rapports
                string path = Properties.Settings.Default.ReportFolder;

                // On configure le "ReportViewer"
                reportViewer1.Reset();
                reportViewer1.LocalReport.ReportPath = Path.Combine(path, report);

                if (rds.Name != null)
                    reportViewer1.LocalReport.DataSources.Add(rds);

                reportViewer1.LocalReport.SetParameters(param);

                Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ");
                formPrint.ShowDialog();
            }
            catch (Exception )
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLa liste des endos des certificats ne peut pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // PrintReport();
            Form_Load(null, null);
        }


        //void AfficherRapportCertificatsGroupesWithSubReport()
        //{
        //    ReportViewer reportViewer1 = new ReportViewer();
        //    int numLot = Int16.Parse(tbNumLot.Text);
        //    //string title = "Analyse des dossiers en recouvrement";
        //    //string report = "MainReport1.rdlc";
        //    string title = "Certificat du président";
        //    string report = "MainReportCertificatsGroupes.rdlc";
        //    // On identifie la procédure stockée
        //    SqlCommand sql = new SqlCommand("ps_Liste_GroupeCertificatByLot", con);
        //    // On identifie le paramètre de retour
        //    SqlParameter par = new SqlParameter();
        //    par.Direction = ParameterDirection.ReturnValue;

        //    // On configure les paramètres de la procédure stockée
        //    sql.CommandType = CommandType.StoredProcedure;
        //    sql.Parameters.AddWithValue("@Id_lot", numLot);
        //    sql.Parameters.Add(par);

        //    try
        //    {
        //        // On remplit la "DataTable"
        //        DataTable dtDossiers = new DataTable();
        //        SqlDataAdapter da = new SqlDataAdapter(sql);
        //        da.Fill(dtDossiers);



        //        ReportDataSource rds = new ReportDataSource();
        //        ReportParameter[] param = new ReportParameter[5];

        //        // Paramètres communs à tous les rapports
        //        param[0] = new ReportParameter("Compagnie", Application.CompanyName);
        //        param[1] = new ReportParameter("Titre", title);
        //        param[2] = new ReportParameter("SousTitre", " ");
        //        param[3] = new ReportParameter("Application", Properties.Resources.ApplicationName + " (" + Connection.ConnectApplication.GetCurrentUser() + ")");
        //        param[4] = new ReportParameter("pNo_Parent");

        //        // On configure le "ReportDataSource"
        //        rds.Name = "ReportSource";
        //        rds.Value = dtDossiers;

        //        // On identifie le répertoire des rapports
        //        string path = Properties.Settings.Default.ReportFolder;

        //        // On configure le "ReportViewer"
        //        reportViewer1.Reset();
        //        reportViewer1.LocalReport.ReportPath = Path.Combine(path, report);

        //        if (rds.Name != null)
        //            reportViewer1.LocalReport.DataSources.Add(rds);

        //        reportViewer1.LocalReport.SetParameters(param);
        //        //reportViewer1.LocalReport.Refresh();
        //        //Form formPrint = new FormPreviewReport(reportViewer1);
        //        //formPrint.ShowDialog();
        //        //reportViewer1.RefreshReport();
        //        //Form formPrint = new FormPreviewReport(dtDossiers, report, title, string.Format("Lot du {0:dd-MM-yyyy} ({1})", dtpReference.Value, ntbNumero.Value));
        //        DataTable dtDetail = RetournerDataTableSubreport("ps_Liste_CertificatPresident");
        //        //DataTable dtGroupe = RetournerDataTable("ps_Liste_GroupeAnalyse");
        //        //DataTable dtNote = RetournerDataTable("ps_ListeNote");


        //        Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ", dtDetail);
        //        formPrint.ShowDialog();
        //    }

        //    catch
        //    {
        //        MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLa liste comparative des adresses ne peut pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        //        return;
        //    }
        //}


        DataTable RetournerDataTableSubreport(string _procedureStoquee)
        {
            int numLot = Int16.Parse(tbNumLot.Text);


            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand(_procedureStoquee, con);
            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.Parameters.AddWithValue("@Id_lot", numLot);
            //sql.Parameters.AddWithValue("@No_Dossier",No_Dossier);
            sql.Parameters.Add(par);

            // On remplit la "DataTable"
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(sql);
            da.Fill(dt);
            return dt;

        }

        private void AfficherRapportCertificatReg()
        {
            // On initialise les paramètres du rapport
            int numLot = Int16.Parse(tbNumLot.Text);
            //string title = "Certificat du président";
            //string report = "RapportCertificat.rdlc";

            //// On identifie la procédure stockée
            //SqlCommand sql = new SqlCommand("ps_Liste_CertificatPresident", con);

            //string title = "Certificat du président";
            //string report = "RapportEtatCompteDuGroupe.rdlc";
            string title = "Certificat du président";
            string report = "MainReportCertificatsGroupes.rdlc";

            //string pNo_Parent = "";
            
            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("ps_Liste_CertificatPresident", con);

            ReportViewer reportViewer1 = new ReportViewer();

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.Parameters.AddWithValue("@Id_lot", numLot);
            sql.Parameters.AddWithValue("@NomHuissier", Properties.Settings.Default.NomHuissier.Trim());
            sql.Parameters.AddWithValue("@NomProcureur", Properties.Settings.Default.NomProcureur.Trim());
          
            sql.Parameters.Add(par);

            try
            {
                // On remplit la "DataTable"
                DataTable dtDossiers = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(sql);
                da.Fill(dtDossiers);



                ReportDataSource rds = new ReportDataSource();
                ReportParameter[] param = new ReportParameter[5];

                // Paramètres communs à tous les rapports
                param[0] = new ReportParameter("Compagnie", Application.CompanyName);
                param[1] = new ReportParameter("Titre", title);
                param[2] = new ReportParameter("SousTitre", " ");
                param[3] = new ReportParameter("Application", Properties.Resources.ApplicationName + " (" + Connection.ConnectApplication.GetCurrentUser() + ")");
                param[4] = new ReportParameter("pNo_Parent");

                // On configure le "ReportDataSource"
                rds.Name = "ReportSource";
                rds.Value = dtDossiers;

                // On identifie le répertoire des rapports
                string path = Properties.Settings.Default.ReportFolder;

                // On configure le "ReportViewer"
                reportViewer1.Reset();
                reportViewer1.LocalReport.ReportPath = Path.Combine(path, report);

                if (rds.Name != null)
                    reportViewer1.LocalReport.DataSources.Add(rds);

                reportViewer1.LocalReport.SetParameters(param);

                Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ");
                formPrint.ShowDialog();
            }
            catch
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLa liste comparative des adresses ne peut pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // PrintReport();
            Form_Load(null, null);

        }

        protected override void CreateSQLCommand(SqlDataAdapter adapteur)
        {
            SqlParameterCollection sqlPC;

            if (adapteur == dataAdapter)
            {
                // On identifie la procédure stockée - INSERT
                // vide

                // On configure les paramètres - INSERT
                // vide

                // On identifie la procédure stockée - UPDATE
                dataAdapter.UpdateCommand = new SqlCommand("AnalyseCertificat_Update", con);
                dataAdapter.UpdateCommand.CommandType = CommandType.StoredProcedure;

                // On configure les paramètres - UPDATE
                sqlPC = dataAdapter.UpdateCommand.Parameters;
                sqlPC.Add(new SqlParameter("@Id_lot", SqlDbType.Int, 0, "Id_lot"));
                sqlPC.Add(new SqlParameter("@Statut", SqlDbType.VarChar, 7, "Statut"));

                // On identifie la procédure stockée - DELETE
                // vide

                // On configure les paramètres - DELETE
                // vide
            }
        }
    }
}
