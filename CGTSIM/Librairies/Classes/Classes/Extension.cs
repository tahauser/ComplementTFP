using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace CustomExtentions
{

	#region StringExtension
	/// <summary>
	/// Classe personnalisée pour la gestion des chaînes de caractères
	/// </summary>
	public static class StringExtension
	{
        static StringBuilder sb = new StringBuilder();

        /// <summary>
		/// Vérifie si la chaîne ne contient que des caractères
		/// </summary>
		/// <param name="source">Chaîne de caractère</param>
		/// <returns></returns>
		public static bool ContainsOnlyLetters(this string source)
		{
			return ContainsOnlyLetters(source, string.Empty);
		}

		/// <summary>
		/// Vérifie si la chaîne ne contient que des caractères
		/// </summary>
		/// <param name="source">Chaîne de caractère</param>
		/// <param name="extraCharAllowed">Caractères additionnels permis</param>
		/// <returns></returns>
		public static bool ContainsOnlyLetters(this string source, string extraCharAllowed)
		{
			char[] chaine = source.TrimEnd().ToCharArray();

			foreach (char lettre in chaine)
				if (!char.IsLetter(lettre) & !extraCharAllowed.Contains(lettre.ToString()))
					return false;

			return true;
		}

		/// <summary>
		/// Retourne le nombre de répétition d'un caractère dans une chaîne
		/// </summary>
		/// <param name="source">Chaîne de caractère</param>
		/// <param name="character">Chaîne recherchée</param>
		/// <returns></returns>
		public static int CountCharacterOccurrence(this string source, string character)
		{
			return (source.Length - source.Replace(character, "").Length) / character.Length;
		}

		/// <summary>
		/// Retourne la position d'un caractère dans une chaîne
		/// </summary>
		/// <param name="source">Chaîne de caractère</param>
		/// <param name="character">Chaîne recherché</param>
		/// <returns></returns>
		public static int FindCharacterPosition(this string source, string character)
		{
			return FindCharacterPosition(source, character, 1);
		}

		/// <summary>
		/// Retourne la position de la n-ième répétition d'un caractère dans une chaîne
		/// </summary>
		/// <param name="source">Chaîne de caractère</param>
		/// <param name="character">Caractère recherché</param>
		/// <param name="occurrence">Répétition</param>
		/// <returns></returns>
		public static int FindCharacterPosition(this string source, string character, int occurrence)
		{
			int compteur = 0;

			for (int x = 0; x < source.Length; x++)
			{
				if (source.Substring(x, character.Length) == character)
					compteur++;

				if (compteur == occurrence)
					return x;
			}

			return 0;
		}

		/// <summary>
        /// Double les apostrophes dans une chaîne de caractères
        /// </summary>
		/// <param name="source">Chaîne de caractère</param>
		/// <returns></returns>
        public static string AddSecondQuote(this string source)
        {
            return source.Replace("'", "''");
        }
                
        /// <summary>
		/// Enlève tous les accents français d'une chaîne de caractères
		/// </summary>
		/// <param name="source">Chaîne de caractère</param>
		/// <returns></returns>
		public static string RemoveAccent(this string source)
		{
			char[] chaine = source.ToCharArray();

			for (int x = 0; x < chaine.Length; x++)
			{
				switch (chaine[x])
				{
					case 'à':case 'â':
						chaine[x] = 'a';
						break;
					case 'À':case 'Â':
						chaine[x] = 'A';
						break;
					case 'é':case 'è':case 'ê':case 'ë':
						chaine[x] = 'e';
						break;
					case 'É':case 'È':case 'Ê':case 'Ë':
						chaine[x] = 'E';
						break;
					case 'î':case 'ï':
						chaine[x] = 'i';
						break;
					case 'Î':case 'Ï':
						chaine[x] = 'I';
						break;
					case 'ô':
						chaine[x] = 'o';
						break;
					case 'Ô':
						chaine[x] = 'O';
						break;
					case 'ù':case 'û':
						chaine[x] = 'u';
						break;
					case 'Ù':case 'Û':
						chaine[x] = 'U';
						break;
					case 'ç':
						chaine[x] = 'c';
						break;
					case 'Ç':
						chaine[x] = 'C';
						break;
				}
			}
			return new string(chaine);
		}

        /// <summary>
        /// Enlève de la première chaîne tous les caractères compris dans la deuxième
        /// </summary>
        /// <param name="source">Chaîne de caractère</param>
        /// <param name="character">Caractères à retirer</param>
        /// <returns></returns>
        public static string RemoveCharacters(this string source, string character)
        {
            sb.Clear();
            sb.Append(source);

            char[] chaine = character.ToCharArray();

            for (int x = 0; x < chaine.Length; x++)
                sb.Replace(chaine[x].ToString(), "");

            return sb.ToString();
        }
    
        /// <summary>
        /// Enlève tous les caractères de la chaîne
        /// </summary>
        /// <param name="source">Chaîne de caractère</param>
        /// <returns></returns>
        public static string RemoveAllCharacters(this string source)
        {
            sb.Clear();

            for (int x = 0; x < source.Length; x++)
                if ("0123456789".Contains(source[x].ToString()))
                    sb.Append(source[x].ToString());

            return sb.ToString();
        }

    }
	#endregion

	#region NumberExtension
	/// <summary>
	/// Classe personnalisée pour la gestion des nombres
	/// </summary>
	public static class NumberExtension
	{
		/// <summary>
		/// Remplace le séparateur décimal par celui du panneau de configuration
		/// </summary>
		/// <param name="source">Chaîne de caractères représentant un nombre décimal</param>
		/// <returns></returns>
		public static string ReplaceDecimalSeparator(this string source)
		{
			return source.Replace(".", System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);
		}

	}
	#endregion

    #region ListBoxExtension
	/// <summary>
	/// Classe personnalisée pour la gestion des nombres
	/// </summary>
    public static class ListBoxExtension
    {
        /// <summary>
        /// Simulation de la fonction "Sélectionner tout"<para/>Vérifie si on a fait la séquence de touche 'Ctrl+A' et sélectionne tout si c'est le cas
        /// </summary>
        /// <param name="sender">Liste déroulante permettant la sélection multiple</param>
        /// <param name="e">"KeyEventArgs" de la méthode "KeyPress"</param>
        /// <returns></returns>
        public static void listBox_CheckIfSelectAll(this object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.A)
            {
                SelectionMode currentMode = ((ListBox)sender).SelectionMode;

                if (currentMode == SelectionMode.MultiSimple || currentMode == SelectionMode.MultiExtended)
                {
                    // On doit changer le "SelectionMode" en mode "MultiSimple" pour que ça fonctionne
                    ((ListBox)sender).SelectionMode = SelectionMode.MultiSimple;

                    for (int x = 0; x < ((ListBox)sender).Items.Count; x++)
                        ((ListBox)sender).SetSelected(x, true);

                    // On replace le "SelectionMode" à sa valeur originale
                    ((ListBox)sender).SelectionMode = currentMode;

                    // On repositionne le curseur sur le premier élément
                    ((ListBox)sender).TopIndex = 0;

                    e.Handled = true;
                }
            }
        }
    }
    #endregion

}