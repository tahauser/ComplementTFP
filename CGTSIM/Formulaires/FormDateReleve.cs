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
    public partial class FormDateReleve : FormDialog
    {
        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);
        SqlConnection conTfp = Connection.ConnectApplication.CreateTfpLink(false);

        SqlDataAdapter daResult;
        DataTable dtResult;
        
        public FormDateReleve()
        {
            InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On initialise les contrôles avec les valeurs par défaut
            dtpDate.Value = DateTime.Today;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // On identifie la commande SQL
            SqlCommand sql = new SqlCommand("DernierReleve", con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 120;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres
            sql.Parameters.AddWithValue("@Date", dtpDate.Value);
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
            formBrowse.Text = "Effacer la date des derniers relevés";
            formBrowse.DisplayTable = dtResult;
            formBrowse.ShowSaveButton = formBrowse.ShowExcelButton = false;
            formBrowse.ShowDialog();

            // On libère les ressources
            formBrowse.Dispose();
            sql.Dispose();

            if (dtResult.Rows.Count > 0 && MessageBox.Show(string.Format("Désirez-vous effacer la date des {0} relevés affichés?", dtResult.Rows.Count), Application.ProductName + " - Effacer date dernier relevé", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                EffacerDateReleve(dtpDate.Text);
        }

        private void EffacerDateReleve(string dateReleve)
        {
            SqlCommand sql = null;

            try
            {
                // On identifie larequête de mise à jour
                sql = new SqlCommand(string.Format("UPDATE {0}.dbo.TFP_T_CR SET date_dern_imp_relv = NULL WHERE CONVERT(date, date_dern_imp_relv) = '{1}'", CGTSIM.Properties.Settings.Default.LienCourant, dateReleve), conTfp);
                sql.CommandType = CommandType.Text;

                // On lance la requête de mise à jour
                sql.Connection.Open();
                sql.ExecuteNonQuery();

                MessageBox.Show("L'effacement de la date des derniers relevés est complété.", Application.ProductName + " - Effacer date dernier relevé", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch
            {
                MessageBox.Show("Un problème a été signalé par l'application.\r\nL'effacement de la date des derniers relevés est annulé.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            finally
            {
                sql.Connection.Close();
                sql.Dispose();

                this.Close();
            }
        }

    }
}

                    


