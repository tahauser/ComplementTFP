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
    public partial class FormDecompteTypeNote : FormDialog
    {
        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        SqlDataAdapter daResult;
        DataTable dtResult;

        public FormDecompteTypeNote()
        {
            InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On trouve l'année scolaire courante
            DateTime current = new DateTime(DateTime.Today.Year, 6, 30);

            if (DateTime.Today <= current)
                current = current.AddYears(-1);
            
            // On initialise les valeurs
            dtpCreation1.Value = new DateTime(current.Year, 6, 30);
            dtpCreation2.Value = new DateTime(current.Year, 8, 15);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string sqlCmd = string.Format("SELECT TFP_N_NOTE_TYPE.Type_note, COUNT(TFP_N_NOTE_TYPE.Type_note) AS Nombre FROM {0}.dbo.TFP_N_NOTE INNER JOIN {0}.dbo.TFP_N_NOTE_TYPE ON TFP_N_NOTE.Id_note = TFP_N_NOTE_TYPE.Id_note WHERE TFP_N_NOTE_TYPE.Type_note IN (SELECT Code FROM dbo.TypeNote WHERE Decompte_note = 1) AND TFP_N_NOTE.Date_creat BETWEEN @Debut AND @Fin GROUP BY TFP_N_NOTE_TYPE.Type_note ORDER BY TFP_N_NOTE_TYPE.Type_note", CGTSIM.Properties.Settings.Default.LienCourant);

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
            formBrowse.Text = "Décompte par type de note";
            formBrowse.DisplayTable = dtResult;
            formBrowse.FilePath = System.IO.Path.GetTempPath();
            formBrowse.FileName = "DecompteTypeNote";
            formBrowse.ShowDialog();

            // On libère les ressources
            formBrowse.Dispose();
            sql.Dispose();
        }

    }
}
