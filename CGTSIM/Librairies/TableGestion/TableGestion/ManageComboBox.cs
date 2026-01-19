using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;

namespace TableGestion
{
    /// <summary>
    /// Classe personnalisée pour la gestion des listes déroulantes à partir de la table gestion
    /// </summary>
    public static class ManageComboBox
    {
        /// <summary>
        /// Crée un "ComboBox" pour formulaire à partir de la table de gestion
        /// </summary>
        /// <param name="nom">Nom de la table liée</param>
        /// <param name="display">Valeur affichée</param>
        /// <param name="largeur">Largeur de la liste déroulante (0 = défaut)</param>
        /// <param name="cbx">Nom du "ComboBox"</param>
        /// <param name="con">Nom de la connexion SQL</param>
        /// <param name="dv">Nom du 'DataView' pour le filtrage</param>
        /// <param name="defaut">Valeur par défaut</param>
        public static void LoadComboBox(string nom, string display, int largeur, ref ComboBox cbx, ref SqlConnection con, ref DataView dv, ref int defaut)
        {
            // On ajuste l'ordre de tri
            string ordre = display.ToLower();

            if (ordre == "abrege")
                ordre = "IIF(Abrege IS NULL, Code, Abrege)";

            // On construit la commande SQL
            string selectCommand = string.Format("SELECT Code, Description, IIF(Abrege IS NULL, RTRIM(Code), Abrege) AS Abrege, RTRIM(Code) + ' - ' + Description AS Affichage, Actif, Defaut FROM TableGestion WHERE Nom = '{0}' ORDER BY {1}", nom, ordre);

            // On charge les données à partir de la table de gestion
            SqlDataAdapter da = new SqlDataAdapter(selectCommand, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dv = new DataView(dt);

            // On trouve la valeur par défaut
            DataRow[] defRow = dt.Select("Defaut = 1");
            defaut = (defRow.Length == 0 ? -1 : dt.Rows.IndexOf(defRow[0]));

            // On initialise le "ComboBox"
            cbx.DataSource = dv;
            cbx.DisplayMember = display;
            cbx.ValueMember = "Code";
            cbx.DropDownWidth = (largeur == 0 ? cbx.Width : largeur);
            cbx.SelectionLength = 0;

            cbx.Enter += new System.EventHandler(cbx_Enter);
            cbx.Leave += new System.EventHandler(cbx_Leave);
        }

        private static void cbx_Enter(object sender, EventArgs e)
        {
            // On conserve la valeur actuelle du "ComboBox"
            object oldValue = ((ComboBox)sender).SelectedValue;

            // On active le filtre du "ComboBox"
            ((DataView)((ComboBox)sender).DataSource).RowFilter = "Actif = 1";
            ((ComboBox)sender).SelectedValue = (oldValue == null ? "" : oldValue);
        }

        private static void cbx_Leave(object sender, EventArgs e)
        {
            // On simule le "AutoComplete" pour corriger le problème aléatoire
            if (!string.IsNullOrWhiteSpace(((ComboBox)sender).Text))
                if (((ComboBox)sender).AutoCompleteMode == AutoCompleteMode.SuggestAppend || ((ComboBox)sender).AutoCompleteMode == AutoCompleteMode.Append)
                    ((ComboBox)sender).SelectedIndex = ((ComboBox)sender).FindString(((ComboBox)sender).Text);
        }

        /// <summary>
        /// Crée un "ComboBox" colonne pour "DataGridView" à partir de la table de gestion
        /// </summary>
        /// <param name="nom">Nom de la table liée</param>
        /// <param name="display">Valeur affichée</param>
        /// <param name="largeur">Largeur de la liste déroulante (0 = défaut)</param>
        /// <param name="obligatoire">Indique si la saisie est obligatoire</param>
        /// <param name="cbc">Nom du "ComboBox"</param>
        /// <param name="con">Nom de la connexion SQL</param>
        /// <param name="defaut">Valeur par défaut</param>
        public static void LoadComboBoxColumn(string nom, string display, int largeur, bool obligatoire, ref DataGridViewComboBoxColumn cbc, ref SqlConnection con, ref string defaut)
        {
            // On ajuste l'ordre de tri
            string ordre = display.ToLower();

            if (ordre == "abrege")
                ordre = "IIF(Abrege IS NULL, Code, Abrege)";

            // On construit la commande SQL
            string selectCommand = string.Format("SELECT Code, IIF(Actif = 1, '', '(Inactif) ') + Description AS Description, IIF(Actif = 1, '', '(i) ') + IIF(Abrege IS NULL, RTRIM(Code), Abrege) AS Abrege, IIF(Actif = 1, '', '(Inactif) ') + RTRIM(Code) + ' - ' + Description AS Affichage, Actif, Defaut FROM TableGestion WHERE Nom = '{0}' ORDER BY Actif DESC, {1}", nom, ordre);

            if (!obligatoire)
                selectCommand = "SELECT '' AS Code, '' AS Description, '' AS Abrege, '' AS Affichage, 1 AS Actif, 0 AS Defaut UNION " + selectCommand;

            // On charge les données à partir de la table de gestion
            SqlDataAdapter da = new SqlDataAdapter(selectCommand, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            // On trouve la première valeur affichée du "ComboBoxColumn"
            string firstValue = (obligatoire ? dt.Rows[0]["Code"].ToString() : null);

            // On trouve la valeur par défaut
            DataRow[] defRow = dt.Select("Defaut = 1");
            defaut = (defRow.Length == 0 ? firstValue : defRow[0]["Code"].ToString());

            // On initialise le "ComboBoxColumn"
            cbc.DataSource = dt;
            cbc.DisplayMember = display;
            cbc.ValueMember = "Code";
            cbc.DropDownWidth = (largeur == 0 ? cbc.Width : largeur);

            cbc.DefaultCellStyle.NullValue = "<Choisir>";
            cbc.DefaultCellStyle.DataSourceNullValue = DBNull.Value;
        }

    }
}
