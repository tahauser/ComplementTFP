using CGTSIM.Abstraite;
using CGTSIM.Concrete;
using CGTSIM.Entite;
using CustomLibrary;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tracking;
using ZetPDF.Pdf;
using ZetPDF.Pdf.IO;

namespace CGTSIM
{
    public partial class FormAnalyseDossierRecouvrement : FormChild
    {
        string defaultQuery, defaultWhere, defaultOrder;
        private IRemoteViewAdressage remoteViewAdressage;
        private CheckBox HeaderCheckBox = null;
        private bool IsHeaderCheckBoxClicked = false;

        public FormAnalyseDossierRecouvrement()
        {
            InitializeComponent();
            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On fixe la grandeur minimum de la fenêtre, si différente de "FormChild"
            MinimumSize = Size;

            remoteViewAdressage = new RemoteViewAdressage();

            // On charge les évènements du formulaire
            Load += new System.EventHandler(Form_Load);

        }

        private void Form_Load(object sender, EventArgs e)
        {
            // On crée la connexion
             con = Connection.ConnectApplication.CreateConnection(false);

             // On lie la table au "DataGridView"
             dataTable = new DataTable(); 
             dataTable = remoteViewAdressage.RetournerDataTableFromListeAnalyse();
             grdChild.DataSource = dataTable; 
             grdChild.AutoGenerateColumns = false;

             // On initialise le pointeur de la table
             position = (dataTable.Rows.Count == 0 ? -1 : 0);

             // On affiche la première ligne de la table et on rafraîchit le "DataGridView" enfant
             RefreshForm();
            
            // On ouvre la table
             dataAdapter = new SqlDataAdapter("", con);
           
            //grdChild.Columns["Code_postal"].Width = 75;
            //grdChild.Columns["Anc_code_ecole"].Width = 75;
            //grdChild.Columns["Stat"].Width = 75;

            // On désactive le tri par colonne du "DataGridView"
            foreach (DataGridViewColumn column in grdChild.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;

            //AddHeaderCheckBox();
 //           HeaderCheckBox.MouseClick += new MouseEventHandler(HeaderCheckBox_MouseClick);


            //RefreshDetail();
            //grdDetail.Columns["chk"].Width = 20;
            //try
            //{
            //    grdDetail.Columns["No_Dossier"].Width = 100;
            //    grdDetail.Columns["Adr_Civique"].Width = 350;
            //    grdDetail.Columns["Proprio"].Width = 150;
            //}
            //catch (Exception ee)
            //{
            //    MessageBox.Show(ee.Message);
            //}
            // On ajuste les colonnes du "DataGridView" (grdDetail)
            // vide

            // On désactive le tri par colonne du "DataGridView" (grdDetail)
            // vide

            // On ajoute les gestionnaires d'évènements du "DataGridView" enfant
            // vide

#if DEBUG
            WaitWindow.Set("Loaded");
#endif
        }

        private void AddHeaderCheckBox()
        { //https://www.youtube.com/watch?v=Xk6Xrr6bL3I
            HeaderCheckBox = new CheckBox()
            {
                Size = new Size(15,15),
            };
            this.grdDetail.Controls.Add(HeaderCheckBox);
        }

        private void HeaderCheckBoxClick(CheckBox HCB)
        {
            IsHeaderCheckBoxClicked = true;
            foreach (DataGridViewRow row in grdDetail.Rows)
            {
                ((DataGridViewCheckBoxCell)row.Cells["chk"]).Value = HCB.Checked;

            }

            grdDetail.RefreshEdit();
            IsHeaderCheckBoxClicked = false;
        }

        private void HeaderCheckBox_MouseClick(object sender, MouseEventArgs e)
        { 
            HeaderCheckBoxClick((CheckBox)sender);
        }

        private void LoadDataTable()
        {
            // On charge le "DataAdapter" dans une table locale
            dataTable = new DataTable();
            dataAdapter.FillSchema(dataTable, SchemaType.Source);
            dataAdapter.Fill(dataTable);

            // On ajoute les colonnes temporaires
            // vide

            // On met à jour colonnes temporaires
            UpdateColonne(dataAdapter);

            // On lie la table au "DataGridView"
            grdChild.DataSource = dataTable;
            grdChild.AutoGenerateColumns = false;

            // On initialise le pointeur de la table
            position = (dataTable.Rows.Count == 0 ? -1 : 0);

            // On affiche la première ligne de la table et on rafraîchit le "DataGridView" enfant
            RefreshForm();
        }

        private void UpdateColonne(SqlDataAdapter adapteur)
        {
        }

        private void UpdateCompteur()
        {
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
                dtpAvisRappelDu.Value = (DateTime)dr["Avis_debut"];
                dtpAvisRappelAu.Value = (DateTime)dr["Avis_Fin"];
                dtpNoteDeb.Value = (DateTime)dr["Note"];
                tbNumLot.Text = dr["Id_Lot"].ToString();
            }

            // On rafraichît les données des tables enfants
            RefreshDetail();
        }


        //protected override void CreateSQLCommand(SqlDataAdapter adapteur)
        //{
        //    SqlParameterCollection sqlPC;

        //    if (adapteur == dataAdapter)
        //    {
        //        // On identifie la procédure stockée - INSERT
        //        // vide

        //        // On configure les paramètres - INSERT
        //        // vide

        //        // On identifie la procédure stockée - UPDATE
        //        dataAdapter.UpdateCommand = new SqlCommand("AnalyseSolde_Update", con);
        //        dataAdapter.UpdateCommand.CommandType = CommandType.StoredProcedure;

        //        // On configure les paramètres - UPDATE
        //        sqlPC = dataAdapter.UpdateCommand.Parameters;
        //        sqlPC.Add(new SqlParameter("@Id_lot", SqlDbType.Int, 0, "Id_lot"));
        //        sqlPC.Add(new SqlParameter("@Date_reference", SqlDbType.Date, 0, "Date_reference"));
        //        sqlPC.Add(new SqlParameter("@Etat", SqlDbType.VarChar, 8, "Etat"));

        //        // On identifie la procédure stockée - DELETE
        //        // vide

        //        // On configure les paramètres - DELETE
        //        // vide
        //    }
        //    else if (adapteur == detailAdapter)
        //    {
        //        // On identifie la procédure stockée - INSERT
        //        // vide

        //        // On configure les paramètres - INSERT
        //        // vide

        //        // On identifie la procédure stockée - UPDATE
        //        // vide

        //        // On configure les paramètres - UPDATE
        //        // vide

        //        // On identifie la procédure stockée - DELETE
        //        detailAdapter.DeleteCommand = new SqlCommand("AnalyseSoldeDetail_Delete", con);
        //        detailAdapter.DeleteCommand.CommandType = CommandType.StoredProcedure;

        //        // On configure les paramètres - DELETE
        //        sqlPC = detailAdapter.DeleteCommand.Parameters;
        //        sqlPC.Add(new SqlParameter("@Id_lot", SqlDbType.Int, 0, "Id_lot"));
        //        sqlPC.Add(new SqlParameter("@No_dossier", SqlDbType.VarChar, 12, "No_dossier"));
        //    }
        //}
        protected override void RefreshTable(DataRow dr)
        {
            //// On rafraîchit les données de la table à partir du formulaire
            //dr["Code_cs"] = cboCodeCS.SelectedValue;
            //dr["Code_ecole"] = txtCodeEcole.Text;
            //dr["Code_bat"] = txtCodeBatisse.Text;
            //dr["Nom_ecole"] = txtNom.Text;
            //dr["Code_postal"] = txtPostal.Text == "" ? Convert.DBNull : txtPostal.Text;
            //dr["Anc_code_ecole"] = txtAncienCode.Text == "" ? Convert.DBNull : txtAncienCode.Text;
            //dr["An_scol_deb"] = (yearRangeDebut.RangeValue == null ? Convert.DBNull : yearRangeDebut.RangeValue);
            //dr["An_scol_fin"] = (yearRangeFin.RangeValue == null ? Convert.DBNull : yearRangeFin.RangeValue);

            //if (radioButton1.Checked)
            //    dr["Stat"] = (byte)1;
            //else if (radioButton2.Checked)
            //    dr["Stat"] = (byte)2;
            //else
            //    dr["Stat"] = (byte)0;
        }

        protected override void AjouterLigne()
        {
            // On ouvre le fichier texte
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = CGTSIM.Properties.Settings.Default.TempDir;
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
            //Dictionary<string, TypeUnite> a = remoteViewAdressage.RetournerTypeUniteDic();
            //DataTable dt = remoteViewAdressage.RetournerDataTableFromRvAnalyse("0504059883");
            
            //con = Connection.ConnectApplication.CreateConnection(false);
            //// On identifie la procédure stockée
            //SqlCommand sql1 = new SqlCommand("Extraction_Test", con);

            //// On configure les paramètres de la commande SQL
            //sql1.CommandType = CommandType.StoredProcedure;
            //sql1.CommandTimeout = 480;

            //// On identifie le paramètre de retour
            //SqlParameter par1 = new SqlParameter();
            //par1.Direction = ParameterDirection.ReturnValue;

            //// On configure les paramètres de la procédure stockée
            ////sql1.Parameters.AddWithValue("@lcDossier", "0504059883");
            //sql1.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
            //string lien =Properties.Settings.Default.LienCourant;
            //sql1.Parameters.Add(par1);

            //// On exécute la procédure stockée
            //sql1.Connection.Open();
            //SqlDataReader r = sql1.ExecuteReader();
            //int l = 0;
            //while (r.Read())
            //{
            //    l++;
            //}
            /**************/
            bool annulerLot = false;

            // On vérifie si le dernier lot est traité
            if (position >= 0 && dataTable.Rows[0]["Statut"].ToString() == "Courant")
            {
                if (MessageBox.Show("Le dernier lot n'a pas été imprimé.\r\nDésirez-vous l'annuler?", Application.ProductName + " - Avertissement", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
                    return;

                annulerLot = true;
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

           // Int32 count = remoteViewAdressage.CreationLotAvecDetail(dtDossier, dtpNoteDeb.Value);
            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("Extraction_Analyse", con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 480;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.Parameters.AddWithValue("@DossierTable", dtDossier);
            sql.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
            sql.Parameters.AddWithValue("@ldAvis", dtpNoteDeb.Value);
            sql.Parameters.Add(par);
            //sql.Parameters[0].SqlDbType = SqlDbType.Structured;
            // On exécute la procédure stockée
            sql.Connection.Open();
            sql.ExecuteScalar();
            sql.Connection.Close();
            sql.Dispose();

            // On doit forcer la fermeture de la fenêtre avant de continuer
            WaitWindow.Clear();

            // On vérifie si la procédure stockée a retourné une erreur
            if ((int)par.Value > 0)
            {
                MessageBox.Show(string.Format("Une erreur {0} a été signalé par le serveur SQL.\r\nLe traitement ne peut être complété.", par.Value), Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (annulerLot)
            {
                // On met à jour le statut du lot
                dataTable.Rows[0]["Statut"] = "Annulé";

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
            string selectString = string.Format("SELECT NO_DOSSIER, Adr_civique, Proprio FROM Dossier WHERE Id_lot = {0} ORDER BY No_dossier", dataTable.Rows[position]["Id_lot"]);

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

        void ShowMainReport1WithSubReport()
        {
            ReportViewer reportViewer1 = new ReportViewer();
            int numLot = Int16.Parse(tbNumLot.Text);
            string title = "Analyse des dossiers en recouvrement";
            string report = "MainReport1.rdlc";

            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("ps_Liste_AnalyseDossiersEnRecouvrement", con);
            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.Parameters.AddWithValue("@Id_lot", numLot);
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
                param[4] = new ReportParameter("No_dossier");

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
                //reportViewer1.LocalReport.Refresh();
                //Form formPrint = new FormPreviewReport(reportViewer1);
                //formPrint.ShowDialog();
                //reportViewer1.RefreshReport();
                //Form formPrint = new FormPreviewReport(dtDossiers, report, title, string.Format("Lot du {0:dd-MM-yyyy} ({1})", dtpReference.Value, ntbNumero.Value));
                DataTable dtAnalyse = RetournerDataTableSubreport("ps_Liste_AnalyseDossiersEnRecouvrement");
                DataTable dtGroupe = RetournerDataTableSubreport("ps_Liste_GroupeAnalyse");
                DataTable dtNote = RetournerDataTableSubreport("ps_ListeNote");


                Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ", dtAnalyse, dtGroupe, dtNote);
                formPrint.ShowDialog();
            }

            catch
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLa liste comparative des adresses ne peut pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
        }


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

        protected override void Imprimer()
        {
            int numLot = Int16.Parse(tbNumLot.Text);
            
            if (cbChoixImpression.SelectedIndex == 2)
            { 
                ShowMainReport1WithSubReport();
            }
            else
                if (cbChoixImpression.SelectedIndex == 0)
                {
                    ShowReportAdresse();
                }
                else
                    if (cbChoixImpression.SelectedIndex == 1)
                    {
                        ShowMainReport2WithSubReport();
                    }

            
            ////https://www.youtube.com/watch?v=7AvCaq7a1fc
            ////string title = "Liste des notes au dossier";
            ////string report = "RapportNoteTest.rdlc";

            ////// On identifie la procédure stockée
            ////SqlCommand sql = new SqlCommand("ps_ListeNote", con);

            //string title = "Main Report";
            //string report = "MainReport1.rdlc";

            //// On identifie la procédure stockée
            //SqlCommand sql = new SqlCommand("ps_Liste_AnalyseDossiersEnRecouvrement", con);


            //// On identifie le paramètre de retour
            //SqlParameter par = new SqlParameter();
            //par.Direction = ParameterDirection.ReturnValue;
            
            
            
            //// On configure les paramètres de la procédure stockée
            //sql.CommandType = CommandType.StoredProcedure;
            //sql.Parameters.AddWithValue("@Id_lot", numLot);
            //sql.Parameters.Add(par);

            //try
            //{
            //    // On remplit la "DataTable"
            //    DataTable dt = new DataTable();
            //    SqlDataAdapter da = new SqlDataAdapter(sql);
            //    da.Fill(dt);

            //    //Form formPrint = new FormPreviewReport(dt, report, title, string.Format("Lot du {0:dd-MM-yyyy} ({1})", dtpReference.Value, ntbNumero.Value));
                
            //    //Form formPrint = new FormPreviewReport(dt, report, title, " ");
            //    //formPrint.ShowDialog();
            //    ReportDataSource rds = new ReportDataSource();

            //    // On configure le "ReportDataSource"
            //    rds.Name = "ReportSource";
            //    rds.Value = dt;

            //    // On initialise le "ReportViewer"
            //    ReportViewer reportViewer = new ReportViewer();

            //    // On configure le "ReportViewer"
            //    string path = Properties.Settings.Default.ReportFolder;

            //    // On configure le "ReportViewer"
            //    reportViewer.Reset();
            //    reportViewer.LocalReport.ReportPath = Path.Combine(path, "MainReport1");
                
            //    if (rds.Name != null)
            //        reportViewer.LocalReport.DataSources.Add(rds);
            //    //ReportParameter[] param = new ReportParameter[5];

            //    //// Paramètres communs à tous les rapports
            //    //param[0] = new ReportParameter("Compagnie", Application.CompanyName);
            //    //param[1] = new ReportParameter("Titre", title);
            //    //param[2] = new ReportParameter("SousTitre", " ");
            //    //param[3] = new ReportParameter("Application", Properties.Resources.ApplicationName + " (" + Connection.ConnectApplication.GetCurrentUser() + ")");

            //    //reportViewer.LocalReport.SetParameters(param);
            //    //reportViewer.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(LocalReport_SubreportProcessing);
            //    reportViewer.RefreshReport();
            //}

            //catch(Exception e)
            //{
            //    MessageBox.Show(e.Message);
            //    MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLa liste comparative des adresses ne peut pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    return;
            //}

            
            //if (ntbNumero.Text == string.Empty)
            //    return;

            //Check boxes

            // On initialise les paramètres du rapport
            //1.
            //string title = "Liste comparative des adresses";
            //string report = "RapportAdresse.rdlc";

            //// On identifie la procédure stockée
            //SqlCommand sql = new SqlCommand("ps_Liste_Adresse", con);

            //2. 
            //string title = "Analyse des dossiers en recouvrement";
            //string report = "RapportAnalyseRecouvrement.rdlc";

            //// On identifie la procédure stockée
            //SqlCommand sql = new SqlCommand("ps_Liste_AnalyseDossiersEnRecouvrement", con);

            //3.
            //string title = "Liste des notes au dossier";
            //string report = "RapportNotesAuDossier.rdlc";

            //// On identifie la procédure stockée
            //SqlCommand sql = new SqlCommand("ps_ListeNote", con);


            //string title = "Liste des regroupements";
            //string report = "RapportGroupeAnalyseRecouvrement.rdlc";

            //// On identifie la procédure stockée
            //SqlCommand sql = new SqlCommand("ps_Liste_GroupeAnalyse", con);

            // On identifie le paramètre de retour
            //SqlParameter par = new SqlParameter();
            //par.Direction = ParameterDirection.ReturnValue;
            
            //// On configure les paramètres de la procédure stockée
            //sql.CommandType = CommandType.StoredProcedure;
            //sql.Parameters.AddWithValue("@Id_lot", numLot);
            //sql.Parameters.Add(par);

            //try
            //{
            //    // On remplit la "DataTable"
            //    DataTable dt = new DataTable();
            //    SqlDataAdapter da = new SqlDataAdapter(sql);
            //    da.Fill(dt);

            //    //Form formPrint = new FormPreviewReport(dt, report, title, string.Format("Lot du {0:dd-MM-yyyy} ({1})", dtpReference.Value, ntbNumero.Value));
            //    Form formPrint = new FormPreviewReport(dt, report, title, " ");
            //    formPrint.ShowDialog();
            //}

            //catch
            //{
            //    MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLa liste comparative des adresses ne peut pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    return;
            //}

           // PrintReport();
            Form_Load(null, null);
        }

        private void ShowMainReport2WithSubReport()
        {
            ReportViewer reportViewer1 = new ReportViewer();
            int numLot = Int16.Parse(tbNumLot.Text);
            string title = "Analyse des dossiers en recouvrement";
            string report = "MainReport2.rdlc";

            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("ps_Liste_AnalyseDossiersEnRecouvrement", con);
            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.Parameters.AddWithValue("@Id_lot", numLot);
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
                param[4] = new ReportParameter("No_dossier");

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
                DataTable dtAnalyse = RetournerDataTableSubreport("ps_Liste_AnalyseDossiersEnRecouvrement");
                DataTable dtGroupe = RetournerDataTableSubreport("ps_Liste_GroupeAnalyse");
                //DataTable dtNote = RetournerDataTableSubreport("ps_ListeNote");


                Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ", dtAnalyse, dtGroupe, null);
                formPrint.ShowDialog();
            }

            catch
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLa liste comparative des adresses ne peut pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
        }

        private void ShowReportAdresse()
        {
            // On initialise les paramètres du rapport
            int numLot = Int16.Parse(tbNumLot.Text);
            string title = "Liste comparative des adresses";
            string report = "RapportAdresse.rdlc";

            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("ps_Liste_Adresse", con);
                       
            ReportViewer reportViewer1 = new ReportViewer();
           
            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.Parameters.AddWithValue("@Id_lot", numLot);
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
                param[4] = new ReportParameter("No_dossier");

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

        //private void LocalReport_SubreportProcessing(object sender, SubreportProcessingEventArgs e)
        //{
        //    var ID = Convert.ToInt32(e.Parameters[0].Values[0]);
        //    //var employeegroup = Employees.FindAll(x => x.ID == ID);
        //    //if (e.ReportPath == "EmployeeDetails")
        //    //{
        //    //    var employeeDetails = new ReportDataSource() { Name = "Employee_DS", Value = employeegroup };
        //    //    e.DataSources.Add(employeeDetails);
        //    //} 
        //}


/********************/

        private void PrintReport()
        {
            int numLot = Int16.Parse(tbNumLot.Text);
            string sqlCommand, reportName, rptSource, waitMessage, title ;
            byte[] bytes1 = null, bytes2 = null, bytes3 = null;

            // On crée la liste des CS sélectionnées
            //StringBuilder sb = new StringBuilder("(");

            //foreach (DataRowView dr in listBox.SelectedItems)
            //    sb.Append(string.Format("\'{0}\',", dr["Abrege"]));

            //sb.Remove(sb.Length - 1, 1);	        // On enlève la dernière virgule
            //sb.Append(sb.Length >= 1 ? ")" : "");   // On ajoute la dernière parenthèse

            //string selectedCS = sb.ToString();

            //if (selectedCS == string.Empty)
            //{
            //    MessageBox.Show("Vous devez choisir au moins une commission scolaire.", Application.ProductName + " - Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    return;
            //}

            //// On vérifie si le tableau contient des données
            //SqlCommand sqlCount = new SqlCommand(string.Format("SELECT COUNT(*) FROM dbo.DataTableau2 WHERE CS IN {0}", selectedCS), con);

            //sqlCount.Connection.Open();
            //object result = sqlCount.ExecuteScalar();
            //sqlCount.Connection.Close();
            //sqlCount.Dispose();

            //if (result != DBNull.Value && (int)result == 0)
            //{
            //    MessageBox.Show("Aucune donnée disponible pour la sélection courante.", Application.ProductName + " - Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    return;
            //}
            string deviceInfo = "<DeviceInfo>" +
                                "  <EmbedFonts>None</EmbedFonts>" +
                                "</DeviceInfo>";

            // On crée les trois tableaux
            for (int x = 1; x <= 3; x++)
            {
                switch (x)
                {
                    case 1:
                        sqlCommand = "ps_ListeNote";
                        //reportName = "RapportNotesAuDossier.rdlc";
                        reportName = "RapportNoteTest.rdlc";
                        rptSource = "ReportSource";
                        title = "Liste des notes au dossier";
                        waitMessage = "Création - Notes au dossier";
                        
                        break;

                    case 2:
                        sqlCommand = "ps_Liste_AnalyseDossiersEnRecouvrement";
                        reportName = "RapportAnalyseRecouvrement.rdlc";
                        rptSource = "ReportSource";
                        title = "Analyse des dossiers en recouvrement";
                        waitMessage = "Création - Analyse des dossiers en recouvrement";
                        break;

                    default:
                        sqlCommand = "ps_Liste_GroupeAnalyse";
                        reportName = "RapportGroupeAnalyseRecouvrement.rdlc";
                        rptSource = "ReportSource";
                        title = "Liste des regroupements";
                        waitMessage = "Création - Regroupement";
                        break;
                }

                // On identifie la procédure stockée
                SqlCommand sql = new SqlCommand(sqlCommand, con);

                // On identifie le paramètre de retour
                SqlParameter par = new SqlParameter();
                par.Direction = ParameterDirection.ReturnValue;

                // On configure les paramètres de la procédure stockée
                //sql.CommandType = CommandType.StoredProcedure;
                //sql.Parameters.AddWithValue("@CS", selectedCS);
                //sql.Parameters.Add(par);

                sql.CommandType = CommandType.StoredProcedure;
                sql.Parameters.AddWithValue("@Id_lot", numLot);
                sql.Parameters.Add(par);

                // On initialise le "DataTable"
                DataTable dt = new DataTable();

                try
                {
                    // On remplit la "DataTable"
                    dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(sql);
                    da.Fill(dt);
                }

                catch
                {
                    MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLes rapports ne peuvent pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                //                if (MessageBox.Show("Désirez-vous visualiser les tableaux avant la production PDF?", Application.ProductName + " - Rapport", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                //                {
                //                    Form formPrint = new FormPreviewReport(dt, reportName, rptSource);
                //                    formPrint.ShowDialog();
                //                }

                // On définit les propriétés du rapport
                ReportDataSource rds = new ReportDataSource();

                // On configure le "ReportDataSource"
                rds.Name = rptSource;
                rds.Value = dt;

                // On initialise le "ReportViewer"
                ReportViewer reportViewer = new ReportViewer();

                // On configure le "ReportViewer"
                reportViewer.Reset();
                reportViewer.LocalReport.ReportPath = Path.Combine(CGTSIM.Properties.Settings.Default.ReportFolder, reportName);

                if (rds.Name != null)
                    reportViewer.LocalReport.DataSources.Add(rds);
                ReportParameter[] param = new ReportParameter[4];

                // Paramètres communs à tous les rapports
                param[0] = new ReportParameter("Compagnie", Application.CompanyName);
                param[1] = new ReportParameter("Titre", title);
                param[2] = new ReportParameter("SousTitre", " ");
                param[3] = new ReportParameter("Application", Properties.Resources.ApplicationName + " (" + Connection.ConnectApplication.GetCurrentUser() + ")");
                
                reportViewer.LocalReport.SetParameters(param);
                
                reportViewer.RefreshReport();
               
                //string title = "";
                //string subTitle = "";
                //Form formPrint = new FormPreviewReport(dt, reportName, rptSource);
                //formPrint.ShowDialog();
                WaitWindow.Set(waitMessage, WaitWindow.Action.NoWaitStayUp);
                
                switch (x)
                {
                    case 1:
                        //try
                        //{
                            bytes1 = reportViewer.LocalReport.Render("PDF",deviceInfo);
                        //}
                        //catch (Exception e)
                        //{ 
                        //    int f = 1; }
                        break;
                    case 2:
                        bytes2 = reportViewer.LocalReport.Render("PDF", deviceInfo);
                        break;
                    default:
                        bytes3 = reportViewer.LocalReport.Render("PDF", deviceInfo);
                        break;
                }

                WaitWindow.Clear();
            }


            string outputFile;

            // On demande le nom du fichier final
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = "PDF (*.pdf)|*.pdf";
            saveFileDialog.RestoreDirectory = true;
            saveFileDialog.FileName = "AnalyseFinale.pdf";
            saveFileDialog.AddExtension = true;
            saveFileDialog.DefaultExt = "pdf";
            saveFileDialog.InitialDirectory = Properties.Settings.Default.DefaultDir;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
                outputFile = saveFileDialog.FileName;
            else
                return;

            // On identifie le répertoire temporaire
            string tempDir = Properties.Settings.Default.TempDir;

            FileStream fs;

            // On produit les fichiers PDF temporaires
            string file2 = Path.Combine(tempDir, "RapportAnalyseRecouvrement.pdf");
            fs = new FileStream(file2, FileMode.Create);
            fs.Write(bytes2, 0, bytes2.Length);
            fs.Close();

            string file1 = Path.Combine(tempDir, "RapportNotesAuDossier.pdf");
            fs = new FileStream(file1, FileMode.Create);
            fs.Write(bytes1, 0, bytes1.Length);
            fs.Close();

            string file3 = Path.Combine(tempDir, "RapportGroupeAnalyseRecouvrement.pdf");
            fs = new FileStream(file3, FileMode.Create);
            fs.Write(bytes3, 0, bytes3.Length);
            fs.Close();

            // On ouvre les trois fichiers temporaires
            PdfDocument inputDoc1 = PdfReader.Open(file1, PdfDocumentOpenMode.Import);
            PdfDocument inputDoc2 = PdfReader.Open(file2, PdfDocumentOpenMode.Import);
            PdfDocument inputDoc3 = PdfReader.Open(file3, PdfDocumentOpenMode.Import);

            // On crée le fichier final
            PdfDocument outputDoc = new PdfDocument();

            // On extrait le nombre de page
            int count = inputDoc1.PageCount;
            int g=0;
            //if (inputDoc2.Pages.Elements.ContainsKey("06-04067910"))  g++;
            List<int> listNbPage = new List<int>() { inputDoc1.PageCount, inputDoc2.PageCount, inputDoc3.PageCount };
            count = listNbPage.OrderByDescending(x=>x).First();
            for (int x = 0; x < count; x++)
            {
                // On récupère la page [x] de chacun des documents
                // On ajoute les trois pages au document final
                if (x < inputDoc1.PageCount) { PdfPage page1 = inputDoc1.Pages[x]; page1 = outputDoc.AddPage(page1);}
                if (x < inputDoc2.PageCount) { PdfPage page2 = inputDoc2.Pages[x]; page2 = outputDoc.AddPage(page2);}
                if (x < inputDoc3.PageCount) { PdfPage page3 = inputDoc3.Pages[x]; page3 = outputDoc.AddPage(page3);}

            }

            // On sauvegarde le document final
            outputDoc.Save(outputFile);

            // On ouvre le fichier final
            Process.Start(outputFile);

            // On déselectionne tout
            //listBox.ClearSelected();
        }
/*******************/




    }
}
