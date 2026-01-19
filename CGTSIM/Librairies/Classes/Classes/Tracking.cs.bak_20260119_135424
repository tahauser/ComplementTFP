using System;
using System.Text;
using System.Windows.Forms;

namespace Tracking
{
	/// <summary>
	/// Classe personnalisée pour la gestion des erreurs.
	/// </summary>
	public class ErrorTracker
	{
		/// <summary>
		/// Énumération des actions possibles.
		/// </summary>
		public enum Action
		{
			/// <summary>
			/// Initialise l'indicateur d'erreur à vrai.
			/// </summary>
			Set,
			/// <summary>
			/// Initialise l'indicateur d'erreur à faux.
			/// </summary>
			Clear
		}

		private bool error;
        ErrorTracker errTrack;

        /// <summary>
        /// Indique s'il y a des erreurs.
        /// </summary>
        public bool HasError
        {
            get { return error; }
        }

        /// <summary>
		/// Constructeur de la classe.
		/// </summary>
		public ErrorTracker()
		{
		}

		/// <summary>
		/// Initialise l'indicateur d'erreur.
		/// </summary>
		/// <param name="action"></param>
		public void ValidationError(Action action)
		{
			if (action == Action.Set)
				error = true;
			else
				error = false;
		}

        /// <summary>
        /// Ajoute la référence du "tracking" sur les contrôles personnalisés
        /// On passe le tracker en paramètre pour les fenêtres de type dialogue (MODAL)
        /// </summary>
        /// <param name="ctrl"></param>
        /// <param name="tracker"></param>
        public void AddTracking(Control ctrl, ErrorTracker tracker)
        {
            errTrack = tracker;
            AddTracking(ctrl);
        }

        /// <summary>
        /// Ajoute la référence du "tracking" sur les contrôles personnalisés
        /// </summary>
        /// <param name="ctrl"></param>
        public void AddTracking(Control ctrl)
        {
            // Méthode récurrente pour accéder à tous les contrôles contenu dans le contrôle reçu en paramètre
            // On ne fait pas de récurrence sur les grilles
            // On ajoute le tracking sur les contrôles personnalisés

            foreach (Control subCtrl in ctrl.Controls)

                // Si le contrôle 'subCtrl' a des enfants on rappelle la méthode sur le parent
                if (subCtrl.HasChildren && !(subCtrl is DataGridView || subCtrl is UserControl))
                    AddTracking(subCtrl);
                else if (subCtrl.GetType() == typeof(CustomControl.FormattedTextBox))
                    ((CustomControl.FormattedTextBox)subCtrl).Tracking = errTrack;
                else if (subCtrl.GetType() == typeof(CustomControl.YearRangeInput))
                    ((CustomControl.YearRangeInput)subCtrl).Tracking = errTrack;
                else if (subCtrl.GetType() == typeof(CustomDateTimePicker.DateTimePicker))
                    ((CustomDateTimePicker.DateTimePicker)subCtrl).Tracking = errTrack;
        }

	}
}

