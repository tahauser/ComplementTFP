using System;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;
using Tracking;

namespace CustomControl
{
	public partial class FormattedTextBox : MaskedTextBox
	{
		public enum CasingType { Normal, Upper, Lower };

		private ErrorTracker _Tracking; 
		private CasingType _CasingType = CasingType.Normal;
		private bool _AutoComplete = false, _AllowIncomplete = false;
        private string _BlockedCharacters = "[]";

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
        /// Indique si les caractères ne doivent pas être modifiés ou s'ils doivent être convertis en majuscules ou minuscules.
        /// </summary>
		[Description("Indique si les caractères ne doivent pas être modifiés ou s'ils doivent être convertis en majuscules ou minuscules.")]
		[Category("Behavior")]
		[DefaultValue(CasingType.Normal)]
		public CasingType CharacterCasing
		{
			get { return _CasingType; }
			set { _CasingType = value; }
		}

		/// <summary>
        /// Permet de compléter automatiquement la saisie avec des zéros non significatifs au début ou a la fin. \r\nS'applique uniquement lorsque le texte est aligné à droite ou à gauche.
		/// </summary>
        [Description("Permet de compléter automatiquement la saisie avec des zéros non significatifs au début ou a la fin. \r\nS'applique uniquement lorsque le texte est aligné à droite ou à gauche.")]
		[Category("Behavior")]
		[DefaultValue(false)]
		public bool AutoComplete
		{
			get { return _AutoComplete; }
			set { _AutoComplete = value; }
		}

		/// <summary>
		/// Permet une saisie incomplète.
		/// </summary>
        [Description("Permet une saisie incomplète.")]
		[Category("Behavior")]
		[DefaultValue(false)]
		public bool AllowIncompleteInput
		{
			get { return _AllowIncomplete; }
			set { _AllowIncomplete = value; }
		}

        /// <summary>
        /// Permet de bloquer la saisie des caractères indiqués.
        /// </summary>
        [Description("Permet de bloquer la saisie des caractères indiqués.")]
        [Category("Behavior")]
        [DefaultValue("[]")]
        public string BlockedCharacters
        {
            get { return _BlockedCharacters; }
            set { _BlockedCharacters = value; }
        }

		ErrorProvider errPro = new ErrorProvider();

		public FormattedTextBox()
		{
			InitializeComponent();
		}

		// Méthode associée au délégué "SetMaskedTextBoxSelectAllDelegate"
		private void SetMaskedTextBoxSelectAll(MaskedTextBox textBox)
		{
			if (this.Text != string.Empty)
				textBox.SelectAll();
		}

		// On sélectionne tout le contenu du champ à l'entrée
		private void FormattedTextBox_Enter(object sender, EventArgs e)
		{
			BeginInvoke(new SetMaskedTextBoxSelectAllDelegate(SetMaskedTextBoxSelectAll), new object[] { (MaskedTextBox)sender }); 
		}

		protected override void OnEnter(EventArgs e)
		{
			// On affiche un avertissement si la propriété "tracking" du contrôle est vide
			if (Tracking == null)
				errPro.SetError(this, "Tracking non associé");

			base.OnEnter(e);
		}

		protected override void OnLeave(EventArgs e)
		{
			// On efface l'avertissement associé au "tracking"
			errPro.SetError(this, string.Empty); 

			base.OnLeave(e);
		}

		private void FormattedTextBox_Click(object sender, EventArgs e)
		{
            int max = 0;

            for (int x = 0; x < SelectionStart; x++)
            {
                if (x > Text.Length - 1 || Text.Substring(x, 1) == " ")
                    break;

                max++;
            }

            // On empêche l'utilisateur de cliquer ou de sélectionner du texte à l'extérieur de la chaîne
            SelectionLength = (max < SelectionStart || max + SelectionLength > Text.Length ? 0 : SelectionLength);
            SelectionStart = max;
		}

		private void FormattedTextBox_KeyDown(object sender, KeyEventArgs e)
		{
            if (e.KeyCode == Keys.Space)			// On bloque la touche "Espace"
			{
				e.Handled = true;
				e.SuppressKeyPress = true;
			}
		}
		
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			// On change la casse du caractère selon la propriété "CharacterCasing"
			switch (CharacterCasing)
			{
				case CasingType.Upper:
					e.KeyChar = Char.ToUpper(e.KeyChar);
					break;
				case CasingType.Lower:
					e.KeyChar = Char.ToLower(e.KeyChar);
					break;
			}

            // On bloc le caractère correspondand au "Prompt" lorsque sa saisie n'est pas permise
            if (!this.AllowPromptAsInput && e.KeyChar == this.PromptChar)
            {
                e.Handled = true;
                return;
            }

            // On bloc la saisie des caractères indiqués dans la propriété "BlockedCharacters"
            if (e.KeyChar.ToString().IndexOfAny(BlockedCharacters.ToCharArray()) != -1)
            {
                Console.Beep();
                e.Handled = true;
                return;
            }
            
            base.OnKeyPress(e);
		}

		protected override void OnValidating(CancelEventArgs e)
		{
			// On réinitialise le "ErrorTracker"
			if (Tracking != null)
				Tracking.ValidationError(ErrorTracker.Action.Clear);

			// On vérifie si le contrôle est vide et que c'est permis
			if (string.IsNullOrWhiteSpace(Text) && (Tag == null || (string)Tag == string.Empty))
				return;

			// On s'assure que le masque du champ est complet
			if (!MaskCompleted)
			{
				// On vérifie si on peut complèter le champ automatiquement
                if (AutoComplete && !string.IsNullOrWhiteSpace(Text) && TextAlign != HorizontalAlignment.Center)
                {
                    while (!MaskCompleted)
                        if (TextAlign == HorizontalAlignment.Right)
                            this.Text = "0" + this.Text;
                        else
                            this.Text = this.Text + "0";

                    base.OnValidating(e);
                }
                //  On vérifie si la saisie incomplète est permise ou si le contrôle est vide
                else if (!AllowIncompleteInput || string.IsNullOrWhiteSpace(Text))
				{
					MessageBox.Show("La saisie du champ doit être complétée.", Application.ProductName + " - Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					e.Cancel = true;

					// On initialise le "ErrorTracker"
					if (Tracking != null)
						Tracking.ValidationError(ErrorTracker.Action.Set);
				}
			}
			else
				base.OnValidating(e);
		}

	}
}
