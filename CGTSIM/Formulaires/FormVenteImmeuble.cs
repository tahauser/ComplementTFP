using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CustomLibrary;

namespace CGTSIM
{
    public partial class FormVenteImmeuble : FormDialog
    {
        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        SqlDataAdapter daResult;
        DataTable dtResult;
        
        public FormVenteImmeuble()
        {
            InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On initialise les contrôles avec les valeurs par défaut
            ntbEtape.Value = 370;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // On identifie la commande SQL
            SqlCommand sql = new SqlCommand((radioButton1.Checked ? "VenteImmeuble" : "NotificationNotaire"), con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 1200;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres
            if (radioButton1.Checked)
            {
                sql.Parameters.AddWithValue("@Incl_cadas", chkCadastre.Checked);
                sql.Parameters.AddWithValue("@Incl_adresse", chkAdresse.Checked);
                sql.Parameters.AddWithValue("@Incl_municipCP", chkMunicipCP.Checked);
            }
            sql.Parameters.AddWithValue("@No_etape", ntbEtape.Value);
            sql.Parameters.AddWithValue("@LienCourant", CGTSIM.Properties.Settings.Default.LienCourant);
            sql.Parameters.Add(par);

            WaitWindow.Set();

            // On remplit la "DataTable"
            dtResult = new DataTable();
           
            daResult = new SqlDataAdapter(sql);
            daResult.Fill(dtResult);
            
            WaitWindow.Clear();

            // On crée le formulaire d'affichage
            FormBrowse formBrowse = new FormBrowse();

            // On ajuste les propriétés du formulaire "formBrowse"
            if (radioButton1.Checked)
            {
                formBrowse.Text = "Liste des ventes d'immeuble";
                formBrowse.FileName = "VenteImmeuble";
            }
            else
			{
                formBrowse.Text = "Liste de notifications";
                formBrowse.FileName = "Notifications";
            }
            formBrowse.DisplayTable = dtResult;
            formBrowse.FilePath = System.IO.Path.GetTempPath();
            formBrowse.ShowDialog();

            // On libère les ressources
            formBrowse.Dispose();
               
            sql.Dispose();
        }

		private void radioButton_CheckedChanged(object sender, EventArgs e)
		{
            if (radioButton1.Checked)
                groupBox3.Enabled = true;
            else
                groupBox3.Enabled = false;
        }
    }
}

