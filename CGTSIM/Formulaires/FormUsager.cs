using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using CustomExtentions;
using CustomLibrary;
using Tracking;

namespace CGTSIM
{
	public partial class FormUsager : FormChild
	{
		public FormUsager()
		{
			InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);
            
            // On fixe la grandeur minimum de la fenêtre, si différente de "FormChild"
			MinimumSize = Size;

			// On charge les évènements du formulaire
			Load += new System.EventHandler(Form_Load);
		}

		private void Form_Load(object sender, EventArgs e)
		{
			// On crée la connexion
			con = Connection.ConnectApplication.CreateConnection(false);

			// On ouvre la table
			dataAdapter = new SqlDataAdapter("SELECT Code, Nom, Alias, Profil FROM Usager ORDER BY Code", con);

			// On construit les commandes SQL
			CreateSQLCommand(dataAdapter);

			// On charge la table et rafraîchit le formulaire
			LoadDataTable();

			// On crée les tables des "ComboBox"
			CreateComboBoxTable();

			// On ajuste les colonnes du "DataGridView"
            grdChild.Columns["Profil"].HeaderText = "Statut";

            grdChild.Columns["Code"].Width = 65;
			grdChild.Columns["Nom"].Width = 200;
			grdChild.Columns["Alias"].Width = 65;
			grdChild.Columns["Profil"].Width = 40;

            // On désactive le tri par colonne du "DataGridView"
			foreach (DataGridViewColumn column in grdChild.Columns)
				column.SortMode = DataGridViewColumnSortMode.NotSortable;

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

		private void CreateComboBoxTable()
		{
		}

		private void UpdateColonne(SqlDataAdapter adapteur)
		{
		}

		private void UpdateCompteur()
		{
		}

		protected override void ResetControl()
		{
			// On blanchit les champs avant une nouvelle saisie
			txtCode.Clear();
			txtNom.Clear();
			txtAlias.Clear();

			// On assigne aux champs non vide les valeurs par défaut
			radioButton1.Checked = true;

			// On réinitialise les "ComboBox"
			// vide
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
				txtCode.Text = dr["Code"].ToString();
				txtNom.Text = dr["Nom"].ToString();
				txtAlias.Text = dr["Alias"].ToString();

                if ((byte)dr["Profil"] == 1)
                    radioButton2.Checked = true;
                else if ((byte)dr["Profil"] == 2)
                    radioButton3.Checked = true;
                else
                    radioButton1.Checked = true;
            }

			// On rafraichît les données des tables enfants
			RefreshDetail();
		}

		protected override void RefreshTable(DataRow dr)
		{
			// On rafraîchit les données de la table à partir du formulaire
			dr["Code"] = txtCode.Text;
			dr["Nom"] = txtNom.Text;
            dr["Alias"] = txtAlias.Text == "" ? Convert.DBNull : txtAlias.Text;

            if (radioButton2.Checked)
                dr["Profil"] = (byte)1;
            else if (radioButton3.Checked)
                dr["Profil"] = (byte)2;
            else
                dr["Profil"] = (byte)0;
        }

		protected override void RefreshDetail()
		{
		}

		protected override bool Sauvegarder()
		{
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
					txtCode.Enabled = false;

					// On repositionne le pointeur sur le nouvel enregistrement
					position = dataTable.Rows.Count - 1;
				}
				else
				{
					// On met à jour la ligne du "DataTable"
					if (position > -1)
						RefreshTable(dataTable.Rows[position]);
				}

				// On désactive les filtres sur les "ComboBox"
				// vide

				// On met à jour la base de données
				UpdateDatabase();

                // On repositionne le pointeur dans la grille et on rafraîchit le "toolStrip"
                int column = (grdChild.CurrentCell == null ? 0 : grdChild.CurrentCell.ColumnIndex);

                grdChild.CurrentCell = grdChild[column, position];
                DisplayPosition();
				
				// On rafraîchit le formulaire et les boutons
				RefreshRibbonButtons(false);
				RefreshForm();
			}

#if DEBUG
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Application.ProductName + " - Exception", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
#else
			catch
			{
				throw;
			}
#endif

            return true;
		}

		protected override void AnnulerLigne()
		{
            // On désactive les validations pour éviter les messages d'erreur
            AutoValidate = AutoValidate.Disable;

            // On désactive les champs en ajout seulement
			txtCode.Enabled = false;

			// On désactive les filtres sur les "ComboBox"
			// vide

			// On réinitialise le "ErrorProvider"
			enhancedErrorProvider.Clear();

			// On annule les changements du "grdDetail"
			// vide

			// On appelle la classe de base
			base.AnnulerLigne();
		}

		protected override void EffacerLigne()
		{
			// On peut ajouter une validation
			base.EffacerLigne();
		}

		protected override void AjouterLigne()
		{
			// On active les champs en ajout seulement
			txtCode.Enabled = true;

			// On appelle la classe de base
			base.AjouterLigne();
		}

		protected override void CreateSQLCommand(SqlDataAdapter adapteur)
		{
			if (adapteur == dataAdapter)
			{
				// On identifie la procédure stockée - INSERT
				dataAdapter.InsertCommand = new SqlCommand("Usager_Insert", con);
				dataAdapter.InsertCommand.CommandType = CommandType.StoredProcedure;

				// On configure les paramètres - INSERT
				dataAdapter.InsertCommand.Parameters.Add(new SqlParameter("@Code", SqlDbType.Char, 8, "Code"));
				dataAdapter.InsertCommand.Parameters.Add(new SqlParameter("@Nom", SqlDbType.VarChar, 30, "Nom"));
				dataAdapter.InsertCommand.Parameters.Add(new SqlParameter("@Alias", SqlDbType.VarChar, 8, "Alias"));
				dataAdapter.InsertCommand.Parameters.Add(new SqlParameter("@Profil", SqlDbType.TinyInt, 0, "Profil"));

				// On identifie la procédure stockée - UPDATE
				dataAdapter.UpdateCommand = new SqlCommand("Usager_Update", con);
				dataAdapter.UpdateCommand.CommandType = CommandType.StoredProcedure;

				// On configure les paramètres - UPDATE
				dataAdapter.UpdateCommand.Parameters.Add(new SqlParameter("@Code", SqlDbType.Char, 8, "Code"));
				dataAdapter.UpdateCommand.Parameters.Add(new SqlParameter("@Nom", SqlDbType.VarChar, 30, "Nom"));
				dataAdapter.UpdateCommand.Parameters.Add(new SqlParameter("@Alias", SqlDbType.VarChar, 8, "Alias"));
				dataAdapter.UpdateCommand.Parameters.Add(new SqlParameter("@Profil", SqlDbType.TinyInt, 0, "Profil"));

				// On identifie la procédure stockée - DELETE
				dataAdapter.DeleteCommand = new SqlCommand("Usager_Delete", con);
				dataAdapter.DeleteCommand.CommandType = CommandType.StoredProcedure;

				// On configure les paramètres - DELETE
				dataAdapter.DeleteCommand.Parameters.Add(new SqlParameter("@Code", SqlDbType.Char, 8, "Code"));
			}
		}

		private void CodeValidating(object sender, CancelEventArgs e)
		{
			// On valide le champ "CODE"
			if (string.IsNullOrWhiteSpace(txtCode.Text))
			{
				MessageBox.Show("Le champ 'CODE' ne peut être vide.", Application.ProductName + " - Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				e.Cancel = true;
			}
            else
            {
                // On valide l'unicité de la valeur
                int count = 0;

                foreach (DataGridViewRow dr in grdChild.Rows)
                {
                    if (dr.Cells["Code"].Value.ToString().TrimEnd() == txtCode.Text)
                        count++;

                    if (count > 0)
                    {
                        MessageBox.Show("La colonne 'Code' doit être unique.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        e.Cancel = true;
                        break;
                    }
                }
            }

			// On sélectionne tout le contenu du contrôle
			txtCode.SelectAll();
			
			// Permet de bloquer certaines opérations s'il y a une erreur
			if (e.Cancel)
				errTrack.ValidationError(ErrorTracker.Action.Set);
			else
				errTrack.ValidationError(ErrorTracker.Action.Clear);
		}

		private void NameValidating(object sender, CancelEventArgs e)
		{
			// On valide le champ "NOM"
			if (string.IsNullOrWhiteSpace(txtNom.Text))
			{
				MessageBox.Show("Le champ 'NOM' ne peut être vide.", Application.ProductName + " - Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				e.Cancel = true;
			}

			// On sélectionne tout le contenu du contrôle
			txtNom.SelectAll();
			
			// Permet de bloquer certaines opérations s'il y a une erreur
			if (e.Cancel)
				errTrack.ValidationError(ErrorTracker.Action.Set);
			else
				errTrack.ValidationError(ErrorTracker.Action.Clear);
		}

	}
}
