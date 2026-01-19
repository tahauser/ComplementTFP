using System;
using System.Windows.Forms;

namespace CustomLibrary
{
	/// <summary>
	/// Classe personnalisée pour l'affichage de message temporaire
	/// </summary>
	public static class WaitWindow
	{
		/// <summary>
		/// Énumération des actions possibles
		/// </summary>
		public enum Action
		{
			/// <summary>
			/// Affiche le message et continue l'exécution du programme. Le message disparaît après 2 secondes
			/// </summary>
			NoWait,
			/// <summary>
			/// Affiche le message et continue l'exécution du programme. Le message doit être effacé avec la commande CLEAR
			/// </summary>
			NoWaitStayUp,
			/// <summary>
			/// Affiche le message et pause l'exécution du programme jusqu'à ce que l'utilisateur appuie sur une touche ou clique sur un bouton de la souris
			/// </summary>
			Wait
		}

		static FormWait waitForm;

		/// <summary>
		/// Initialise la fenêtre avec le message par défaut (Un instant s.v.p.) et l'action par défaut (NoWait)
		/// </summary>
		/// <returns></returns>
		public static void Set()
		{
			Set("Un instant s.v.p.", Action.NoWait);
		}

		/// <summary>
		/// Initialise la fenêtre avec le message reçu et l'action par défaut (NoWait)
		/// </summary>
		/// <param name="message">Message à afficher</param>
		/// <returns></returns>
		public static void Set(string message)
		{
			Set(message, Action.NoWait);
		}

		/// <summary>
		/// Initialise la fenêtre avec le message par défaut (Un instant s.v.p.) et l'action demandée
		/// </summary>
		/// <param name="action">État d'attente de la fenêtre</param>
		/// <returns></returns>
		public static void Set(Action action)
		{
			if (action == Action.Wait)
				Set("Appuyez sur une touche pour continuer...", action);
			else
				Set("Un instant s.v.p.", action);
		}

		/// <summary>
		/// Initialise la fenêtre avec le message reçu et l'action demandée
		/// </summary>
		/// <param name="message">Message à afficher</param>
		/// <param name="action">État d'attente de la fenêtre</param>
		/// <returns></returns>
		public static void Set(string message, Action action)
		{
			// On ouvre la fenêtre
			waitForm = new FormWait(message);

			// On affiche la fenêtre en type modal ou non selon l'action demandée
			if (action == Action.Wait)
				waitForm.ShowDialog();
			else
			{
				waitForm.Show();
				waitForm.Refresh();
			}

            // On change le curseur
            Cursor.Current = Cursors.WaitCursor;

			// On démarre la minuterie si l'action est "NoWait"
			if (action == Action.NoWait)
				waitForm.timer.Enabled = true;
		}

        /// <summary>
        /// Permet de changer le message affiché
        /// </summary>
        /// <param name="newMessage">Nouveau message</param>
        /// <returns></returns>
        public static void ChangeMessage(string newMessage)
        {
            waitForm.WaitMessage = newMessage;
            waitForm.Refresh();
        }

		/// <summary>
        /// Ferme la fenêtre lorsqu'elle a été initialisé avec l'action "Wait" ou "NoWaitStayUp"
		/// </summary>
		/// <returns></returns>
		public static void Clear()
		{
            // On réinitialise le curseur
            Cursor.Current = Cursors.Default;

            // On ferme la fenêtre
            waitForm.Close();
		}

	}
}
