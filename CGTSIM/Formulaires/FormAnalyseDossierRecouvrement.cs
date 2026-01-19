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
        //string defaultQuery, defaultWhere, defaultOrder;
        private IRemoteViewAdressage remoteViewAdressage;
        private readonly IAffichageRapport affichageRapport;

        public FormAnalyseDossierRecouvrement()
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
            // On crée la connexion
             con = Connection.ConnectApplication.CreateConnection(false);

             // On lie la table au "DataGridView"
             dataTable = new DataTable(); 
             dataTable = remoteViewAdressage.RetournerDataTableFromListeAnalyse();

             // On ouvre la table
             dataAdapter = new SqlDataAdapter("SELECT Id_Lot, Avis_Debut, Avis_Fin, Note, Statut FROM Analyse ORDER BY Id_Lot Desc", con);

             // On construit les commandes SQL
             CreateSQLCommand(dataAdapter);


             grdChild.DataSource = dataTable; 
             grdChild.AutoGenerateColumns = false;

             // On initialise le pointeur de la table
             position = (dataTable.Rows.Count == 0 ? -1 : 0);

             // On affiche la première ligne de la table et on rafraîchit le "DataGridView" enfant
             RefreshForm();
            
            // On ouvre la table
            // dataAdapter = new SqlDataAdapter("", con);

            // On ajuste les colonnes du "DataGridView"
            grdChild.Columns["Id_Lot"].HeaderText = "Numéro";
            grdChild.Columns["Avis_Debut"].HeaderText = "Avis - Début";
            grdChild.Columns["Avis_Fin"].HeaderText = "Avis - Fin";
            grdChild.Columns["Note"].HeaderText = "Note - Début";
            grdChild.Columns["Statut"].HeaderText = "Statut";

            // On désactive le tri par colonne du "DataGridView"
            foreach (DataGridViewColumn column in grdChild.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;

#if DEBUG
            WaitWindow.Set("Loaded");
#endif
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
                lblStatut.Text = dr["Statut"].ToString();
            }

            // On rafraichît les données des tables enfants
            RefreshDetail();
        }
                
        protected override void RefreshTable(DataRow dr)
        {
            // On rafraîchit les données de la table à partir du formulaire
            dr["Avis_debut"] = dtpAvisRappelDu.Value;
            dr["Avis_Fin"] = dtpAvisRappelAu.Value;
            dr["Note"] = dtpNoteDeb.Value;
            //dr["Statut"] = label6.Text;
        }

        protected override void AjouterLigne()
        {
            // On ouvre le fichier texte
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = Path.GetTempPath();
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

            // On vérifie si le dernier lot est traité
            if (position >= 0 && dataTable.Rows[0]["Statut"].ToString().Trim() == "Courant")
            {
                if (MessageBox.Show("Avez-vous terminé l'impression du dernier lot?.\r\nDésirez-vous le cloturer?", Application.ProductName + " - Avertissement", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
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

            Int32 count = remoteViewAdressage.CreationLot_RecouvrementDossier(dtDossier, dtpNoteDeb.Value);
            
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
            string selectString = string.Format("SELECT NO_DOSSIER, Adr_civique, Proprio FROM Dossier WHERE Id_lot = {0} ORDER BY No_dossier",(dataTable.Rows.Count==0? 0: dataTable.Rows[position]["Id_lot"])  );

            if (detailAdapter == null)
            {
                // On ouvre la table enfant
                detailAdapter = new SqlDataAdapter(selectString, con);

                // On construit les commandes SQL
                CreateSQLCommand(detailAdapter);
            }
            else
                // On rafraîchit la table enfant
                detailAdapter.SelectCommand = new SqlCommand(selectString, con);
            // On ajuste la durée d'attente
            detailAdapter.SelectCommand.CommandTimeout = 1000;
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
            try
            {
                if (cbChoixImpression.SelectedIndex == 0)
                    affichageRapport.AfficherRapportAnalyseAvecRegroupementEtNotes(numLot);
                else
                    if (cbChoixImpression.SelectedIndex == 2)
                    affichageRapport.AfficherRapportAdresse(numLot);
                else
                        if (cbChoixImpression.SelectedIndex == 1)
                    affichageRapport.AfficherRapportAnalyseAvecRegroupement(numLot);
            }
            catch
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLa liste comparative des adresses ne peut pas s'imprimer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            
            // PrintReport();
            Form_Load(null, null);
        }
        protected override bool Sauvegarder()
        {
            if (dtpAvisRappelDu.Text == string.Empty)
                return false;
            if (dtpAvisRappelAu.Text == string.Empty)
                return false;
            if (dtpNoteDeb.Text == string.Empty)
                return false;
            // On déplace le focus avant la sauvegarde
            tabSaisie.Select();

            // On annule la sauvegarde s'il y a des erreurs de validation
            if (errTrack.HasError)
                return false;

            // On vérifie si tous les champs sont complétées
            if (!CompleteValidation())
                return false;

            try
            {
                if (newLine)
                {
                    DataRow dr = dataTable.NewRow();

                    // On copie le contenu des contrôles dans le nouveau "DataRow"
                    RefreshTable(dr);

                    // On ajoute une ligne au "DataTable"
                    dataTable.Rows.Add(dr);

                    // On met à jour les champs non saisie
                    // vide

                    // On désactive les champs en ajout seulement
                    // vide

                    // On repositionne le pointeur sur le nouvel enregistrement
                    position = dataTable.Rows.Count - 1;
                }
                else
                {
                    // On met à jour la ligne du "DataTable"
                    if (position > -1)
                        RefreshTable(dataTable.Rows[position]);
                }

                // On met à jour la base de données
                UpdateDatabase();

                // On repositionne le pointeur dans la grille et on rafraîchit le "toolStrip"
                int column = (grdChild.CurrentCell == null ? 0 : grdChild.CurrentCell.ColumnIndex);

                grdChild.CurrentCell = grdChild[column, position];
                DisplayPosition();

                // On rafraîchit le formulaire et les boutons
                RefreshRibbonButtons(false);
                RefreshForm();

                // On désactive les colonnes en ajout seulement
                // vide
            }

#if DEBUG
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, System.Windows.Forms.Application.ProductName + " - Exception", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
#else
			catch
			{
				throw;
			}
#endif

            return true;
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
                dataAdapter.UpdateCommand = new SqlCommand("AnalyseRecouvrement_Update", con);
                dataAdapter.UpdateCommand.CommandType = CommandType.StoredProcedure;

                // On configure les paramètres - UPDATE
                sqlPC = dataAdapter.UpdateCommand.Parameters;
                sqlPC.Add(new SqlParameter("@Id_lot", SqlDbType.Int, 0, "Id_lot"));
                sqlPC.Add(new SqlParameter("@Statut", SqlDbType.VarChar, 7, "Statut"));
                sqlPC.Add(new SqlParameter("@debAvis", SqlDbType.Date, 0, "Avis_Debut"));
                sqlPC.Add(new SqlParameter("@finAvis", SqlDbType.Date, 0, "Avis_Fin"));
                sqlPC.Add(new SqlParameter("@noteDeb", SqlDbType.Date, 0, "Note"));
                // On identifie la procédure stockée - DELETE
                // vide

                // On configure les paramètres - DELETE
                // vide
            }
        }

    }
}
