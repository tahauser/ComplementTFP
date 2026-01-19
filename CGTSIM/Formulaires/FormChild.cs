using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using CustomLibrary;
using Handlers;
using Tracking;

namespace CGTSIM
{
	public partial class FormChild : Form, ICommon
	{
		private bool _AllowDelete = true, _AllowNew = true, _IsReadOnly = false, _IsOneToMany = false, _AsFilter = false, _AsReport = false;
		
		[Description("Indique si l'utilisateur peut effacer des enregistrement de la table.")]
		[Category("Custom")]
		[DefaultValue(true)]
		public bool AllowDelete
		{
			get { return _AllowDelete; }
			set { _AllowDelete = value; }
		}

		[Description("Indique si l'utilisateur peut ajouter des enregistrement dans la table.")]
		[Category("Custom")]
		[DefaultValue(true)]
		public bool AllowNew
		{
			get { return _AllowNew; }
			set { _AllowNew = value; }
		}

        [Description("Indique si le formulaire est en lecture seulement (consultation)")]
        [Category("Custom")]
        [DefaultValue(false)]
        public bool IsReadOnly
        {
            get { return _IsReadOnly; }
            set { _IsReadOnly = value; }
        }

        [Description("Indique si les boutons Un-à-plusieurs sont activés.")]
		[Category("Custom")]
		[DefaultValue(false)]
		public bool IsOneToMany
		{
			get { return _IsOneToMany; }
			set { _IsOneToMany = value; }
		}

        [Description("Indique si le bouton 'Filtrer' du formulaire doit être actif.")]
        [Category("Custom")]
        [DefaultValue(false)]
        public bool AsFilter
        {
            get { return _AsFilter; }
            set { _AsFilter = value; }
        }

        [Description("Indique si le bouton 'Imprimer' du formulaire doit être actif.")]
        [Category("Custom")]
        [DefaultValue(false)]
        public bool AsReport
        {
            get { return _AsReport; }
            set { _AsReport = value; }
        }

        protected ErrorTracker errTrack = new ErrorTracker();

        protected SqlDataAdapter dataAdapter, detailAdapter, detailAdapter2, detailAdapter3;
        protected DataTable dataTable, detailTable, detailTable2, detailTable3;
		protected SqlConnection con;

		internal bool newLine;		// Indicateur d'ajout de ligne sur la table parent
		internal int position;		// Pointeur de l'enregistrement courant dans la table

        protected bool doublonForm = false;

        public FormChild()
		{
			InitializeComponent();

			// On réassigne la taille minimum selon le formulaire enfant
			MinimumSize = Size;

			// On charge les évènements du formulaire
			Load += new System.EventHandler(FormChild_Load);
			Activated += new System.EventHandler(Form_Activated);
            Deactivate += new System.EventHandler(Form_Deactivate);
            FormClosing += new System.Windows.Forms.FormClosingEventHandler(FormChild_Closing);
		}

		private void FormChild_Load(object sender, EventArgs e)
		{
			// On récupère la taille et la position du formulaire à partir du fichier INI
			RestoreWindowPosition(sender);
		}

		private void FormChild_Closing(object sender, FormClosingEventArgs e)
		{
			// On vérifie s'il s'agit du formulaire des doublons
            if (doublonForm)
            {
                e.Cancel = true;
                return;
            }
            
            // On vérifie s'il y a des erreurs ou si les changements sont refusés avant de quitter
			if (errTrack.HasError || !ChangeAccepted())
			{
				e.Cancel = true;
				return;
			}

			// On libère les tables utilisées
			dataAdapter.Dispose();

			if (detailTable != null)
				detailAdapter.Dispose();

			if (detailTable2 != null)
				detailAdapter2.Dispose();

            if (detailTable3 != null)
                detailAdapter3.Dispose();
            
            // On enregistre la taille et la position du formulaire dans le fichier INI
			SaveWindowPosition(sender);

			// On affiche l'onglet par défaut du ruban
			while (((FormMain)MdiParent).ribbon.ActiveTab.Tag == null || ((FormMain)MdiParent).ribbon.ActiveTab.Tag.ToString() != "Default")
				((FormMain)MdiParent).ribbon.ActivatePreviousTab();

			// On désactive les boutons du ruban
			RefreshRibbonButtons(true);

            // On désactive les boutons "Sauvegarder", "Filtrer" et "Imprimer"
            ((FormMain)MdiParent).ribbonPanel04.Enabled = false;
            ((FormMain)MdiParent).ribbonButton031.Enabled = false;
            ((FormMain)MdiParent).ribbonButton032.Enabled = false;
            ((FormMain)MdiParent).ribbonButton033.Enabled = false;

            // On ajuste la bande "statusStrip"
			((FormMain)MdiParent).toolStripStatusLabel1.Text = "";
            ((FormMain)MdiParent).toolStripStatusLabel2.Text = "";

            // On ferme la connexion
            if (con != null)
                con.Close();
		}

		protected virtual void Form_Activated(object sender, EventArgs e)
		{
			// On affiche l'onglet "Outils" du ruban
			while (((FormMain)MdiParent).ribbon.ActiveTab.Tag == null || ((FormMain)MdiParent).ribbon.ActiveTab.Tag.ToString() != "Tools")
				((FormMain)MdiParent).ribbon.ActivateNextTab();

            // On vérifie si le formulaire est en lecture seulement
            if (IsReadOnly)
            {
                // On désactive tous les contrôles
                DisableAllControl(this);

                // On ajuste les boutons du ruban
                RefreshRibbonButtons(true);
            }
            else
            {
                // On ajuste les boutons du ruban
                RefreshRibbonButtons(false);
            }

            // On rafraîchit la bande "statusStrip"
            DisplayPosition();
		}

        protected virtual void Form_Deactivate(object sender, EventArgs e)
        {
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                // Ajout d'une nouvelle ligne (Alt + A)
                case (Keys.Alt | Keys.A):
                    ((FormMain)MdiParent).ribbonButton051.PerformClick();
                    break;

                // Retrait d'une ligne (Alt + E)
                case (Keys.Alt | Keys.E):
                    ((FormMain)MdiParent).ribbonButton052.PerformClick();
                    break;

                // Ajout d'un nouvel enregistrement (Ctrl + N)
                case (Keys.Control | Keys.N):
                    ((FormMain)MdiParent).ribbonButton011.PerformClick();
                    break;

                // Retrait d'un enregistrement (Ctrl + D)
                case (Keys.Control | Keys.D):
                    ((FormMain)MdiParent).ribbonButton012.PerformClick();
                    break;

                // Sauvegarde des changements (Ctrl + S)
                case (Keys.Control | Keys.S):
                    ((FormMain)MdiParent).ribbonButton031.PerformClick();
                    break;

                // Filtre sur le formulaire (Ctrl + F)
                case (Keys.Control | Keys.F):
                    ((FormMain)MdiParent).ribbonButton032.PerformClick();
                    break;

                // Impression du formulaire (Ctrl + P)
                case (Keys.Control | Keys.P):
                    ((FormMain)MdiParent).ribbonButton033.PerformClick();
                    break;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            return base.ProcessDialogKey(keyData);
        }

        private void grdChild_Click(object sender, EventArgs e)
		{
			// On positionne le pointeur sur l'enregistrement courant
			position = grdChild.CurrentRow.Index;
			DisplayPosition();

			// On rafraîchit le formulaire et les boutons
			RefreshRibbonButtons(false);
			RefreshForm();
		}

		private void grdChild_DoubleClick(object sender, EventArgs e)
		{
			// On sélectionne l'onglet saisie
			tabControl.SelectedTab = tabSaisie;
			tabSaisie.Select();
		}

        protected void DisplayPosition()
		{
            // On met à jour le "toolStrip" avec le formulaire actif et la position courante du pointeur
            ((FormMain)MdiParent).toolStripStatusLabel1.Text = this.Text;
            ((FormMain)MdiParent).toolStripStatusLabel2.Text = string.Format("Enreg.  {0} / {1}", position + 1, dataTable.Rows.Count);
        }

        protected virtual void RefreshRibbonButtons(bool disableAll)
		{
            // Si la table est vide, on désactive tous les boutons
			if (position == -1)
				disableAll = true;

			// On active/désactive le bouton "Ajouter" et "Supprimer" selon le cas
            ((FormMain)MdiParent).ribbonButton011.Enabled = AllowNew && !IsReadOnly && !newLine;
            ((FormMain)MdiParent).ribbonButton012.Enabled = AllowDelete && !disableAll;

			// On active/désactive le panneau "Déplacement" et les boutons de déplacement selon la valeur "disableAll"
            ((FormMain)MdiParent).ribbonPanel04.Enabled = (disableAll && !IsReadOnly ? false : true);
            ((FormMain)MdiParent).ribbonButton041.Enabled = (disableAll && !IsReadOnly ? false : true);
            ((FormMain)MdiParent).ribbonButton042.Enabled = (disableAll && !IsReadOnly ? false : true);
            ((FormMain)MdiParent).ribbonButton045.Enabled = (disableAll && !IsReadOnly ? false : true);
            ((FormMain)MdiParent).ribbonButton044.Enabled = (disableAll && !IsReadOnly ? false : true);

            // On active le bouton "Sauvegarder"
            ((FormMain)MdiParent).ribbonButton031.Enabled = !IsReadOnly;

            // On active les boutons "Filtrer" et "Imprimer"
            ((FormMain)MdiParent).ribbonButton032.Enabled = AsFilter;
            ((FormMain)MdiParent).ribbonButton033.Enabled = AsReport;

            // On ajuste le panneau et les boutons du formulaire "Un-à-plusieurs"
			((FormMain)MdiParent).ribbonPanel05.Enabled = IsOneToMany && !disableAll;
			((FormMain)MdiParent).ribbonButton051.Enabled = IsOneToMany && (!disableAll && !newLine);
			((FormMain)MdiParent).ribbonButton052.Enabled = IsOneToMany && (!disableAll && !newLine);

			// On désactive certains boutons selon la position du pointeur
			if (position == 0 && !disableAll)
			{
				((FormMain)MdiParent).ribbonButton041.Enabled = false;
				((FormMain)MdiParent).ribbonButton042.Enabled = false;
			}

			// On désactive certains boutons selon la position du pointeur
            if (position == dataTable.Rows.Count - 1 && !disableAll)
			{
				((FormMain)MdiParent).ribbonButton045.Enabled = false;
				((FormMain)MdiParent).ribbonButton044.Enabled = false;
			}

			// On désactive les boutons qui sont toujours désactivée et qui ne servent qu'au positionnement
			((FormMain)MdiParent).ribbonButton023.Enabled = false;
			((FormMain)MdiParent).ribbonButton026.Enabled = false;
			((FormMain)MdiParent).ribbonButton043.Enabled = false;
			((FormMain)MdiParent).ribbonButton046.Enabled = false;
		}

		private void RestoreWindowPosition(object sender)
		{
			// On ouvre le fichier INI contenant la position
			IniFile ini = new IniFile(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\" + Properties.Resources.IniFile);
			
			string[] ligne = sender.ToString().Split(',');
		
			string localisation = ini.IniReadValue("WindowLocation", ligne[0]);

			// On utilise les valeurs par défaut si les données du fichier INI sont NULL ou si on appuie sur la touche <Shift> au démarrage
			if (localisation != string.Empty && Control.ModifierKeys != Keys.Shift)
			{
				string[] partie = localisation.Split(',');

				Point position = new Point(int.Parse(partie[0]), int.Parse(partie[1]));
				Size grandeur = new Size(int.Parse(partie[2]), int.Parse(partie[3]));

				// On ajuste la position et la grandeur de la fenêtre
				Location = position;
				Size = grandeur;
			}
		}

		private void SaveWindowPosition(object sender)
		{
			Point position;
			Size grandeur;

			// On conserve la position et la grandeur de la fenêtre
			if (WindowState == FormWindowState.Normal)
			{
				position = Location;
				grandeur = Size;
			}
			else
			{
				position = RestoreBounds.Location;
				grandeur = RestoreBounds.Size;
			}

			// On sauvegarde la position et la grandeur de la fenêtre dans le fichier INI
			IniFile ini = new IniFile(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\" + Properties.Resources.IniFile);

			string[] ligne = sender.ToString().Split(',');

			string localisation = string.Join(",", position.X, position.Y, grandeur.Width, grandeur.Height);

			ini.IniWriteValue("WindowLocation", ligne[0], localisation);
		}

		public void RibbonButton_Click(object sender, EventArgs e)
		{
            int firstCol = 0;

            // On trouve la première colonne affichée
            for (int col = 0; col < grdChild.ColumnCount; col++)
            {
                if (position >= 0 && grdChild[col, position].Visible == true)
                {
                    firstCol = col;
                    break;
                }
            }
 
            switch (((RibbonButton)sender).Text)
			{
				case "Premier":
					// On se déplace sur le premier enregistrement de la table
					if (ChangeAccepted())
					{
						position = 0;

						// On repositionne le pointeur dans la grille et on rafraîchit le "toolStrip"
                        grdChild.CurrentCell = grdChild[firstCol, position];
                        DisplayPosition();

						// On rafraîchit le formulaire et les boutons
						RefreshRibbonButtons(false);
						RefreshForm();
					}
					break;

				case "Précédent":
					// On se déplace sur l'enregistrement précédent
					if (ChangeAccepted() && position > 0)
					{
						position--;

						// On repositionne le pointeur dans la grille et on rafraîchit le "toolStrip"
                        grdChild.CurrentCell = grdChild[firstCol, position];
                        DisplayPosition();

						// On rafraîchit le formulaire et les boutons
						RefreshRibbonButtons(false);
						RefreshForm();
					}
					break;

				case "Suivant":
					// On se déplace sur l'enregistrement suivant
					if (ChangeAccepted() && position < dataTable.Rows.Count)
					{
						position++;

						// On repositionne le pointeur dans la grille et on rafraîchit le "toolStrip"
                        grdChild.CurrentCell = grdChild[firstCol, position];
                        DisplayPosition();

						// On rafraîchit le formulaire et les boutons
						RefreshRibbonButtons(false);
						RefreshForm();
					}
					break;

				case "Dernier":
					// On se déplace sur le dernier enregistrement de la table
					if (ChangeAccepted())
					{
						position = dataTable.Rows.Count - 1;

						// On repositionne le pointeur dans la grille et on rafraîchit le "toolStrip"
                        grdChild.CurrentCell = grdChild[firstCol, position];
                        DisplayPosition();

						// On rafraîchit le formulaire et les boutons
						RefreshRibbonButtons(false);
						RefreshForm();
					}
					break;

                case "Fermer":
                    // On ferme le formulaire courant
                    if (ChangeAccepted())
                        ((FormMain)MdiParent).ActiveMdiChild.Close();
                    break;

				case "Nouveau":
					// On ajoute un nouvel enregistrement
					if (ChangeAccepted())
						AjouterLigne();
					break;

				case "Supprimer":
					// On efface l'enregistrement courant
					EffacerLigne();
					break;

				case "Enregistrer":
					// On sauvegarde les changements
					Sauvegarder();
					break;

				case "Annuler":
					// On annule les changements
					if (MessageBox.Show("Désirez-vous annuler les derniers changements?", Application.ProductName + " - Annuler", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
						AnnulerLigne();
					break;

				case "Filtrer":
					// On filtre selon les critères spécifiés
					if (ChangeAccepted())
						Filtrer();
					break;

				case "Imprimer":
					// On imprime à partir du formulaire courant
					if (ChangeAccepted())
						Imprimer();
					break;

				case "Ajouter":
					// On ajoute une nouvelle ligne dans la table enfant
                    if (tabControl.SelectedTab.Name != "tabSaisie")
                        MessageBox.Show("L'onglet 'Saisie' doit être sélectionné avant d'ajouter des lignes.", Application.ProductName + " - Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    else
                        AjouterDetail();
					break;

				case "Effacer":
					// On efface la ligne courante dans la table enfant
					if (tabControl.SelectedTab.Name != "tabSaisie")
						MessageBox.Show("L'onglet 'Saisie' doit être sélectionné avant d'effacer des lignes.", Application.ProductName + " - Effacer", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					else
						EffacerDetail(new DataGridView());
					break;

				default:
					MessageBox.Show("Bouton non programmé.", ((RibbonButton)sender).Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
					break;
			}
		}

		public void ExtraButton_Click(object sender, EventArgs e)
		{
			// On appelle la méthode contenu dans la propriété "Text" du bouton
			LaunchMethod(((RibbonItem)sender).Text);
		}

		protected bool AsktoSave()
		{
			switch (MessageBox.Show("Voulez-vous enregistrer les modifications?", Application.ProductName + " - Mise à jour", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
				// On met la table à jour
				case DialogResult.Yes:
                    if (Sauvegarder())
                        return true;
                    else
                        return false;

				// On annule les changements
				case DialogResult.No:
					AnnulerLigne();
					return true;

				// On ne fait rien
				default:
					return false;
			}
		}

		private bool ChangeAccepted()
		{
			// Si la table est vide, on n'a pas besoin de valider les changements
			if (position == -1)
				return true;

			// On déplace le focus pour compléter le changement
			tabSaisie.Select();

			// On annule la sauvegarde s'il y a des erreurs de validation
			if (errTrack.HasError)
				return false;

			// On vérifie si l'utilisateur veut conserver les nouvelles données
			if (newLine)
				return AsktoSave();

			// On met à jour les données de la table principale
			RefreshTable(dataTable.Rows[position]);

			// On vérifie si l'utilisateur a fait des changements dans la table principale
			// On compare les valeurs courantes et originales plutôt que le 'RowState' à cause des colonnes calculées
			for (int x = 0; x < dataTable.Columns.Count; x++)
				if (!dataTable.Rows[position][x, DataRowVersion.Current].Equals(dataTable.Rows[position][x, DataRowVersion.Original]))
					return AsktoSave();
					
			// On vérifie si l'utilisateur a fait des changements dans la table secondaire
			if (detailTable != null)
				foreach (DataRow dr in detailTable.Rows)
					if (dr.RowState != DataRowState.Unchanged)
						return AsktoSave();

			if (detailTable2 != null)
				foreach (DataRow dr in detailTable2.Rows)
					if (dr.RowState != DataRowState.Unchanged)
						return AsktoSave();

			// Il n'y a pas de changement
			return true;
		}

		protected virtual void UpdateDatabase()
		{
			// On met à jour les données de la table principale (si applicable)
			if (dataAdapter.UpdateCommand != null)
				dataAdapter.Update(dataTable);

			// On met à jour les données de la table secondaire (si applicable)
			if (detailTable != null)
				detailAdapter.Update(detailTable);

			if (detailTable2 != null)
				detailAdapter2.Update(detailTable2);

            if (detailTable3 != null)
                detailAdapter3.Update(detailTable3);
            
            // On réinitalise la variable de nouvelle ligne
			newLine = false;
		}

		protected virtual bool Sauvegarder()
		{
            return true;
		}

        protected virtual void AnnulerLigne()
		{
			// On désactive les validations pour éviter les messages d'erreur
			AutoValidate = AutoValidate.Disable;

			// On réinitalise la variable de nouvelle ligne
			newLine = false;

			// On rejète les changements sur la table principale
			dataTable.RejectChanges();

			// On annule les changements des tables secondaires (si applicable)
            if (detailTable != null || detailTable2 != null)
            {
                if (detailTable != null)
                    detailTable.RejectChanges();

                if (detailTable2 != null)
                    detailTable2.RejectChanges();

                RefreshDetail();
            }

			// On sélectionne l'onglet saisie
			tabSaisie.Select();

			// On rafraîchit le formulaire et les boutons
			RefreshRibbonButtons(false);
			RefreshForm();

			// On réactive les validations
			AutoValidate = AutoValidate.EnablePreventFocusChange;

			// On réinitialise le "ErrorTracker"
			errTrack.ValidationError(ErrorTracker.Action.Clear);
		}

		protected virtual void EffacerLigne()
		{
			// On ne peut pas effacer si la table est vide
			if (position == -1)
				return;

			// On n'a pas besoin d'effacer la nouvelle ligne, il faut simplement annuler les changements
			if (newLine)
			{
				AnnulerLigne();
				return;
			}

			// On vérifie si l'utilisateur désire effacer la ligne courante
			if (MessageBox.Show("Effacer l'enregistrement courant?", Application.ProductName + " - Effacer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				// On efface l'enregistrement du "DataTable" et on met à jour la table
				dataTable.Rows[position].Delete();
				UpdateDatabase();

				// On valide la position du pointeur
				position = (position > dataTable.Rows.Count - 1 ? dataTable.Rows.Count - 1 : position);

				// On repositionne le pointeur dans la grille et on rafraîchit le "toolStrip"
				if (position > -1)
				{
					grdChild.CurrentCell = grdChild[grdChild.CurrentCell.ColumnIndex, position];
					DisplayPosition();
				}

				// On rafraîchit le formulaire et les boutons
				RefreshRibbonButtons(false);
				RefreshForm();
			}
		}

		protected virtual void AjouterLigne()
		{
			// On active et sélectionne l'onglet saisie
			tabControl.SelectedTab = tabSaisie;
			tabSaisie.Select();

			// On sélectionne le premier champ à saisir
			SendKeys.Send("{TAB}");

			// On initalise la variable de nouvelle ligne
			newLine = true;

			// On rafraîchit les boutons du ruban
			RefreshRibbonButtons(true);

			// On blanchit les contrôles
			ResetControl();

			// On rafraîchit la table secondaire (si applicable)
			if (detailTable != null || detailTable2 != null)
				RefreshDetail();
		}

		protected virtual void Filtrer()
		{
		}

		protected virtual void Imprimer()
		{
		}

		protected virtual bool CompleteValidation()
		{
			// On réinitialise le "ErrorProvider"
			enhancedErrorProvider.Clear();

			// On vérifie si tous les contrôles du formulaire ont une valeur
			CountError(tabSaisie);

			// S'il y a des erreurs, on affiche un message d'avertissement
			if (enhancedErrorProvider.ErrorCount > 0)
			{
				MessageBox.Show("Assurez-vous de compléter les champs qui requiert des valeurs.", Application.ProductName + " - Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return false;
			}
			else
				return true;
		}

        protected void AddTracking(Control ctrl)
        {
            // Méthode récurrente pour accéder à tous les contrôles contenu dans le contrôle reçu en paramètre
            // On ne fait pas de récurrence sur les grilles et les contrôles utilisateurs
            // On ajoute le "Tracking" sur les contrôles personnalisés

            foreach (Control subCtrl in ctrl.Controls)

                // Si le contrôle 'subCtrl' a des enfants on rappelle la méthode sur le parent
                if (subCtrl.HasChildren && !(subCtrl is DataGridView || subCtrl is UserControl))
                    AddTracking(subCtrl);
                // On vérifie si le type de contrôle correspond à un type personnalisé
                else if (subCtrl.GetType() == typeof(CustomControl.FormattedTextBox))
                    ((CustomControl.FormattedTextBox)subCtrl).Tracking = errTrack;
                else if (subCtrl.GetType() == typeof(CustomControl.YearRangeInput))
                    ((CustomControl.YearRangeInput)subCtrl).Tracking = errTrack;
                else if (subCtrl.GetType() == typeof(CustomDateTimePicker.DateTimePicker))
                    ((CustomDateTimePicker.DateTimePicker)subCtrl).Tracking = errTrack;
        }

        public void DisableAllControl(Control ctrl)
        {
            // Méthode récurrente pour accéder à tous les contrôles contenu dans le contrôle reçu en paramètre
            // On ne fait pas de récurrence sur les grilles
            // On désactive tous les contrôles

            foreach (Control subCtrl in ctrl.Controls)
                // Si le contrôle 'subCtrl' a des enfants on rappelle la méthode sur le parent
                // On ne désactive pas les grilles
                if (subCtrl.HasChildren && !(subCtrl is UserControl))
                    DisableAllControl(subCtrl);
                else if (subCtrl is DataGridView)
                    continue;
                else if (subCtrl.GetType().GetProperty("Enabled") != null)
                    subCtrl.Enabled = false;
        }

        private void CountError(Control ctrl)
		{
			// Méthode récurrente pour accéder à tous les contrôles contenu dans le contrôle reçu en paramètre
			// On ne fait pas de récurrence sur les grilles et les contrôles utilisateurs
			// La propriété "Tag" indique sur quel contrôle afficher l'icône d'erreur

			foreach (Control subCtrl in ctrl.Controls)

				// Si le contrôle 'subCtrl' a des enfants on rappelle la méthode sur le parent
				if (subCtrl.HasChildren && !(subCtrl is DataGridView || subCtrl is UserControl))
					CountError(subCtrl);
				// On vérifie si la propriété 'Tag' est définie sur le contrôle 'subCtrl'
				else if (subCtrl.Tag != null && (string)subCtrl.Tag != string.Empty)
					if (Controls.Find((string)subCtrl.Tag, true).Length == 0)
						WaitWindow.Set("Le contrôle indiqué dans la propriété 'Tag' est inexistant.\r\n\r\nNom du contrôle : " + (string)subCtrl.Name + "\r\nValeur de la propriété : " + (string)subCtrl.Tag, WaitWindow.Action.Wait);
					else if (string.IsNullOrEmpty(subCtrl.Text))
						enhancedErrorProvider.SetError(ctrl.Controls[(string)subCtrl.Tag], "Doit contenir une valeur");
		}

		protected virtual void CreateSQLCommand(SqlDataAdapter adapteur)
		{
			MessageBox.Show("Commandes SQL manquantes.", adapteur.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Stop);
		}

        protected virtual void EffacerDetail(DataGridView gridView)
		{
            // On vérifie si "grdView" indiqué existe
            if (gridView.ColumnCount == 0)
            {
                MessageBox.Show("Le 'DataGridView' indiqué est vide.", Application.ProductName + " - Effacer", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            
            // On vérifie si le "DataGridView" enfant à des lignes sélectionnées
			if (gridView.SelectedRows.Count == 0)
			{
				MessageBox.Show("Vous devez sélectionner au moins une ligne à effacer.", Application.ProductName + " - Effacer", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}

			// On efface les lignes sélectionnées du "DataGridView" enfant
			if (MessageBox.Show("Effacer les lignes sélectionnées?", Application.ProductName + " - Effacer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				foreach (DataGridViewRow row in gridView.SelectedRows)
					if (row.Index >= 0)
						gridView.Rows.RemoveAt(row.Index);
		}

		protected virtual void AjouterDetail()
        {
        }

		protected virtual void RefreshDetail()
		{
		}

		protected virtual void RefreshForm()
		{
		}

		protected virtual void RefreshTable(DataRow dr)
		{
		}

		protected virtual void ResetControl()
		{
		}

		protected virtual void LaunchMethod(string bouton)
		{
		}

	}
}
