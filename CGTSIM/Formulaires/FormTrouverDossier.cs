using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using CustomLibrary;
using Tracking;

namespace CGTSIM
{
    public partial class FormTrouverDossier : FormDialog
    {
        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        public FormTrouverDossier()
        {
            InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);
        }

        private void txtAdresse_TextChanged(object sender, EventArgs e)
        {
            if (txtAdresse.Text == string.Empty)
                lblInternet.Enabled = txtInternet.Enabled = lblNom.Enabled = txtNom.Enabled = lblCourriel.Enabled = txtCourriel.Enabled = true;
            else
                lblInternet.Enabled = txtInternet.Enabled = lblNom.Enabled = txtNom.Enabled = lblCourriel.Enabled = txtCourriel.Enabled = false;
        }
        private void txtInternet_TextChanged(object sender, EventArgs e)
        {
            if (txtInternet.Text == string.Empty)
                lblAdresse.Enabled = txtAdresse.Enabled = lblNom.Enabled = txtNom.Enabled = lblCourriel.Enabled = txtCourriel.Enabled = true;
            else
                lblAdresse.Enabled = txtAdresse.Enabled = lblNom.Enabled = txtNom.Enabled = lblCourriel.Enabled = txtCourriel.Enabled = false;
        }

        private void txtNom_TextChanged(object sender, EventArgs e)
        {
            if (txtNom.Text == string.Empty)
                lblCourriel.Enabled = txtCourriel.Enabled = lblAdresse.Enabled = txtAdresse.Enabled = lblInternet.Enabled = txtInternet.Enabled = true;
            else
                lblAdresse.Enabled = txtAdresse.Enabled = lblCourriel.Enabled = txtCourriel.Enabled = lblInternet.Enabled = txtInternet.Enabled = false;
        }

        private void txtCourriel_TextChanged(object sender, EventArgs e)
        {
            if (txtCourriel.Text == string.Empty)
                lblAdresse.Enabled = txtAdresse.Enabled = lblNom.Enabled = txtNom.Enabled = lblInternet.Enabled = txtInternet.Enabled = true;
            else
                lblAdresse.Enabled = txtAdresse.Enabled = lblNom.Enabled = txtNom.Enabled = lblInternet.Enabled = txtInternet.Enabled = false;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string sqlCmd;

            // On construit la requête
            if (txtAdresse.Text != string.Empty)
            {
                string[] splitAdresse = txtAdresse.Text.Split(',');
                string civique, nomVoie, searchVoie;

                if (splitAdresse.Length < 2)
                {
                    MessageBox.Show("Vous devez indiquer le numéro civique et le nom de la voie\r\npour la recherche par adresse.", Application.ProductName + " - Trouver", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (splitAdresse[0].Contains("%"))
                {
                    MessageBox.Show("Vous ne pouvez pas utiliser le caractère '%' dans le numéro civique.", Application.ProductName + " - Trouver", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                civique = splitAdresse[0].Trim();
                nomVoie = splitAdresse[1].Trim();

                searchVoie = (nomVoie.Contains("%") ? "LIKE" : "=");

                sqlCmd = string.Format("SELECT NO_DOSS AS No_dossier, ADR_FORM_RECH AS Adresse, TFP_E_UE_PROP.NO_INTERV_EXT AS No_Interv_ext, TFP_E_INTERV_EXT.NOM + COALESCE(', ' + TFP_E_INTERV_EXT.PRENOM, '') AS Proprio FROM {0}.dbo.TFP_E_UE INNER JOIN {0}.dbo.TFP_E_UE_ADR_IMM ON TFP_E_UE.ID_UE = TFP_E_UE_ADR_IMM.ID_UE INNER JOIN {0}.dbo.TFP_U_VOIE_PUBL ON TFP_E_UE_ADR_IMM.CODE_VOIE = TFP_U_VOIE_PUBL.CODE_VOIE INNER JOIN {0}.dbo.TFP_E_UE_PROP ON TFP_E_UE.ID_UE = TFP_E_UE_PROP.ID_UE AND TFP_E_UE_PROP.ORDRE = 1 INNER JOIN {0}.dbo.TFP_E_INTERV_EXT ON TFP_E_UE_PROP.NO_INTERV_EXT = TFP_E_INTERV_EXT.NO_INTERV_EXT WHERE TFP_E_UE_ADR_IMM.NO_CIV = '{1}' AND TFP_U_VOIE_PUBL.NOM_VOIE_PUBL {2} '{3}' ORDER BY NO_DOSS", CGTSIM.Properties.Settings.Default.LienCourant, civique, searchVoie, nomVoie);
            }
            else if (txtInternet.Text != string.Empty)
			{
                sqlCmd = string.Format("SELECT 'TFP-Internet' AS Source, TFP_W_MEMBRE_PROF.No_interv_ext, TFP_W_MEMBRE.Nom, TFP_W_MEMBRE.Prenom, TFP_W_MEMBRE_PROF.Adr_electrnq AS Courriel FROM {0}.dbo.TFP_W_MEMBRE_PROF LEFT JOIN {0}.dbo.TFP_W_MEMBRE ON TFP_W_MEMBRE_PROF.code_acces = TFP_W_MEMBRE.code_acces LEFT JOIN {0}.dbo.TFP_E_INTERV_EXT ON TFP_W_MEMBRE_PROF.NO_INTERV_EXT = TFP_E_INTERV_EXT.NO_INTERV_EXT WHERE tfp_w_membre.CODE_ACCES = '{1}'", CGTSIM.Properties.Settings.Default.LienCourant, txtInternet.Text);
            }
            else if (txtNom.Text != string.Empty)
            {
                string[] splitName = txtNom.Text.Split(',');
                string firstName, lastName, searchFirst, searchLast;

                if (splitName.Length == 2)
                {
                    firstName = splitName[1].Trim();
                    lastName = splitName[0].Trim();
                }
                else
                {
                    firstName = "";
                    lastName = txtNom.Text.Trim();
                }

                searchLast = (lastName.Contains("%") ? "LIKE" : "=");
                searchFirst = (firstName.Contains("%") ? "LIKE" : "=");

                if (firstName == string.Empty)
                    sqlCmd = string.Format("SELECT 'TFP-Windows' AS Source, No_interv_ext, Nom, Prenom, Adr_electrnq AS Courriel FROM {0}.dbo.TFP_E_INTERV_EXT WHERE Nom {1} '{2}'", CGTSIM.Properties.Settings.Default.LienCourant, searchLast, lastName);
                else
                    sqlCmd = string.Format("SELECT 'TFP-Windows' AS Source, No_interv_ext, Nom, Prenom, Adr_electrnq AS Courriel FROM {0}.dbo.TFP_E_INTERV_EXT WHERE Nom {1} '{2}' AND Prenom {3} '{4}'", CGTSIM.Properties.Settings.Default.LienCourant, searchLast, lastName, searchFirst, firstName);
            }
            else
            {
                if (txtCourriel.Text.Contains("%"))
                    sqlCmd = string.Format("SELECT 'TFP-Windows' AS Source, No_interv_ext, Nom, Prenom, Adr_electrnq AS Courriel FROM {0}.dbo.TFP_E_INTERV_EXT WHERE Adr_electrnq LIKE '{1}' UNION SELECT 'TFP-Internet' AS Source, No_interv_ext, Nom, Prenom, Adr_electrnq AS Courriel FROM {0}.dbo.TFP_W_MEMBRE_PROF INNER JOIN {0}.dbo.TFP_W_MEMBRE ON TFP_W_MEMBRE_PROF.code_acces = TFP_W_MEMBRE.code_acces WHERE Adr_electrnq LIKE '{1}'", CGTSIM.Properties.Settings.Default.LienCourant, txtCourriel.Text);
                else
                    sqlCmd = string.Format("SELECT 'TFP-Windows' AS Source, No_interv_ext, Nom, Prenom, Adr_electrnq AS Courriel FROM {0}.dbo.TFP_E_INTERV_EXT WHERE Adr_electrnq = '{1}' UNION SELECT 'TFP-Internet' AS Source, No_interv_ext, Nom, Prenom, Adr_electrnq AS Courriel FROM {0}.dbo.TFP_W_MEMBRE_PROF INNER JOIN {0}.dbo.TFP_W_MEMBRE ON TFP_W_MEMBRE_PROF.code_acces = TFP_W_MEMBRE.code_acces WHERE Adr_electrnq = '{1}'", CGTSIM.Properties.Settings.Default.LienCourant, txtCourriel.Text);
            }

            SqlCommand sql = new SqlCommand(sqlCmd, con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.Text;
            sql.CommandTimeout = 120;

            WaitWindow.Set();

            // On remplit la "DataTable"
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(sql);
            da.Fill(dt);

            WaitWindow.Clear();

            // On crée le formulaire d'affichage
            FormBrowse formBrowse = new FormBrowse();

            // On ajuste les propriétés du formulaire "formBrowse"
            formBrowse.Text = string.Format("Intervenant externe");
            formBrowse.DisplayTable = dt;
            formBrowse.FilePath = System.IO.Path.GetTempPath();
            formBrowse.FileName = "IntervenantExterne";
            formBrowse.ShowDialog();

            // On libère les ressources
            formBrowse.Dispose();
            sql.Dispose();
        }

	}
}
