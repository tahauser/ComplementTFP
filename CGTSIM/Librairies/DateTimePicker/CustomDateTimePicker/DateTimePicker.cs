using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Tracking;

namespace CustomDateTimePicker
{
	/// <summary>
	/// Contrôle personnalisé pour la saisie des dates.
	/// </summary>
	public partial class DateTimePicker : UserControl
	{
		/// <summary>
		/// Énumération des format de date.
		/// </summary>
		public enum FormatType
		{
			/// <summary>
			/// Format de saisie pour la date et l'heure.
			/// </summary>
			DateTime,
			/// <summary>
			/// Format de saisie pour la date seulement.
			/// </summary>
			Date
		}

		private MonthCalendar ctrlCalendar = null;
		private PopupWindow wndCalendar = null;
		private Rectangle rectangleButton;

		private DateTime _MaxDate = DateTime.MaxValue;
		private DateTime _MinDate = DateTime.MinValue;
		private DateTime _Value = DateTime.MinValue;
		private FormatType _Format = FormatType.DateTime;
		private bool _Seconds = false, _AutoComplete = true, _ReadOnly = false;
		private string _Text;

		private ErrorTracker _Tracking;

		private string dateFormat;
		private string dateMask;

        private bool currentControl = false;

		private delegate void SetMaskedTextBoxSelectAllDelegate(MaskedTextBox textBox);
        
		/// <summary>
		/// Déclaration de la méthode "ValueChanged" associée à l'évènement "ValueChangedEventHandler"
		/// </summary>
		public event ValueChangedEventHandler ValueChanged;

		/// <summary>
		/// Déclaration du délégué sur l'évènement "ValueChangedEventHandler"
		/// </summary>
		public delegate void ValueChangedEventHandler(Object sender, EventArgs e);

		ErrorProvider errPro = new ErrorProvider();

		#region Properties

		/// <summary>
		/// Définit le 'ErrorTracker' du formulaire parent.
		/// </summary>
		[Description("Identifie le 'ErrorTracker' du formulaire parent.")]
		[Category("Données")]
		[DefaultValue(null)]
		public ErrorTracker Tracking
		{
			get
			{
				return _Tracking;
			}
			set
			{
				_Tracking = value;
			}
		}

		/// <summary>
		/// Détermine comment afficher la date et l'heure.
		/// </summary>
		[Description("Détermine comment afficher la date et l'heure.")]
		[Category("Usage")]
		[DefaultValue(FormatType.DateTime)]
		public FormatType DateFormat
		{
			get
			{
				return _Format;
			}
			set
			{
				_Format = value;
				AjusteLargeur();
			}
		}

		/// <summary>
		/// Détermine si on ajoute les secondes à l'affichage des heures.
		/// </summary>
		[Description("Détermine si on ajoute les secondes à l'affichage des heures.")]
		[Category("Usage")]
		[DefaultValue(false)]
		public bool DisplaySeconds
		{
			get
			{
				return _Seconds;
			}
			set
			{
				_Seconds = value;
				AjusteLargeur();
			}
		}

		/// <summary>
		/// Détermine si l'heure est automatiquement complété avec des zéros lorsqu'on quitte le contrôle.
		/// </summary>
		[Description("Détermine si l'heure est automatiquement complété avec des zéros lorsqu'on quitte le contrôle.")]
		[Category("Usage")]
		[DefaultValue(true)]
		public bool AutoComplete
		{
			get
			{
				return _AutoComplete;
			}
			set
			{
				_AutoComplete = value;
			}
		}
		
		/// <summary>
		/// Définit la valeur maximum permise.
		/// </summary>
		[Description("Représente la valeur maximale affichée par le calendrier.\r\nLaisser à blanc pour utiliser le maximum système.")]
		[Category("Usage")]
		public DateTime MaxDate
		{
			get
			{
				if (_MaxDate == _MinDate)
					_MaxDate = DateTime.MaxValue;

				return _MaxDate;
			}
			set
			{
				_MaxDate = value;
			}
		}

		/// <summary>
		/// Définit la valeur minimum permise.
		/// </summary>
		[Description("Représente la valeur minimale affichée par le calendrier.\r\nLaisser à blanc pour utiliser le minimum système.")]
		[Category("Usage")]
		public DateTime MinDate
		{
			get
			{
				return _MinDate;
			}
			set
			{
				_MinDate = value;
			}
		}

		/// <summary>
		/// Définit la valeur du contrôle.
		/// </summary>
		[Description("Représente la valeur du contrôle.")]
		[Category("Usage")]
		public DateTime Value
		{
			get
			{
				_Value = ConvertDate(txtDate.Text, dateFormat);
				return _Value;
			}
			set
			{
				_Value = value;
				AjusteFormat(_Value);

				OnValueChanged(new EventArgs());
			}
		}

        /// <summary>
        /// Représente la propriété "ReadOnly" du contrôle
        /// </summary>
        [Description("Indique si le texte dans le contrôle d'édition peut être ou non modifié.")]
        [Category("Behavior")]
        [DefaultValue(false)]
        public bool ReadOnly
        {
            get
            {
                return _ReadOnly;
            }
            set
            {
                _ReadOnly = value;
                txtDate.ReadOnly = _ReadOnly;
                btnCalendar.Enabled = !_ReadOnly;
            }
        }

		/// <summary>
		/// Représente la valeur du contrôle en format texte.
		/// </summary>
		[Description("Représente la valeur du contrôle en format texte.")]
		[Category("Usage")]
		public override string Text
		{
			get
			{
				if (Value == DateTime.MinValue)
					_Text = "";
				else
					_Text = txtDate.Text;

				return _Text;
			}
		}

		/// <summary>
		/// Définit la couleur d'arrière-plan.
		/// </summary>
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
				txtDate.BackColor = value;
			}
		}

		/// <summary>
		/// Définit la couleur de premier plan.
		/// </summary>
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
				txtDate.ForeColor = value;
			}
		}

		/// <summary>
		/// Définit la police de caractère.
		/// </summary>
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
				txtDate.Font = value;
			}
		}

		/// <summary>
		/// Définit le menu contextuel.
		/// </summary>
		public override ContextMenuStrip ContextMenuStrip
		{
			get
			{
				return txtDate.ContextMenuStrip;
			}
			set
			{
				txtDate.ContextMenuStrip = value;
			}
		}

		#endregion

		#region Constructor

		/// <summary>
		/// Constructeur de la classe.
		/// </summary>
		public DateTimePicker()
		{
			InitializeComponent();

			rectangleButton = btnCalendar.ClientRectangle;

			ctrlCalendar = new MonthCalendar();
			ctrlCalendar.MaxSelectionCount = 1;
			ctrlCalendar.DateChanged += ctrlCalendar_DateChanged;
			ctrlCalendar.DateSelected += ctrlCalendar_DateSelected;

			txtDate.Enter += txtDate_Enter;
			txtDate.KeyDown += txtDate_KeyDown;
			txtDate.KeyPress += txtDate_KeyPress;
			txtDate.TextChanged += txtDate_TextChanged;

			btnCalendar.Click += btnCalendar_Click;
			btnCalendar.MouseMove += btnCalendar_MouseMove;
			btnCalendar.MouseLeave += btnCalendar_MouseLeave;

			wndCalendar = new PopupWindow(ctrlCalendar);
			wndCalendar.Closed += wndCalendar_Closed;

			AjusteLargeur();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Ajuste la largeur du champ selon les paramètres choisis.
		/// </summary>
		private void AjusteLargeur()
		{
			if (DateFormat == FormatType.Date)
			{
				toolTip.SetToolTip(this.txtDate, "Saisie de la date (Appuyez sur 'Alt+C' pour affiche le calendrier)");
				this.Width = 85;
			}
			else
			{
				toolTip.SetToolTip(this.txtDate, "Saisie de la date et heure (Appuyez sur 'Alt+C' pour affiche le calendrier)");

				if (DisplaySeconds)
					this.Width = 130;
				else
					this.Width = 115;
			}

			txtDate.Width = this.Width - btnCalendar.Width;
		}

		/// <summary>
		/// Ajuste le format de saisie selon les paramètres choisis.
		/// </summary>
		private void AjusteFormat(DateTime date)
		{
			if (DateFormat == FormatType.Date)
				dateFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
			else
				if (DisplaySeconds)
					dateFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern + " " + CultureInfo.CurrentCulture.DateTimeFormat.LongTimePattern;
				else
					dateFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern + " " + CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern;

			dateMask = dateFormat.Replace("d", "0").Replace("M", "0").Replace("y", "0").Replace("H", "0").Replace("m", "0").Replace("s", "0");

			txtDate.Text = (date == DateTime.MinValue ? "" : string.Format("{0:" + dateFormat + "}", date));
			txtDate.Mask = dateMask;
		}

		/// <summary>
		/// Convertit une chaîne de caractère en date.
		/// </summary>
		public DateTime ConvertDate(string value, string format)
		{
			DateTime resultDate = DateTime.MinValue;

			if (txtDate.MaskCompleted && DateTime.TryParse(value, out resultDate))
				resultDate = DateTime.ParseExact(value, format, null);

			return resultDate;
		}

        /// <summary>
		/// Vérifie si la date est valide et affiche un message en conséquence.
		/// </summary>
		private bool IsDateValid(string textDate)
		{
			string dateDelimiter = CultureInfo.CurrentCulture.DateTimeFormat.DateSeparator;
			string timeDelimiter = CultureInfo.CurrentCulture.DateTimeFormat.TimeSeparator;

			// On ignore la validation si le contrôle est vide
			if (string.IsNullOrWhiteSpace(textDate.Replace(dateDelimiter, "").Replace(timeDelimiter, "")))
				return true;

			DateTime outDate;
			string errMessage;

			// La date saisie est invalide ou incomplète
			if (!DateTime.TryParse(textDate, out outDate))
			{
				errMessage = string.Format("La date ou l'heure saisie est invalide ou incomplète.\r\nLe format de saisie est : {0}", dateFormat);
				MessageBox.Show(errMessage, Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}

			// La date saisie est à l'extérieur des bornes
			if (outDate < MinDate)
			{
				errMessage = string.Format("La date saisie est invalide.\r\nLa valeur minimum permise est : {0}", MinDate.ToShortDateString());
				MessageBox.Show(errMessage, Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}
			else if (outDate > MaxDate)
			{
				errMessage = string.Format("La date saisie est invalide.\r\nLa valeur maximum permise est : {0}", MaxDate.ToShortDateString());
				MessageBox.Show(errMessage, Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}

			return true;
		}

		/// <summary>
		/// Méthode appelé par le délégué "SetMaskedTextBoxSelectAllDelegate"
		/// </summary>
		/// <param name="textBox"></param>
		private void SetMaskedTextBoxSelectAll(MaskedTextBox textBox)
		{
			if (this.Text != string.Empty)
				textBox.SelectAll();
		}

		/// <summary>
		/// Ajuste la longueur et la position des contrôles inclus dans le conteneur.
		/// </summary>
		protected override void OnSizeChanged(EventArgs e)
		{
			txtDate.Width = this.Width - btnCalendar.Width;

			btnCalendar.Left = txtDate.Width;
			btnCalendar.Height = txtDate.Height;

			base.OnSizeChanged(e);
		}

		/// <summary>
		/// Vérifie le "Tracking" lorsqu'on entre dans le contrôle.
		/// </summary>
		protected override void OnEnter(EventArgs e)
		{
			if (Tracking == null)
				errPro.SetError(this, "Tracking non associé");

            base.OnEnter(e);
		}

		/// <summary>
		/// Déclenche l'évènement "ValueChanged" quand la valeur change.
		/// </summary>
		protected virtual void OnValueChanged(EventArgs eventargs)
		{
			if (ValueChanged != null)
				ValueChanged(this, eventargs);
		}

		/// <summary>
		/// Vérifie la propriété "AutoComplete" pour savoir si on doit compléter l'heure lorsqu'on quitte le contrôle.
		/// </summary>
		protected override void OnLeave(EventArgs e)
		{
			int lastChar = 0;

			// On trouve la position du dernier chiffre saisie
			for (int x = 0; x < txtDate.Text.Length; x++)
				if ("0123456789".Contains(txtDate.Text.Substring(x, 1)))
					lastChar++;

			// On ajoute les littéraux
			if (lastChar >= 13)
				lastChar = lastChar + 5;
			else if (lastChar >= 11)
				lastChar = lastChar + 4;
			else if (lastChar >= 9)
				lastChar = lastChar + 3;
			else
				lastChar = lastChar + 2;

			// On vérifie le format de la date et si la propriété "AutoComplete" s'applique
			if (DateFormat == FormatType.DateTime && AutoComplete && lastChar >= 10)
			{
				if (DisplaySeconds)
					txtDate.Text = txtDate.Text.Substring(0, lastChar) + " 00:00:00".Substring(lastChar - 10, 19 - lastChar);
				else
					txtDate.Text = txtDate.Text.Substring(0, lastChar) + " 00:00".Substring(lastChar - 10, 16 - lastChar);
			}

            currentControl = false;
            
            // Efface le message d'avertissement
			errPro.SetError(this, string.Empty);
			base.OnLeave(e);
		}

		/// <summary>
		/// Vérifie si la date est valide.
		/// </summary>
		protected override void OnValidating(CancelEventArgs e)
		{
            if (!IsDateValid(txtDate.Text))
                e.Cancel = true;
            else
			    base.OnValidating(e);
		}

		/// <summary>
		/// Gère l'activation et la désactivation du contrôle.
		/// </summary>
		protected override void OnEnabledChanged(EventArgs e)
		{
			btnCalendar.Enabled = this.Enabled;
			
			txtDate.Enabled = this.Enabled;
			txtDate.ForeColor = (txtDate.Enabled ? SystemColors.ActiveCaptionText : SystemColors.InactiveCaptionText);
			
			base.OnEnabledChanged(e);

			this.Refresh();
		}

		/// <summary>
		/// Utilisation de "BeginInvoke" pour corriger le problème avec la méthode "SelectAll" du "MaskedTextBox"
		/// </summary>
		private void txtDate_Enter(object sender, EventArgs e)
		{
			if (this.Text != string.Empty)
				BeginInvoke(new SetMaskedTextBoxSelectAllDelegate(SetMaskedTextBoxSelectAll), new object[] { (MaskedTextBox)sender });
        }

		/// <summary>
		/// Gère le simple clique de souris.
		/// </summary>
		private void txtDate_Click(object sender, EventArgs e)
		{
            if (!currentControl && this.Text != string.Empty)
                BeginInvoke(new SetMaskedTextBoxSelectAllDelegate(SetMaskedTextBoxSelectAll), new object[] { (MaskedTextBox)sender });

            currentControl = true;

            int max = 0;

            for (int x = 0; x < txtDate.SelectionStart; x++)
            {
                if (x > txtDate.Text.Length - 1 || (txtDate.Text.Substring(x, 1) == " " && x != 10))
                    break;

                max++;
            }

            // On empêche l'utilisateur de cliquer ou de sélectionner du texte à l'extérieur de la chaîne
            txtDate.SelectionLength = (max < txtDate.SelectionStart || max + txtDate.SelectionLength > txtDate.Text.Length ? 0 : txtDate.SelectionLength);
            txtDate.SelectionStart = max;
		}

		/// <summary>
		/// Gère et valide certaines touches du clavier.
		/// </summary>
		protected void txtDate_KeyDown(object sender, KeyEventArgs e)
        {
			if (e.Alt && e.KeyCode == Keys.C)		// On appelle le calendrier "Alt+C"
            {
                btnCalendar_Click(sender, new EventArgs());
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
			else if (e.KeyCode == Keys.Delete)		// On efface le contenu du contrôle
            {
                if (ResetControl())
                    OnValueChanged(new EventArgs());

				e.Handled = true;
            }
			else if (e.KeyCode == Keys.Space)		// On bloque la touche "Espace"
			{
				e.Handled = true;
				e.SuppressKeyPress = true;
			}
            else if ((e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9) || (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9))    // On ne traite que les chiffres
			{
				int month = segmentValeur("M1") * 10 + segmentValeur("M2");
				int year = segmentValeur("y1") * 1000 + segmentValeur("y2") * 100 + segmentValeur("y3") * 10 + segmentValeur("y4");

				bool leap = (year % 4 == 0 && year % 100 != 0 || year % 400 == 0);
				bool max30 = (month == 4 || month == 6 || month == 9 || month == 11);

				int keyValue = KeyValue(e.KeyValue);

				// On gère les valeurs permises selon la position courante dans le contrôle
				switch (segmentCourant(txtDate.SelectionStart))
				{

					case "d1":		// Première position de la journée
						if ((month == 2 && keyValue > 2) || keyValue > 3)
						{
							e.Handled = true;
							e.SuppressKeyPress = true;
						}
						break;

					case "d2":		// Deuxième position de la journée
						if (segmentValeur("d1") == 2 && !leap && month == 2 && keyValue > 8)
						{
							e.Handled = true;
							e.SuppressKeyPress = true;
						}
						else if (segmentValeur("d1") == 3 && max30 && keyValue > 0)
						{
							e.Handled = true;
							e.SuppressKeyPress = true;
						}
						else if (segmentValeur("d1") == 3 && keyValue > 1)
						{
							e.Handled = true;
							e.SuppressKeyPress = true;
						}
						else if (segmentValeur("d1") == 0 && keyValue == 0)
						{
							e.Handled = true;
							e.SuppressKeyPress = true;
						}
						break;

					case "M1":		// Première position du mois
						if (keyValue > 1)
						{
							e.Handled = true;
							e.SuppressKeyPress = true;
						}
						break;

					case "M2":		// Deuxième position du mois
						if (segmentValeur("M1") == 1 && keyValue > 2)
						{
							e.Handled = true;
							e.SuppressKeyPress = true;
						}
						else if (segmentValeur("M1") == 0 && keyValue == 0)
						{
							e.Handled = true;
							e.SuppressKeyPress = true;
						}
						break;

					case "H1":		// Première position des heures
						if (keyValue > 2)
						{
							e.Handled = true;
							e.SuppressKeyPress = true;
						}
						break;

					case "H2":		// Deuxième position des heures
						if (segmentValeur("H1") == 2 && keyValue > 3)
						{
							e.Handled = true;
							e.SuppressKeyPress = true;
						}
						break;

					case "m1":		// Première position des minutes
						if (keyValue > 5)
						{
							e.Handled = true;
							e.SuppressKeyPress = true;
						}
						break;

				}

				// Si le masque est complet, on remplace la valeur actuelle par la nouvelle valeur saisie
				if (txtDate.SelectedText == "" && txtDate.MaskCompleted)
					txtDate.InsertKeyMode = InsertKeyMode.Overwrite;
				else
					txtDate.InsertKeyMode = InsertKeyMode.Default;
			}

		}

		/// <summary>
		/// On change le comportement de certaines touches du clavier.
		/// </summary>
		protected void txtDate_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (txtDate.SelectedText == txtDate.Text)
			{
				// On appuie sur la touche '+' ou '-' pour ajouter ou enlever une journée ou un mois à la date affichée
				if (e.KeyChar == '+' || e.KeyChar == '-')
				{
					if (Control.ModifierKeys != Keys.Shift)
						this.Value = Value.AddDays(e.KeyChar == '+' ? 1 : -1);
					else
						this.Value = Value.AddMonths(e.KeyChar == '+' ? 1 : -1);

					// On resélectionne le contrôle en entier afin de permettre la répétition de la touche
					SendKeys.Send("^(A)");
				}
			}
		}

		/// <summary>
		/// Change la dernière journée du mois pour la journée maximale permise.
		/// </summary>
		private void txtDate_TextChanged(object sender, EventArgs e)
		{
			if (txtDate.MaskCompleted)
			{
				int day = segmentValeur("d1") * 10 + segmentValeur("d2");
				int month = segmentValeur("M1") * 10 + segmentValeur("M2");
				int year = segmentValeur("y1") * 1000 + segmentValeur("y2") * 100 + segmentValeur("y3") * 10 + segmentValeur("y4");
				int hour = segmentValeur("H1") * 10 + segmentValeur("H2");
				int min = segmentValeur("m1") * 10 + segmentValeur("m2");
				int second = segmentValeur("s1") * 10 + segmentValeur("s2");

				bool leap = (year % 4 == 0 && year % 100 != 0 || year % 400 == 0);

				int max = 31;
				if (month == 4 || month == 6 || month == 9 || month == 11)
					max = 30;
				else if (month == 2)
					max = (!leap ? 28 : 29);

				string newDate = dateFormat;

				// Si la journée saisie est plus grande que le maximum permis, on ajuste la date
				if (day > max)
				{
					newDate = newDate.Replace("dd", max.ToString("00")).Replace("MM", month.ToString("00")).Replace("yyyy", year.ToString("0000")).Replace("HH", hour.ToString("00")).Replace("mm", min.ToString("00")).Replace("ss", second.ToString("00"));
					Value = ConvertDate(newDate, dateFormat);
				}
			}

			base.OnTextChanged(e);
		}
		
		/// <summary>
		/// Redimensionne le contrôle.
		/// </summary>
		private void ResizeControl(bool showButton)
		{
			btnCalendar.Visible = showButton;

			if (showButton)
			{
				txtDate.Width = (this.Width - btnCalendar.Width);
				btnCalendar.Left = txtDate.Width;
			}
			else
				txtDate.Width = this.Width;
		}

		/// <summary>
		/// Réinitialise le contrôle.
		/// </summary>
		private bool ResetControl()
		{
			if (txtDate.SelectedText == txtDate.Text)
			{
				txtDate.Text = "";
				txtDate.SelectionStart = txtDate.SelectionLength = 0;
				return true;
			}
			return false;
		}

		/// <summary>
		/// Retourne la valeur de la clef.
		/// </summary>
		private int KeyValue(int value)
		{
			if (value <= 57)
				return value - 48;		// Clavier alphabétique
			else
				return value - 96;		// Clavier numérique
		}

		/// <summary>
		/// Identifie le segment de date courant.
		/// </summary>
		private string segmentCourant(int position)
		{
			if (position == txtDate.TextLength)
				position = txtDate.TextLength - 1;

			// Si la position représente un séparateur, on incrément la postion
			if (dateFormat.Substring(position, 1) == CultureInfo.CurrentCulture.DateTimeFormat.DateSeparator || dateFormat.Substring(position, 1) == CultureInfo.CurrentCulture.DateTimeFormat.TimeSeparator)
				position++;

			string segment = dateFormat.Substring(position, 1);
			int debutSegment = dateFormat.IndexOf(segment);

			return segment + Convert.ToString(position - debutSegment + 1);
		}

        /// <summary>
        /// Retourne la valeur du segment.
        /// </summary>
        private int segmentValeur(string segment)
        {
            if (string.IsNullOrEmpty(dateFormat) || string.IsNullOrEmpty(segment) || segment.Length != 2)
                return 0;

            char token = segment[0];                 // d, M, y, H, m, s
            int nth = segment[1] - '0';              // 1..4

            // Trouver la position du n-ième token dans le format
            int posInFormat = -1;
            int count = 0;
            for (int i = 0; i < dateFormat.Length; i++)
            {
                if (dateFormat[i] == token)
                {
                    count++;
                    if (count == nth)
                    {
                        posInFormat = i;
                        break;
                    }
                }
            }

            if (posInFormat < 0 || posInFormat >= txtDate.Text.Length)
                return 0;

            char ch = txtDate.Text[posInFormat];
            if (!char.IsDigit(ch))
                return 0;

            return ch - '0';
        }


        #endregion

        #region Calendar

        /// <summary>
        /// Change l'aspect du bouton selon la position de la souris.
        /// </summary>
        private void btnCalendar_MouseMove(object sender, MouseEventArgs e)
		{
			btnCalendar.Invalidate();
		}

		/// <summary>
		/// Change l'aspect du bouton lorsque la souris quitte le contrôle.
		/// </summary>
		private void btnCalendar_MouseLeave(object sender, EventArgs e)
		{
			btnCalendar.Invalidate();
		}

		/// <summary>
		/// Affiche le calendrier lorsqu'on clique sur le bouton.
		/// </summary>
		private void btnCalendar_Click(object sender, EventArgs e)
        {
            wndCalendar.ResizeToFit();

			DateTime dteCurrent = DateTime.Today;
			dteCurrent = ConvertDate(txtDate.Text, dateFormat);
            if (dteCurrent.Year < 100)
                dteCurrent = DateTime.Today;

            ctrlCalendar.MinDate = MinDate;
            ctrlCalendar.MaxDate = MaxDate;

            if (dteCurrent < MinDate)
                ctrlCalendar.SetDate(MinDate);
            else if (dteCurrent > MaxDate)
                ctrlCalendar.SetDate(MaxDate);
            else
                ctrlCalendar.SetDate(dteCurrent);

            wndCalendar.BringToFront();
			wndCalendar.Show(this, 0, txtDate.Height);

            ctrlCalendar.Focus();
        }

		/// <summary>
		/// Cache le calendrier lorsqu'une date est sélectionnée.
		/// </summary>
		private void ctrlCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
			wndCalendar.Hide();
            txtDate.Focus();
        }

		/// <summary>
		/// Change la valeur du contrôle lorsqu'une date différente est choisie.
		/// </summary>
		private void ctrlCalendar_DateChanged(object sender, DateRangeEventArgs e)
        {
			this.Value = e.Start;
		}

		/// <summary>
		/// Ferme le calendrier.
		/// </summary>
		private void wndCalendar_Closed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			txtDate.Focus();
		}

		#endregion

	}
}
