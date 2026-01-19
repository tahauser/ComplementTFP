using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace CGTSIM
{
	public partial class FormMain : Form
	{
        private bool askClosing = true, started = false;
		private string _DateFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
		private short _UserAccess;

		public string DefaultDateFormat
		{
			get { return _DateFormat; }
		}

        public short UserAccess
		{
			get { return _UserAccess; }
			set { _UserAccess = value; }
		}

		public FormMain(short profil)
		{
			InitializeComponent();

			// On initialise la propriété "UserAccess"
			UserAccess = profil;

            // On trouve la source de données et lien TFP par défaut
			Connection.ConnectDataSource.GetDefaultDataSource();
            Connection.ConnectDataSource.GetDefaultLink();

            // On charge les évènements du formulaire
			Load += new System.EventHandler(FormMain_Load);
			Activated += new System.EventHandler(FormMain_Activated);
			FormClosing += new System.Windows.Forms.FormClosingEventHandler(FormMain_FormClosing);
		}

		private void FormMain_Activated(object sender, EventArgs e)
		{
			// Permet de lancer un formulaire lors du démarrage de l'application
			string startingForm = Properties.Settings.Default.StartingForm;

			if (started == false && startingForm != string.Empty)
			{
                Form form = (Form)Assembly.GetExecutingAssembly().CreateInstance(GetType().Namespace + "." + startingForm);

				if (form == null)
					MessageBox.Show("Le formulaire '" + startingForm + "' est inexistant.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
				else
				{
					form.MdiParent = this;
					form.Show();

					started = true;
				}
			}
		}

		private void FormMain_Load(object sender, EventArgs e)
		{
			// On restaure la position et la dimension de la fenêtre principale
			Location = Properties.Settings.Default.Location;
			Size = Properties.Settings.Default.Size;

			// On restaure l'état de la fenêtre principale (0 = Normal, 1 = Minimized et 2 = Maximized)
			if (Properties.Settings.Default.WindowState == 2)
				WindowState = FormWindowState.Maximized;
			else if (Properties.Settings.Default.WindowState == 1)
				WindowState = FormWindowState.Minimized;
			else
				WindowState = FormWindowState.Normal;

            // On change le titre du formulaire principal
            Text = Properties.Resources.ApplicationName + " (";
            if (!string.IsNullOrEmpty(Properties.Settings.Default.CurrentDataSource))
                Text += Properties.Settings.Default.CurrentDataSource + " / ";
            if (!string.IsNullOrEmpty(Properties.Settings.Default.LienCourant))
                Text += Properties.Settings.Default.LienCourant.Split('.')[1].Replace("[", "").Replace("]", "") + " - ";
            Text += Connection.ConnectApplication.GetCurrentUser() + ")";

			// On configure les informations du système selon le fichier "Properties.Resources"
			ribbonLabel1.Text = "Compagnie : " + Application.CompanyName;
			ribbonLabel2.Text = "Auteur : " + Properties.Resources.ApplicationAuthor;
            ribbonLabel3.Text = "Application : " + Properties.Resources.ApplicationName + " (" + Application.ProductName + ")";
            ribbonLabel4.Text = "Version : " + Application.ProductVersion;

			// On ajuste la hauteur du ruban selon l'utilisation des boutons vides
			ribbon.Height = (ribbonButton023.Visible ? 130 : 110);

			// On ajuste le ruban selon le profil de l'utilisateur
			ChangeUserAccess();
		}

		private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
		{
			// On vérifie si la fermeture de l'application est appelée par le module de gestion des erreurs
			if (Environment.StackTrace.Contains("Application.Exit"))
				askClosing = false;
			
			if (askClosing)
			{
				DialogResult dr = MessageBox.Show("Voulez-vous vraiment quitter l'application?", Properties.Resources.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

				if (dr == DialogResult.No)
					e.Cancel = true;
				else
				{
					// On sauvegarde la position et la dimension de la fenêtre principale
					if (WindowState == FormWindowState.Normal)
					{
						Properties.Settings.Default.Location = Location;
						Properties.Settings.Default.Size = Size;
					}
					else
					{
						Properties.Settings.Default.Location = RestoreBounds.Location;
						Properties.Settings.Default.Size = RestoreBounds.Size;
					}

					// On sauvegarde l'état de la fenêtre principale (0 = Normal, 1 = Minimized et 2 = Maximized)
					if (WindowState == FormWindowState.Maximized)
						Properties.Settings.Default.WindowState = 2;
					else if (WindowState == FormWindowState.Minimized)
						Properties.Settings.Default.WindowState = 1;
					else
						Properties.Settings.Default.WindowState = 0;

					Properties.Settings.Default.Save();
				}
			}
		}

		private void ChangeUserAccess()
		{
            // On ajuste le ruban selon le profil de l'utilisateur
            switch (UserAccess)
            {
                case 1:		// Administrateur
                    break;
                case 2:		// Utilisateur du système
                    ribbonTab3.Visible = false;
                    break;
            }
        }

		private bool IsFormActive(string titre)
		{
            // On vérifie si le formulaire portant le nom "titre" est déjà actif
			foreach (Form form in Application.OpenForms)
			{
				if (form.Name == titre)
				{
                    string title = form.Text;

                    // On change le titre du formulaire pour appeler la méthode "TextChanged"
                    form.Text = "";
                    form.Text = title;

                    form.Activate();
                    
                    return true;
				}
			}
			return false;
		}

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                // Écran de recherche (Ctrl + T)
                case (Keys.Control | Keys.T):
                    this.ribbonOrbMenuItem3.PerformClick();
                    break;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        
        private void ribbonOrbMenuItem_Click(object sender, EventArgs e)
        {
            switch (((RibbonButton)sender).Tag.ToString())
			{
                case "Ouvrir":

                    // On vérifie s'il y a plus d'une source de données disponible
                    if (Properties.Settings.Default.DataSource.Count <= 1)
                    {
                        MessageBox.Show("Il n'y a pas d'autre source de données disponible pour cette application.", Application.ProductName + " - Ouvrir", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    // On vérifie si tous les formulaires sont fermés avant de changer la source de données
                    if (MdiChildren.Length > 0)
                    {
                        MessageBox.Show("Tous les formulaires doivent être fermés avant\r\nd'ouvrir une nouvelle de connexion.", Application.ProductName + " - Ouvrir", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    // On conserve l'ancienne source de données
                    string oldConnection = Properties.Settings.Default.CurrentDataSource;

                    UserAccess = Connection.ConnectDataSource.OpenDataSource(sender, e);

                    // On conserve la nouvelle source de données
                    string newConnection = Properties.Settings.Default.CurrentDataSource;

                    // Si la source de données a changée, on ajuste l'entête du formulaire et l'accès de l'usager
                    if (newConnection != string.Empty && newConnection != oldConnection)
                    {
                        Text = Text.Replace(oldConnection, newConnection);
                        ChangeUserAccess();
                    }

                    break;

                case "Connexion":

                    // On vérifie s'il y a plus d'un lien disponible
                    if (Properties.Settings.Default.LienTFP.Count <= 1)
                    {
                        MessageBox.Show("Il n'y a pas d'autre lien disponible pour cette application.", Application.ProductName + " - Connexion TFP", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    // On vérifie si tous les formulaires sont fermés avant de changer le lien
                    if (MdiChildren.Length > 0)
                    {
                        MessageBox.Show("Tous les formulaires doivent être fermés avant\r\nd'ouvrir une nouvlle connexion.", Application.ProductName + " - Connexion TFP", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    // On conserve l'ancienne source de données
                    string oldLink = Properties.Settings.Default.LienCourant.Split('.')[1].Replace("[", "").Replace("]", "");
                    Connection.ConnectDataSource.OpenLinkSource(sender, e);

                    // On conserve la nouvelle source de données
                    string newLink = Properties.Settings.Default.LienCourant.Split('.')[1].Replace("[", "").Replace("]", "");

                    // Si le lien a changé, on ajuste l'entête du formulaire
                    if (newLink != string.Empty && newLink != oldLink)
                        Text = Text.Replace(oldLink, newLink);

                    break;

                case "Trouver":

                    // Vérifie si le formulaire est déjà actif avant de l'ouvrir
                    if (IsFormActive("FormTrouver") == false)
                    {
                        // On ouvre le formulaire
                        Form form = new FormTrouverDossier();

                        // On affiche le formulaire
                        form.MdiParent = this;
                        form.Show();
                    }

                    break;
            }
        }
        
		private void RibbonOpenItem_Click(object sender, EventArgs e)
		{
			string formName = ((RibbonItem)sender).Tag.ToString();

			// On conserve le nom du bouton appelant dans la propriété TAG du ruban
            ribbon.Tag = ((RibbonItem)sender).Text;

			// Vérifie si le formulaire est déjà actif avant de l'ouvrir
			if (IsFormActive(formName) == false)
			{
                // On crée une instance du formulaire
                Form form = (Form)Assembly.GetExecutingAssembly().CreateInstance(GetType().Namespace + "." + formName);

                // On ouvre le formulaire si la référence n'est pas nulle
                if (form == null)
					MessageBox.Show("Le formulaire '" + formName + "' est inexistant.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
				else
				{
					form.MdiParent = this;
					form.Show();
				}
			}
		}

        private void ribbonOpenDLL_Click(object sender, EventArgs e)
        {
            string[] formName = ((RibbonItem)sender).Tag.ToString().Split('.');
            string dllName = formName[0] + ".dll";

            // On conserve le nom du bouton appelant dans la propriété TAG du ruban
            ribbon.Tag = ((RibbonItem)sender).Text;

            // Vérifie si le formulaire est déjà actif avant de l'ouvrir
            if (IsFormActive(formName[1]) == false)
            {
                // On vérifie si le DLL existe
                if (!File.Exists(dllName))
                    MessageBox.Show(string.Format("La librairie '{0}' est introuvable.", dllName), Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                else
                {
                    Assembly asm = Assembly.LoadFrom(dllName);
                    Type type = asm.GetType(((RibbonItem)sender).Tag.ToString());

                    // On vérifie si le DLL est référencé
                    if (type == null)
                        MessageBox.Show(string.Format("La référence à la librairie '{0}' est manquante.", dllName), Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    else
                    {
                        Form form = (Form)Activator.CreateInstance(type);
                        form.MdiParent = this;
                        form.Show();
                    }
                }
            }
        }

        private void StartMethod_Click(object sender, EventArgs e)
        {
            // Permet de lancer la méthode contenu dans la propriété "Tag" du bouton
            string fullName = ((RibbonButton)sender).Tag.ToString().Replace("()", "");
            int position = fullName.LastIndexOf(".");

            // On vérifie si un paramètre a été spécifié avec la méthode
            if (fullName.Contains("("))
            {
                MessageBox.Show("Aucun paramètre ne peut être spécifié sur la propriété 'Tag' du bouton.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // On extrait la classe et la méthode
            string className = fullName.Substring(0, position);
            string methodName = fullName.Substring(position + 1);

            // On passe le formulaire parent "FormMain" en paramètre
            Object[] parm = new Object[] { this };

            Type type = Type.GetType(className);
            MethodInfo mi = type.GetMethod(methodName);

            // On vérifie si la méthode requiert un formulaire parent
            bool mdi = mi.ToString().Contains("System.Windows.Forms");

            mi.Invoke(null, mdi ? parm : null);
        }

        private void RibbonButton_Click(object sender, EventArgs e)
		{
			// Gestion du clique des boutons du ruban
			if (ActiveMdiChild != null && ActiveMdiChild.FormBorderStyle != System.Windows.Forms.FormBorderStyle.FixedDialog)
				((ICommon)ActiveMdiChild).RibbonButton_Click(sender, e);
		}

		private void ExtraButton_Click(object sender, EventArgs e)
        {
            // Gestion du clique des boutons à partir de la méthode contenu dans la propriété "Text"
            if (ActiveMdiChild != null)
                ((ICommon)ActiveMdiChild).ExtraButton_Click(sender, e);
        }

        private void RibbonOrbOptionButton1_Click(object sender, EventArgs e)
        {
            // On s'assure que l'usager veut bien fermer avant de quitter
            askClosing = false;
            Close();
        }

        private void RibbonOrbOptionButton2_Click(object sender, EventArgs e)
        {
            if (System.IO.File.Exists(Properties.Settings.Default.Documentation))
                Process.Start(Properties.Settings.Default.Documentation);
            else
                MessageBox.Show("Le fichier de documentation est introuvable.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        
        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// Simule la touche "Couper"
			SendKeys.Send("^(X)");
		}

		private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// Simule la touche "Copier"
			SendKeys.Send("^(C)");
		}

		private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// Simule la touche "Coller"
			SendKeys.Send("^(V)");
		}

	}
}
