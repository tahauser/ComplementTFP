using System;

using Tracking;
using System.Collections.Generic;

using System.ComponentModel;

using System.Data;

using System.Drawing;

using System.Runtime.Serialization;

using System.Text;

using System.Threading.Tasks;

using System.Windows.Forms;


namespace CGTSIM
{
	public partial class FormDialog : Form
	{
        /// <summary>
        /// Énumération des boutons.
        /// </summary>
        public enum ButtonType
        {
            /// <summary>
            /// Affiche aucun bouton.
            /// <summary>
            None,
            /// <summary>
            /// Affiche le bouton 'OK'.
            /// </summary>
            Ok,
            /// <summary>
            /// Affiche les boutons 'OK' et 'Annuler'.
            /// </summary>
            OkCancel
        }

   		private ButtonType _Button = ButtonType.OkCancel;

        // On doit définir le "ErrorTracking" même s'il n'est pas utilisé
		protected ErrorTracker errTrack = new ErrorTracker();
		
        /// <summary>
        /// Détermine les boutons qu'on affiche sur le formulaire
        /// </summary>
        [Description("Détermine les boutons qu'on affiche sur le formulaire.")]
        [Category("Usage")]
        [DefaultValue(ButtonType.OkCancel)]
        public ButtonType DisplayButton
        {
            get
            {
                return _Button;
            }
            set
            {
                _Button = value;
                AjusterBouton();
            }
        }

		public FormDialog()
		{
			InitializeComponent();
        }

        // Si le bouton "Annuler" est invisible on ferme le formulaire
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape && !btnCancel.Visible)
            {
                this.Close();
                return true;
            }

            return base.ProcessDialogKey(keyData);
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
        
        // On ajuste les boutons selon la valeur de "DisplayButton"
        private void AjusterBouton()
        {
            if (DisplayButton == ButtonType.Ok)
            {
                btnCancel.Visible = false;
            }
            else if (DisplayButton == ButtonType.OkCancel)
            {
                btnCancel.Visible = true;
            }
            else
            {
                btnOk.Visible = false;
                btnCancel.Visible = false;
            }
        }

        // On ferme le formulaire
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // On désactive les validations pour éviter les messages d'erreur
            AutoValidate = AutoValidate.Disable;

            // On ferme le formulaire
            Close();
        }

    }
}

