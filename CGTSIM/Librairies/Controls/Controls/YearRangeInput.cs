using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;
using System.Windows.Forms;
using Tracking;

namespace CustomControl
{
	public partial class YearRangeInput : UserControl
	{
		private ErrorTracker _Tracking;
		private int _YearSpan;
		private int? _RangeValue;

        // Délégué utilisé pour la sélection complète du contrôle
		private delegate void SetMaskedTextBoxSelectAllDelegate(MaskedTextBox textBox);

		/// <summary>
        /// Identifie le 'ErrorTracker' du formulaire parent.
		/// </summary>
        [Description("Identifie le 'ErrorTracker' du formulaire parent.")]
		[Category("Custom")]
		[DefaultValue(null)]
		public ErrorTracker Tracking
		{
			get { return _Tracking; }
			set { _Tracking = value; }
		}

		/// <summary>
        /// Indique la limite supérieure et inférieure par rapport à l'année courante. Si la valeur est zéro, il n'y a pas de limite.
		/// </summary>
        [Description("Indique la limite supérieure et inférieure par rapport à l'année courante. Si la valeur est zéro, il n'y a pas de limite.")]
		[Category("Custom")]
		[DefaultValue(0)]
		public int YearSpan
		{
			get { return _YearSpan; }
			set { _YearSpan = value; }
		}

		/// <summary>
        /// Retourne l'intervalle complet des années sous forme d'entier.
		/// </summary>
        [Description("Retourne l'intervalle complet des années sous forme d'entier.")]
		[Category("Custom")]
		[DefaultValue(null)]
		public int? RangeValue
		{
			get { return _RangeValue; }
		}

		ErrorProvider errPro = new ErrorProvider();

		private int originalValue;

		public YearRangeInput()
		{
			InitializeComponent();
		}

		// Méthode associée au délégué "SetMaskedTextBoxSelectAllDelegate"
		private void SetMaskedTextBoxSelectAll(MaskedTextBox textBox)
		{
			textBox.SelectAll();
		}

		// On sélectionne tout le contenu du champ à l'entrée
		private void StartingYear_Enter(object sender, EventArgs e)
		{
			BeginInvoke(new SetMaskedTextBoxSelectAllDelegate(SetMaskedTextBoxSelectAll), new object[] { (MaskedTextBox)sender });
		}

		// On gère et valide certaines touches du clavier
		private void StartingYear_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Space)		// On bloque la touche "Espace"
			{
				e.Handled = true;
				e.SuppressKeyPress = true;
			}
		}

		// On met à jour la deuxième partie de l'année et la propriété "RangeValue"
		private void StartingYear_TextChanged(object sender, EventArgs e)
		{
			if (StartingYear.MaskCompleted && int.Parse(StartingYear.Text) != 0)
			{
				EndingYear.Text = "- " + (int.Parse(StartingYear.Text) + 1).ToString();
				_RangeValue = int.Parse(StartingYear.Text) * 10000 + int.Parse(StartingYear.Text) + 1;
			}
			else
			{
				EndingYear.Text = "- 0000";
				_RangeValue = null;
			}
		}

		// On conserve la valeur originale pour éviter une erreur si elle tombe à l'extérieur des limites fixés par la propriété "YearSpan"
		protected override void OnEnter(EventArgs e)
		{
			// On affiche un avertissement si la propriété "tracking" du contrôle est vide
			if (Tracking == null)
				errPro.SetError(this, "Tracking non associé");

			// On assigne la valeur seulement la première fois qu'on entre dans le champ
			if (!string.IsNullOrWhiteSpace(StartingYear.Text) && originalValue == 0)
				originalValue = int.Parse(StartingYear.Text);

			base.OnEnter(e); 
		}

		// On efface l'avertissement associé au "tracking"
		protected override void OnLeave(EventArgs e)
		{
			errPro.SetError(this, string.Empty);
			base.OnLeave(e);
		}
		
		// On s'assure que le masque du champ est complet et que la valeur saisie est dans les limites permises
		protected override void OnValidating(CancelEventArgs e)
		{
			// On réinitialise le "ErrorTracker"
			if (Tracking != null)
				Tracking.ValidationError(ErrorTracker.Action.Clear);

			// On ne valide pas le champ s'il est vide ou si la valeur n'a pas changé
			if (string.IsNullOrWhiteSpace(StartingYear.Text) || originalValue == int.Parse(StartingYear.Text))
				return;

			int result, timeSpan;

			// Pour simplifier le code, on fixe la limite à 9999 si "YearSpan" égale zéro
			timeSpan = (this.YearSpan == 0 ? 9999 : this.YearSpan);

			// Si l'utilisateur tape 4 zéro, on efface le contenu
			if (StartingYear.MaskCompleted && int.Parse(StartingYear.Text) == 0)
				StartingYear.Text = "";

			if (int.TryParse(StartingYear.Text, out result) && !StartingYear.MaskCompleted)
			{
				MessageBox.Show("La saisie de l'année doit être complétée.", Application.ProductName + " - Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				e.Cancel = true;

				// On initialise le "ErrorTracker"
				if (Tracking != null)
					Tracking.ValidationError(ErrorTracker.Action.Set); 
			}
			else if (result != 0 && int.Parse(StartingYear.Text) != originalValue && int.Parse(StartingYear.Text) < DateTime.Today.Year - timeSpan)
			{
				MessageBox.Show("L'année saisie doit être supérieure à " + (DateTime.Today.Year - timeSpan - 1).ToString() + ".", Application.ProductName + " - Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				e.Cancel = true;

				// On initialise le "ErrorTracker"
				if (Tracking != null)
					Tracking.ValidationError(ErrorTracker.Action.Set);
			}
			else if (result != 0 && int.Parse(StartingYear.Text) != originalValue && int.Parse(StartingYear.Text) > DateTime.Today.Year + timeSpan)
			{
				MessageBox.Show("L'année saisie doit être inférieure à " + (DateTime.Today.Year + timeSpan + 1).ToString() + ".", Application.ProductName + " - Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				e.Cancel = true;

				// On initialise le "ErrorTracker"
				if (Tracking != null)
					Tracking.ValidationError(ErrorTracker.Action.Set);
			}
			else
				base.OnValidating(e);
		}

	}
}
