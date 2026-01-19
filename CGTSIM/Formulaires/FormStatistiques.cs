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
    public partial class FormStatistiques : FormDialog
    {
        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        SqlDataAdapter da, daResult;
        DataTable dtType, dtUser, dtResult;
        
        public FormStatistiques()
        {
            InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On initialise les valeurs
            dtpCreation1.Value = dtpCreation2.Value = DateTime.Today.AddDays(-1);

            // On charge les évènements du formulaire
            Load += new System.EventHandler(FormStatistiques_Load);
        }

        private void FormStatistiques_Load(object sender, EventArgs e)
        {
            WaitWindow.Set();

            // On charge les types de note à partir du serveur TFP courant
            da = new SqlDataAdapter(string.Format("SELECT DISTINCT Type_note FROM {0}.dbo.TFP_N_NOTE_TYPE ORDER BY Type_note", CGTSIM.Properties.Settings.Default.LienCourant), con);
            dtType = new DataTable();
            da.Fill(dtType);
            listNote.DataSource = dtType;
            listNote.DisplayMember = listNote.ValueMember = "Type_note";

                    // On charge les utilisateurs à partir du serveur TFP courant
            da = new SqlDataAdapter(string.Format("SELECT DISTINCT Code_util FROM {0}.dbo.TFP_O_CODE_UTIL WHERE TFP_O_CODE_UTIL.Date_fin_valid IS NULL OR TFP_O_CODE_UTIL.Date_fin_valid >= GETDATE() AND (TFP_O_CODE_UTIL.Nom_util NOT LIKE '%INACTIF%' AND TFP_O_CODE_UTIL.Direc NOT LIKE '%INACTIF%') ORDER BY Code_util", CGTSIM.Properties.Settings.Default.LienCourant), con);
            dtUser = new DataTable();
            da.Fill(dtUser);
            listUser.DataSource = dtUser;
            listUser.DisplayMember = listUser.ValueMember = "Code_util";

                    da.Dispose();

            WaitWindow.Clear();

            radioButton_CheckedChanged(null, null);
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                groupBox3.Enabled = true;
                groupBox4.Enabled = false;
            }
            else if (radioButton2.Checked)
            {
                groupBox3.Enabled = false;
                groupBox4.Enabled = true;
            }
            else    // radioButton3.Checked || radioButton4.Checked
            {
                groupBox3.Enabled = true;
                groupBox4.Enabled = true;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string selectedNote = CreateItemList(listNote);
 
            if (groupBox3.Enabled && selectedNote == "")
            {
                MessageBox.Show("Vous devez sélectionner au moins un type de note.", Application.ProductName + " - Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string selectedUser = CreateItemList(listUser);

            if (groupBox4.Enabled && selectedUser == "")
            {
                MessageBox.Show("Vous devez sélectionner au moins un utilisateur.", Application.ProductName + " - Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string sqlCmd, typeStat;

            // On crée la requête
            if (radioButton1.Checked)
            {
                sqlCmd = string.Format("SELECT CONVERT(varchar(10), TFP_N_NOTE.Date_creat, 111) AS Date_creation, TFP_N_NOTE_TYPE.Type_note, COUNT(TFP_N_NOTE_TYPE.Id_note) AS Nombre FROM {0}.dbo.TFP_N_NOTE INNER JOIN {0}.dbo.TFP_N_NOTE_TYPE ON TFP_N_NOTE.Id_note = TFP_N_NOTE_TYPE.Id_note WHERE TFP_N_NOTE_TYPE.Type_note IN ({1}) AND TFP_N_NOTE.Date_creat BETWEEN @Debut AND @Fin GROUP BY CONVERT(varchar(10), TFP_N_NOTE.Date_creat, 111), TFP_N_NOTE_TYPE.Type_note ORDER BY Date_creation, Type_note", CGTSIM.Properties.Settings.Default.LienCourant, selectedNote);
                typeStat = "Par types de note";
            }
            else if (radioButton2.Checked)
            {
                sqlCmd = string.Format("SELECT CONVERT(varchar(10), TFP_N_NOTE.Date_creat, 111) AS Date_creation, TFP_N_NOTE.Util_creat AS Utilisateur, COUNT(TFP_N_NOTE_TYPE.Id_note) AS Nombre FROM {0}.dbo.TFP_N_NOTE INNER JOIN {0}.dbo.TFP_N_NOTE_TYPE ON TFP_N_NOTE.Id_note = TFP_N_NOTE_TYPE.Id_note WHERE TFP_N_NOTE.Util_creat IN ({1}) AND TFP_N_NOTE.Date_creat BETWEEN @Debut AND @Fin GROUP BY CONVERT(varchar(10), TFP_N_NOTE.Date_creat, 111), TFP_N_NOTE.Util_creat ORDER BY Date_creation, Util_creat", CGTSIM.Properties.Settings.Default.LienCourant, selectedUser);
                typeStat = "Par codes d'usager";
            }
            else if (radioButton3.Checked)
            {
                sqlCmd = string.Format("SELECT CONVERT(varchar(10), TFP_N_NOTE.Date_creat, 111) AS Date_creation, TFP_N_NOTE_TYPE.Type_note, TFP_N_NOTE.Util_creat AS Utilisateur, COUNT(TFP_N_NOTE_TYPE.Id_note) AS Nombre FROM {0}.dbo.TFP_N_NOTE INNER JOIN {0}.dbo.TFP_N_NOTE_TYPE ON TFP_N_NOTE.Id_note = TFP_N_NOTE_TYPE.Id_note WHERE TFP_N_NOTE_TYPE.Type_note IN ({1}) AND TFP_N_NOTE.Util_creat IN ({2}) AND TFP_N_NOTE.Date_creat BETWEEN @Debut AND @Fin GROUP BY CONVERT(varchar(10), TFP_N_NOTE.Date_creat, 111), TFP_N_NOTE_TYPE.Type_note, TFP_N_NOTE.Util_creat ORDER BY Date_creation, Type_note, Util_creat", CGTSIM.Properties.Settings.Default.LienCourant, selectedNote, selectedUser);
                typeStat = "Par types de note par usagers";
            }
            else    // radioButton4.Checked
            {
                sqlCmd = string.Format("SELECT CONVERT(varchar(10), TFP_N_NOTE.Date_creat, 111) AS Date_creation, TFP_N_NOTE.Util_creat AS Utilisateur, TFP_N_NOTE_TYPE.Type_note, COUNT(TFP_N_NOTE_TYPE.Id_note) AS Nombre FROM {0}.dbo.TFP_N_NOTE INNER JOIN {0}.dbo.TFP_N_NOTE_TYPE ON TFP_N_NOTE.Id_note = TFP_N_NOTE_TYPE.Id_note WHERE TFP_N_NOTE.Util_creat IN ({1}) AND TFP_N_NOTE_TYPE.Type_note IN ({2}) AND TFP_N_NOTE.Date_creat BETWEEN @Debut AND @Fin GROUP BY CONVERT(varchar(10), TFP_N_NOTE.Date_creat, 111), TFP_N_NOTE.Util_creat, TFP_N_NOTE_TYPE.Type_note ORDER BY Date_creation, Util_creat, Type_note", CGTSIM.Properties.Settings.Default.LienCourant, selectedUser, selectedNote);
                typeStat = "Par usagers par types de note";
            }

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
            formBrowse.Text = string.Format("Statistiques TFP - {0}", typeStat);
            formBrowse.DisplayTable = dtResult;
            formBrowse.FilePath = System.IO.Path.GetTempPath();
            formBrowse.FileName = "Statistiques";
            formBrowse.ShowDialog();

            // On libère les ressources
            formBrowse.Dispose();
            sql.Dispose();
        }

        private string CreateItemList(CustomControl.CustomListBox listBox)
        {
            // On initialise le "StringBuilder"
            StringBuilder sb = new StringBuilder();

            foreach (DataRowView item in listBox.SelectedItems)
            {
                sb.Append("'");
                sb.Append(item.Row[0].ToString());
                sb.Append("',");
            }

            // On enlève la dernière virgule
            if (sb.Length > 0)
                sb.Remove(sb.Length - 1, 1);

            return sb.ToString();
        }

    }
}
