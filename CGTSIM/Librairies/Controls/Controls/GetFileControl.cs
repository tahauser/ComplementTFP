using System;
using System.ComponentModel;
using System.Text;
using System.IO;
using System.Windows.Forms;
using Tracking;

namespace CustomControl
{
    public partial class GetFileControl : UserControl
    {
        private string _DefaultDir, _Filter;

        /// <summary>
        /// Indique le répertoire par défaut.
        /// </summary>
        [Description("Indique le répertoire par défaut.")]
        [Category("Custom")]
        [DefaultValue(null)]
        public string DefaultDir
        {
            get { return _DefaultDir;  }
            set { _DefaultDir = value; }
        }

        /// <summary>
        /// Indique le filtre de sélection des fichiers.
        /// </summary>
        [Description("Indique le filtre de sélection des fichiers.")]
        [Category("Custom")]
        [DefaultValue("All files (*.*)|*.*")]
        public string Filter
        {
            get { return _Filter; }
            set { _Filter = value; }
        }

        public GetFileControl()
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
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = DefaultDir;
            openFileDialog.Filter = Filter;
            openFileDialog.RestoreDirectory = true;
            openFileDialog.CheckFileExists = false;

            // On ouvre la fenêtre de dialogue pour choisir le fichier.
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtFichier.Text = openFileDialog.FileName;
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
            if (!string.IsNullOrWhiteSpace(txtFichier.Text) && !File.Exists(txtFichier.Text))
            {
                MessageBox.Show("Le fichier indiqué n'existe pas.\r\nVérifiez le nom saisie et réessayer.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

    }
}
