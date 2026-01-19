using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace CustomControl
{
	public partial class NumericTextBox : TextBox
	{
        private decimal _Value, _MaxValue = decimal.MaxValue, _MinValue = decimal.MinValue;
		private bool _UseGroupSeparator = true, _DisplayZeroAsBlank = false;
        private string _Mask = "##0.00";

		// Indique si le contrôle est déjà sélectionné
		private bool controlSelected;

        /// <summary>
        /// Définit la valeur maximale permise.
        /// </summary>
		[Description("Définit la valeur maximale permise.")]
		[Category("Behavior")]
		[DefaultValue(typeof(decimal), "79228162514264337593543950335")]
		public decimal MaxValue
		{
			get { return _MaxValue; }
			set { _MaxValue = value; }
		}

        /// <summary>
        /// Définit la valeur minimale permise.
        /// </summary>
		[Description("Définit la valeur minimale permise.")]
		[Category("Behavior")]
		[DefaultValue(typeof(decimal), "-79228162514264337593543950335")]
		public decimal MinValue
		{
			get { return _MinValue; }
			set { _MinValue = value; }
		}

        /// <summary>
        /// Définit le masque de saisie du contrôle.
        /// (ex. ##0.00 ou ##0)
        /// </summary>
		[Description("Définit le masque de saisie du contrôle. \r\n(ex. ##0.00 ou ##0)")]
		[Category("Behavior")]
		[DefaultValue("##0.00")]
		public string Mask
		{
			get { return _Mask; }

			set
			{
				if (value == string.Empty)
					throw new FormatException();
				else if (value.Length - value.Replace(".", "").Length > 1)
					throw new FormatException();
				else if (value.Replace("#", "").Replace("0", "").Replace(".", "").Length > 0)
					throw new FormatException();
				else
					_Mask = value;
			}
		}

		/// <summary>
        /// Détermine si le nombre est affiché avec les séparateurs de groupe.
		/// </summary>
        [Description("Détermine si le nombre est affiché avec les séparateurs de groupe.")]
		[Category("Behavior")]
		[DefaultValue(true)]
		public bool UseGroupSeparator
		{
			get { return _UseGroupSeparator; }
			set { _UseGroupSeparator = value; }
		}

        /// <summary>
        /// Détermine si on affiche un blanc vide lorsque la valeur est zéro.
        /// </summary>
        [Description("Détermine si on affiche un blanc vide lorsque la valeur est zéro.")]
        [Category("Behavior")]
        [DefaultValue(false)]
        public bool DisplayZeroAsBlank
        {
            get { return _DisplayZeroAsBlank; }
            set { _DisplayZeroAsBlank = value; }
        }

        /// <summary>
        /// Assigne ou retourne la valeur du contrôle.
        /// </summary>
        [Description("Assigne ou retourne la valeur du contrôle.")]
		[Category("Usage")]
        public decimal Value
		{
			get
			{
                if (string.IsNullOrWhiteSpace(this.Text))
                    _Value = (decimal)0;
                else
                    _Value = Convert.ToDecimal(this.Text);

                return _Value;
			}
        
            set
            {
                if (value == 0 && DisplayZeroAsBlank)
                    Text = "";
                else
                {
                    Text = value.ToString();
                    OnLeave(new EventArgs());
                }
            }
        }

		string decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
		string groupSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberGroupSeparator;
		string negativeSign = CultureInfo.CurrentCulture.NumberFormat.NegativeSign;

		string oldValue;

		public NumericTextBox()
		{
			InitializeComponent();
		}

		protected override void OnMouseClick(MouseEventArgs e)
		{
			// On sélectionne tout le contrôle la première fois qu'on clique dessus
			if (!controlSelected)
			{
				controlSelected = true;
				this.SelectAll();
			}

			base.OnMouseClick(e);
		}

		protected override void OnEnter(EventArgs e)
		{
			// On réinitialise la valeur du contrôle courant
			controlSelected = false;

			// On enlève les séparateurs de groupe pour faciliter la saisie
			Text = Text.Replace(groupSeparator, string.Empty);

			base.OnEnter(e);
		}

		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			// On permet la saisie du point à titre de séparateur décimal
			if ((e.KeyChar == '.' || e.KeyChar == decimalSeparator[0]) && Mask != null && Mask.Contains("."))
			{
				e.KeyChar = decimalSeparator[0];
				base.OnKeyPress(e);
				return;
			}

			// On permet la saisie du signe négatif ou de son équivalent
			if (e.KeyChar == '-' || e.KeyChar == negativeSign[0])
			{
				e.KeyChar = negativeSign[0];
				base.OnKeyPress(e);
				return;
			}

			// On permet la saisie de la touche "Backspace"
			if (e.KeyChar == (char)Keys.Back)
			{
				base.OnKeyPress(e);
				return;
			}

			// On ne permet que la saisie de chiffre
			if (!Char.IsDigit(e.KeyChar))
				e.Handled = true;

			base.OnKeyPress(e);
		}

		protected override void OnTextChanged(EventArgs e)
		{
			// On permet la saisie du signe négatif en première position seulement
			if (Text != null && Text.Length == 1 && Text[0] == negativeSign[0])
			{
				oldValue = Text;
				base.OnTextChanged(e);
				return;
			}

			decimal resultDecimal;
			int resultInteger;
				
			int position = SelectionStart;

			// On insère le séparateur décimal automatiquement
			if (Mask != null && Mask.Contains(".") && !Text.Contains(decimalSeparator) && Text.Length > Mask.LastIndexOf('.'))
			{
				Text = Text.Insert(Text.Length - 1, decimalSeparator);
				SelectionStart = position + 1;
			}

			if (Text.Contains(decimalSeparator))
			{
				// On ajoute un zéro devant le séparateur décimal lorsqu'il est saisie en premier
				if (Text.Length == 1)
				{
					Text = "0" + Text;
					SelectionStart = Text.Length;
				}
				else if (Text.Length == 2 && Text.Contains(negativeSign))
				{
					Text = "-0" + Text.Substring(1, 1);
					SelectionStart = position + 1;
				}

				// On empêche la saisie de décimale additionnelle et on valide la longueur du texte
				if (Text.Length - Text.LastIndexOf(decimalSeparator) > Mask.Length - Mask.LastIndexOf("."))
				{
					Text = oldValue;
					SelectionStart = position;
				}
				else if (decimal.TryParse(Text, out resultDecimal))
				{
					oldValue = Text;
					base.OnTextChanged(e);
				}
				else
				{
					Text = oldValue;
					SelectionStart = position;
				}
			}
			else
			{
				// On valide la longueur du texte
				if (Text.Length > Mask.Length)
				{
					//Text = oldValue;
                    Text = new string('9', Text.Length);
					SelectionStart = position;
				}
				else if (int.TryParse(Text, NumberStyles.Number, null, out resultInteger) || Text.Length == 0)
				{
					oldValue = Text;
					base.OnTextChanged(e);
				}
				else
				{
					Text = oldValue;
					SelectionStart = position;
				}
			}
		}

		protected override void OnValidating(CancelEventArgs e)
		{
			string errFormat, errMessage;

            // Si le contrôle est vide on remplace par la valeur par zéro
            if (string.IsNullOrEmpty(Text))
            {
                if (!DisplayZeroAsBlank)
                    Text = "0";
                {
                    base.OnValidating(e);
                    return;
                }
            }

            // On configure le format d'affichage des valeurs minimales et maximales
            if (Mask != null && Mask.Contains("."))
            {
                string[] compteur;

                // On identifie le nombre de décimale obligatoire
                compteur = Mask.Split('.');

                int nombre = compteur[1].Replace("#", "").Length;

                // On identifie le nombre de décimale saisie
                if (Text.Contains(","))
                    compteur = Text.Split(',');
                else if (Text.Contains("."))
                    compteur = Text.Split('.');

                // On conserve la valeur la plus grande
                nombre = Math.Max(nombre, compteur[1].Length);

                if (UseGroupSeparator)
                    errFormat = "{0:N" + nombre.ToString() + "}";   // Avec séparateur et décimales
                else
                    errFormat = "{0:F" + nombre.ToString() + "}";   // Sans séparateur, avec décimales
            }
            else
            {
                if (UseGroupSeparator)
                    errFormat = "{0:N0}";                           // Avec séparateur, sans décimales
                else
                    errFormat = "{0:F0}";                           // Sans séparateur ni décimales
            }

			// On vérifie si la valeur saisie est entre les valeurs minimales et maximales
			if (MinValue > decimal.MinValue && decimal.Parse(Text) < MinValue)
			{
				errMessage = string.Format("La valeur saisie est invalide.\r\nLe valeur minimum permise est : " + errFormat, MinValue);
				MessageBox.Show(errMessage, Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
				e.Cancel = true;
			}
			else if (MaxValue > decimal.MinValue && decimal.Parse(Text) > MaxValue)
			{
				errMessage = string.Format("La valeur saisie est invalide.\r\nLe valeur maximum permise est : " + errFormat, MaxValue);
				MessageBox.Show(errMessage, Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
				e.Cancel = true;
			}
            else
    			base.OnValidating(e);
		}

        protected override void OnLeave(EventArgs e)
		{
            if (string.IsNullOrEmpty(Text))
            {
                if (!DisplayZeroAsBlank)
                    Text = "0";
                {
                    base.OnLeave(e);
                    return;
                }
            }

			if (Mask != null && Mask.Contains("."))
			{
                string[] compteur;

                // On identifie le nombre de décimale obligatoire
                compteur = Mask.Split('.');

                int nombre = compteur[1].Replace("#", "").Length;

                // On identifie le nombre de décimale saisie
                if (Text.Contains(","))
                    compteur = Text.Split(',');
                else if (Text.Contains("."))
                    compteur = Text.Split('.');

                // On conserve la valeur la plus grande
                nombre = Math.Max(nombre, compteur[1].Length);

                string format;

                if (UseGroupSeparator)
                    format = "{0:N" + nombre.ToString() + "}";		    // Avec séparateur et décimales
                else
                    format = "{0:F" + nombre.ToString() + "}";		    // Sans séparateur, avec décimales

                Text = string.Format(format, decimal.Parse(Text));
			}
			else
			{
				if (UseGroupSeparator)
					Text = string.Format("{0:N0}", int.Parse(Text));    // Avec séparateur, sans décimales
				else
					Text = string.Format("{0:F0}", int.Parse(Text));    // Sans séparateur ni décimales
			}

			base.OnLeave(e);
		}

	}
}
