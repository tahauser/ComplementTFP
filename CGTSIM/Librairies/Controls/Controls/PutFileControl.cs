using System;
using System.ComponentModel;
using System.Text;
using System.IO;
using System.Windows.Forms;
using Tracking;

namespace CustomControl
{
    public partial class PutFileControl : UserControl
    {
        private string _DefaultDir, _DefaultFile, _Filter;
        private bool _FileAlreadyExist, _OverwritePrompt = true;

        [Description("Indique le répertoire par défaut.")]
        [Category("Custom")]
        [DefaultValue(null)]
        public string DefaultDir
        {
            get { return _DefaultDir; }
            set { _DefaultDir = value; }
        }

        [Description("Indique le nom du fichier par défaut.")]
        [Category("Custom")]
        [DefaultValue(null)]
        public string DefaultFile
        {
            get { return _DefaultFile; }
            set
            {
                _DefaultFile = value;

                // On affiche le nom du fichier par défaut
                txtFichier.Text = _DefaultFile;
            }
        }

        [Description("Indique le filtre de sélection des fichiers.")]
        [Category("Custom")]
        [DefaultValue("All files (*.*)|*.*")]
        public string Filter
        {
            get { return _Filter; }
            set { _Filter = value; }
        }

        [Description("Indique si le fichier indiqué exite déjà.")]
        [Category("Custom")]
        [DefaultValue(false)]
        public bool FileAlreadyExist
        {
            get { return _FileAlreadyExist; }
            set { _FileAlreadyExist = value; }
        }

        [Description("Indique si un message d'avertissement s'affiche lorsque le fichier existe déjà.")]
        [Category("Custom")]
        [DefaultValue(true)]
        public bool OverwritePrompt
        {
            get { return _OverwritePrompt; }
            set {_OverwritePrompt = value; }
        }

        public PutFileControl()
        {
            InitializeComponent();

            // On ajuste la couleur de fond du bouton
            btnParcourir.BackColor = System.Drawing.SystemColors.Control;
        }

        /// <summary>
        /// Ajuste la longueur et la position des contrôles inclus dans le conteneur.
        /// </summary>
        protected override void OnSizeChanged(EventArgs e)
        {
            txtFichier.Width = this.Width - btnParcourir.Width;
            btnParcourir.Left = txtFichier.Width;

            base.OnSizeChanged(e);
        }

        private void btnParcourir_Click(object sender, EventArgs e)
        {
            SaveFileDialog fileDialog = new SaveFileDialog();

            fileDialog.InitialDirectory = DefaultDir;
            fileDialog.Filter = Filter;
            fileDialog.FileName = DefaultFile;
            fileDialog.RestoreDirectory = true;
            fileDialog.OverwritePrompt = OverwritePrompt; 

            // On ouvre la fenêtre de dialogue pour choisir le fichier.
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                txtFichier.Text = fileDialog.FileName;
                SendKeys.Send("{TAB}");
            }
        }

        private void btnParcourir_Validating(object sender, CancelEventArgs e)
        {
            string extension = "";

            // On vérifie si le contrôle est vide et que le filtre a été défini
            if (!string.IsNullOrWhiteSpace(txtFichier.Text) && !string.IsNullOrWhiteSpace(Filter))
            {
                if (txtFichier.Text.Contains("."))
                    extension = txtFichier.Text.ToUpper().Substring(txtFichier.Text.LastIndexOf("."));

                if (!Filter.Contains("*.*") && !Filter.ToUpper().Contains(extension))
                {
                    MessageBox.Show("L'extension du nom de fichier saisie est invalide.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
            }

            // On vérifie si le fichier indiqué existe
            if (!string.IsNullOrWhiteSpace(txtFichier.Text) && File.Exists(txtFichier.Text))
                FileAlreadyExist = true;
            else
                FileAlreadyExist = false;
        }

    }
}
