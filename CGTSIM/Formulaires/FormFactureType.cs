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
    public partial class FormFactureType : FormDialog
    {
        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        SqlDataAdapter daResult;
        DataTable dtResult;
        
        public FormFactureType()
        {
            InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On initialise les valeurs
            dtpCreation1.Value = dtpCreation2.Value = DateTime.Today;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string typeNote, sqlSubQuery, sqlCmd;

            // On crée la sous-requête
            if (radioButton1.Checked)
            {
                sqlSubQuery = "SELECT Code FROM dbo.TypeNote WHERE Avant_facturation = 1";
                typeNote = "Avant facturation";
            }
            else
            {
                sqlSubQuery = "SELECT Code FROM dbo.TypeNote WHERE Apres_facturation = 1";
                typeNote = "Après facturation";
            }

            sqlCmd = string.Format("SELECT DISTINCT TFP_E_UE.No_doss AS No_dossier FROM {0}.dbo.TFP_E_UE INNER JOIN {0}.dbo.TFP_N_NOTE ON TFP_E_UE.Id_ue = TFP_N_NOTE.No_cle_note INNER JOIN {0}.dbo.TFP_N_NOTE_TYPE ON TFP_N_NOTE.Id_note = TFP_N_NOTE_TYPE.Id_note INNER JOIN {0}.dbo.TFP_P_TYPE_NOTE ON TFP_N_NOTE_TYPE.Type_note = TFP_P_TYPE_NOTE.Type_note WHERE TFP_N_NOTE.Date_creat BETWEEN @Debut AND @Fin AND TFP_N_NOTE.Util_creat <> 'GRICSWEB' AND TFP_N_NOTE_TYPE.Type_note IN ({1}) ORDER BY TFP_E_UE.No_doss", CGTSIM.Properties.Settings.Default.LienCourant, sqlSubQuery);

            // On identifie la commande SQL
            SqlCommand sql = new SqlCommand(sqlCmd, con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.Text;
            sql.CommandTimeout = 120;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres
            sql.Parameters.AddWithValue("@Debut", dtpCreation1.Value);
            sql.Parameters.AddWithValue("@Fin", dtpCreation2.Value.AddDays(1));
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
            formBrowse.Text = string.Format("Factures selon les types de note - {0}", typeNote);
            formBrowse.DisplayTable = dtResult;
            formBrowse.FilePath = System.IO.Path.GetTempPath();
            formBrowse.FileName = "FacturesTypesNote";
            formBrowse.ShowDialog();

            // On libère les ressources
            formBrowse.Dispose();
            sql.Dispose();
        }

    }
}
