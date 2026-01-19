using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace CGTSIM
{
	public partial class FormPrompt : FormDialog
	{
		public string resultString;
		public decimal[] resultDecimal = new decimal[2];
		public DateTime[] resultDateTime = new DateTime[2];

		/// <summary>
		/// Initialise le formulaire pour la saisie d'une chaîne de caractères ou d'un nombre sans valeur par défaut
		/// </summary>
		/// <param name="titre">Titre du formulaire</param>
		/// <param name="libelle">Libellé du champ</param>
		/// <param name="format">Casse et longueur du champ texte (ex. c40 ou C40) / Format du champ numérique (ex. 000 ou 000.00)</param>
		public FormPrompt(string titre, string libelle, string format)
		{
			InitializeComponent();
			this.Text = titre;

			if (format[0] == 'C' || format[0] == 'c')
				Form_Setup(libelle, format, string.Empty);
			else
				Form_Setup(libelle, format, (decimal)0);
		}

		/// <summary>
		/// Initialise le formulaire pour la saisie d'une chaîne de caractères avec une valeur par défaut
		/// </summary>
		/// <param name="titre">Titre du formulaire</param>
		/// <param name="libelle">Libellé du champ</param>
		/// <param name="format">Casse et longueur du champ texte (ex. c40 ou C40)</param>
		/// <param name="defaut">Valeur par défaut</param>
		public FormPrompt(string titre, string libelle, string format, string defaut)
		{
			InitializeComponent();
			this.Text = titre;

			Form_Setup(libelle, format, defaut);
		}

		/// <summary>
		/// Initialise le formulaire pour la saisie d'un nombre avec une valeur par défaut
		/// </summary>
		/// <param name="titre">Titre du formulaire</param>
		/// <param name="libelle">Libellé du champ</param>
		/// <param name="format">Format du champ numérique (ex. 000 ou 000.00)</param>
		/// <param name="defaut">Valeur par défaut</param>
		public FormPrompt(string titre, string libelle, string format, decimal defaut)
		{
			InitializeComponent();
			this.Text = titre;

			Form_Setup(libelle, format, defaut);
		}

		/// <summary>
		/// Initialise le formulaire pour la saisie d'un intervalle de nombre sans valeur par défaut
		/// </summary>
		/// <param name="titre">Titre du formulaire</param>
		/// <param name="libelle">Libellé du champ</param>
		/// <param name="format">Format du champ numérique (ex. 000 ou 000.00)</param>
		public FormPrompt(string titre, string[] libelle, string format)
		{
			decimal[] defaut = new decimal[2] { (decimal)0, (decimal)0 };

			InitializeComponent();
			this.Text = titre;

			Form_Setup(libelle, format, defaut);
		}

		/// <summary>
		/// Initialise le formulaire pour la saisie d'un intervalle de nombre avec des valeurs par défaut
		/// </summary>
		/// <param name="titre">Titre du formulaire</param>
		/// <param name="libelle">Libellé des champs</param>
		/// <param name="format">Format des champs numériques (ex. 000 ou 000.00)</param>
		/// <param name="defaut">Valeurs par défaut</param>
		public FormPrompt(string titre, string[] libelle, string format, decimal[] defaut)
		{
			InitializeComponent();
			this.Text = titre;

			Form_Setup(libelle, format, defaut);
		}

		/// <summary>
		/// Initialise le formulaire pour la saisie d'une date avec une valeur par défaut
		/// </summary>
		/// <param name="titre">Titre du formulaire</param>
		/// <param name="libelle">Libellé du champ</param>
		/// <param name="defaut">Date par défaut</param>
		public FormPrompt(string titre, string libelle, DateTime defaut)
		{
			InitializeComponent();
			this.Text = titre;

			Form_Setup(libelle, defaut);
		}

		/// <summary>
		/// Initialise le formulaire pour la saisie d'un intervalle de date avec des valeurs par défaut
		/// </summary>
		/// <param name="titre">Titre du formulaire</param>
		/// <param name="libelle">Libellé des champs</param>
		/// <param name="defaut">Dates par défaut</param>
		public FormPrompt(string titre, string[] libelle, DateTime[] defaut)
		{
			InitializeComponent();
			this.Text = titre;

			Form_Setup(libelle, defaut);
		}

		/// <summary>
		/// Initialise le formulaire pour la sélection d'une donnée à partir d'une liste de valeur
		/// </summary>
		/// <param name="titre">Titre du formulaire</param>
		/// <param name="libelle">Libellé du champ</param>
		/// <param name="list">Liste des valeurs</param>
		public FormPrompt(string titre, string libelle, string[] list)
		{
			InitializeComponent();
			this.Text = titre;

			Form_Setup(libelle, list);
		}

		// Ajuste le formulaire pour la saisie d'une chaîne de caractères
		private void Form_Setup(string libelle, string format, string defaut)
		{
			Height = 150;
			groupBox.Height = 65;
			btnOk.Top = 75;
			btnCancel.Top = 75;

			dtpFrom.Visible = false;
			dtpTo.Visible = false;
			ntbFrom.Visible = false;
			ntbTo.Visible = false;
			cboFrom.Visible = false;
//			txtFrom.Visible = false;

			lblFrom.Text = libelle;

			txtFrom.MaxLength = int.Parse(format.Substring(1));
			txtFrom.Text = defaut;

			if (format[0] == 'C')
				txtFrom.CharacterCasing = CharacterCasing.Upper;
		}

		// Ajuste le formulaire pour la saisie d'un nombre
		private void Form_Setup(string libelle, string format, decimal defaut)
		{
			Height = 150;
			groupBox.Height = 65;
			btnOk.Top = 75;
			btnCancel.Top = 75;

			dtpFrom.Visible = false;
			dtpTo.Visible = false;
//			ntbFrom.Visible = false;
			ntbTo.Visible = false;
			cboFrom.Visible = false;
			txtFrom.Visible = false;

			lblFrom.Text = libelle;

			ntbFrom.Mask = format;
			ntbFrom.MaxLength = format.Length;

			int decimalDigit = format.Length - format.IndexOf(".") - 1;

			if (format.Contains("."))
				ntbFrom.Text = string.Format("{0:F" + decimalDigit + "}", defaut);
			else
				ntbFrom.Text = string.Format("{0:D}", (int)defaut);
		}

		// Ajuste le formulaire pour la saisie d'un intervalle de nombre
		private void Form_Setup(string[] libelle, string format, decimal[] defaut)
		{
			dtpFrom.Visible = false;
			dtpTo.Visible = false;
//			ntbFrom.Visible = false;
//			ntbTo.Visible = false;
			cboFrom.Visible = false;
			txtFrom.Visible = false;

			lblFrom.Text = libelle[0];
			lblTo.Text = libelle[1];

			ntbFrom.Mask = format;
			ntbTo.Mask = format;
			ntbFrom.MaxLength = format.Length;
			ntbTo.MaxLength = format.Length;

			int decimalDigit = format.Length - format.IndexOf(".") - 1;

			if (format.Contains("."))
			{
				ntbFrom.Text = string.Format("{0:F" + decimalDigit + "}", defaut[0]);
				ntbTo.Text = string.Format("{0:F" + decimalDigit + "}", defaut[1]);
			}
			else
			{
				ntbFrom.Text = string.Format("{0:D}", (int)defaut[0]);
				ntbTo.Text = string.Format("{0:D}", (int)defaut[1]);
			}
		}

		// Ajuste le formulaire pour la saisie d'une date
		private void Form_Setup(string libelle, DateTime defaut)
		{
			Height = 150;
			groupBox.Height = 65;
			btnOk.Top = 75;
			btnCancel.Top = 75;

//			dtpFrom.Visible = false;
			dtpTo.Visible = false;
			ntbFrom.Visible = false;
			ntbTo.Visible = false;
			cboFrom.Visible = false;
			txtFrom.Visible = false;

			lblFrom.Text = libelle;

			dtpFrom.Value = defaut;
		}

		// Ajuste le formulaire pour la saisie d'un intervalle de date
		private void Form_Setup(string[] libelle, DateTime[] defaut)
		{
//			dtpFrom.Visible = false;
//			dtpTo.Visible = false;
			ntbFrom.Visible = false;
			ntbTo.Visible = false;
			cboFrom.Visible = false;
			txtFrom.Visible = false;

			lblFrom.Text = libelle[0];
			lblTo.Text = libelle[1];

			dtpFrom.Value = defaut[0];
			dtpTo.Value = defaut[1];
		}

		// Ajuste le formulaire pour la sélection d'une donnée à partir d'une liste de valeur
		private void Form_Setup(string libelle, string[] list)
		{
			Height = 150;
			groupBox.Height = 65;
			btnOk.Top = 75;
			btnCancel.Top = 75;

			dtpFrom.Visible = false;
			dtpTo.Visible = false;
			ntbFrom.Visible = false;
			ntbTo.Visible = false;
//			cboFrom.Visible = false;
			txtFrom.Visible = false;

			lblFrom.Text = libelle;

			for (int x = 0; x < list.Length; x++)
				cboFrom.Items.Add(list[x]);

			cboFrom.Text = list[0];
		}

		// Retourne les valeurs saisies
		private void btnOk_Click(object sender, EventArgs e)
		{
			string decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
			string groupSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberGroupSeparator;

			if (!string.IsNullOrEmpty(txtFrom.Text))
				resultString = txtFrom.Text;

			if (!string.IsNullOrEmpty(cboFrom.Text))
				resultString = cboFrom.Text;

			if (!string.IsNullOrEmpty(ntbFrom.Text))
				if (ntbFrom.Text.Contains(decimalSeparator))
					resultDecimal[0] = decimal.Parse(ntbFrom.Text.Replace(groupSeparator, ""));
				else
					resultDecimal[0] = int.Parse(ntbFrom.Text.Replace(groupSeparator, ""));
			if (!string.IsNullOrEmpty(ntbTo.Text))
				if (ntbTo.Text.Contains(decimalSeparator))
					resultDecimal[1] = decimal.Parse(ntbTo.Text.Replace(groupSeparator, ""));
				else
					resultDecimal[1] = int.Parse(ntbTo.Text.Replace(groupSeparator, ""));

			if (dtpFrom.Value != null)
				resultDateTime[0] = dtpFrom.Value;
			if (dtpTo.Value != null)
				resultDateTime[1] = dtpTo.Value;

			Close();
		}

        private void FormPrompt_Load(object sender, EventArgs e)
        {
            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On active le premier contrôle du formulaire
            this.ActiveControl = btnOk;
            SendKeys.Send("{TAB}{TAB}");
        }

	}
}
