using System;
using System.ComponentModel;
using System.Text;
using System.IO;
using System.Windows.Forms;
using Tracking;

namespace CustomControl
{
    public partial class GetDirControl : UserControl
    {
        private string _DefaultDir;

        /// <summary>
        /// Indique le répertoire par défaut.
        /// </summary>
        [Description("Indique le répertoire par défaut.")]
        [Category("Custom")]
        [DefaultValue(null)]
        public string DefaultDir
        {
            get { return _DefaultDir; }
            set { _DefaultDir = value; }
        }

        public GetDirControl()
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
            FolderBrowserDialog folderBrowseDialog = new FolderBrowserDialog();

            folderBrowserDialog.SelectedPath = DefaultDir;

            // On ouvre la fenêtre de dialogue pour choisir le répertoire.
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                txtFichier.Text = folderBrowserDialog.SelectedPath;
                SendKeys.Send("{TAB}");
            }
        }

    }
}
