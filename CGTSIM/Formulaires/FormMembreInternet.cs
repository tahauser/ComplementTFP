using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CustomLibrary;

namespace CGTSIM
{
    public partial class FormMembreInternet : FormDialog
    {
        // On crée les connexions
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);
        SqlConnection conTfp = Connection.ConnectApplication.CreateTfpLink(false);

        // On initialise la commande SQL
        SqlCommand sql;
        DataTable dt;
        SqlDataAdapter da;

        int intervenant;

        public FormMembreInternet(decimal intExt)
        {
            InitializeComponent();

            intervenant = (int)intExt;

            // On ajuste le titre du formulaire
            Text = string.Format("{0} - {1}", Text, intExt);

            // On charge les évènements du formulaire
            Load += new System.EventHandler(FormMembreInternet_Load);

            // On ajoute les gestionnaires d'évènements du "DataGridView" (grdIntervenant)
            grdIntervenant.CellFormatting += new DataGridViewCellFormattingEventHandler(grdIntervenant_CellFormatting);
        }

        private void FormMembreInternet_Load(object sender, EventArgs e)
        {
            // On identifie la commande SQL
            sql = new SqlCommand("MembreInternet", con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 1200;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres
            sql.Parameters.AddWithValue("@No_IntExt", intervenant);
            sql.Parameters.AddWithValue("@LienCourant", CGTSIM.Properties.Settings.Default.LienCourant);
            sql.Parameters.Add(par);

            // On change l'ordre des colonnes
            grdIntervenant.Columns["Code_acces"].DisplayIndex = 0;
            grdIntervenant.Columns["Nom"].DisplayIndex = 1;
            grdIntervenant.Columns["Tel_residence"].DisplayIndex = 2;
            grdIntervenant.Columns["Tel_bureau"].DisplayIndex = 3;
            grdIntervenant.Columns["Tel_mobile"].DisplayIndex = 4;
            grdIntervenant.Columns["Adr_courriel"].DisplayIndex = 5;
            grdIntervenant.Columns["Langue"].DisplayIndex = 6;
            grdIntervenant.Columns["Type_Emploi"].DisplayIndex = 7;
            grdIntervenant.Columns["Type_acces"].DisplayIndex = 8;
            grdIntervenant.Columns["Statut"].DisplayIndex = 9;

            // On rafraîchit la grille
            FormMembreInternet_Refresh(null, null);
        }

        private void FormMembreInternet_Refresh(object sender, EventArgs e)
        {
            WaitWindow.Set();

            // On remplit la "DataTable"
            dt = new DataTable();
            da = new SqlDataAdapter(sql);
            da.Fill(dt);

            WaitWindow.Clear();

            grdIntervenant.AutoGenerateColumns = false;
            grdIntervenant.DataSource = dt;
            grdIntervenant.Refresh();

            lblCount.Text = string.Format("{0:N0} ligne{1}", dt.Rows.Count, dt.Rows.Count > 1 ? "s" : "");
        }

        private void grdIntervenant_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            foreach (DataGridViewRow dr in grdIntervenant.Rows)
            {
                // On change la couleur des lignes pour l'intervenant maître
                if (dr.Cells["type_emploi"].Value.ToString() == "Maître")
                    dr.DefaultCellStyle.ForeColor = Color.Red;
                else
                    dr.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            int total = grdIntervenant.SelectedRows.Count, count = 0;
            
            if (total == 0)
            {
                MessageBox.Show("Vous devez sélectionner au moins un dossier.", Application.ProductName + " - Effacer", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            StringBuilder sb = new StringBuilder();

            // On vérifie si le membre maître est sélectionné et on conserve les membres sélectionnés
            foreach (DataGridViewRow dr in grdIntervenant.SelectedRows)
            {
                if (dr.Cells["type_emploi"].Value.ToString() == "Maître")
                    count++;
                else
                {
                    sb.Append("'");
                    sb.Append(dr.Cells["code_acces"].Value.ToString());
                    sb.Append("',");
                }
            }

            // On enlève la dernière virgule
            if (sb.Length > 0)
                sb.Remove(sb.Length - 1, 1);

            if (count > 0 && grdIntervenant.RowCount > 1)
            {
                MessageBox.Show("Le dossier maître ne peut être supprimé tant qu'il y a des employés.", Application.ProductName + " - Effacer", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (MessageBox.Show("Désirez-vous supprimer les dossiers sélectionnés?", Application.ProductName + " - Effacer", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                return;

            // On identifie la procédure stockée
            SqlCommand sqlCmd = new SqlCommand(string.Format("DELETE FROM {0}.dbo.tfp_w_membre WHERE code_acces IN ({1})", CGTSIM.Properties.Settings.Default.LienCourant, sb.ToString()), conTfp);
            sqlCmd.CommandType = CommandType.Text;

            try
            {
                sqlCmd.Connection.Open();
                sqlCmd.ExecuteScalar();
            }

            catch
            {
                MessageBox.Show("Un problème a été signalé par le serveur TFP.\r\nLe traitement demandé n'a pu être complété.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            finally
            {
                sqlCmd.Connection.Close();
                sqlCmd.Dispose();
            }

            // On rafraîchit la grille
            FormMembreInternet_Refresh(null, null);
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            StringBuilder sbQuery = new StringBuilder();
            bool changement, firstTime = true;

            // On récupère les lignes modifiées
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                changement = false;

                for (int col = 0; col < dt.Columns.Count; col++)
                {
    				if (!dt.Rows[row][col, DataRowVersion.Current].Equals(dt.Rows[row][col, DataRowVersion.Original]))
                    {
                        changement = true;
                        break;
                    }
                }

                if (changement)
                {
                    // On demande la confirmation qu'une seule fois
                    if (firstTime && MessageBox.Show("Désirez-vous mettre à jour les dossiers modifiés?", Application.ProductName + " - Mise à jour", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                        return;

                    firstTime = false;

                    // On construit la requête de mise à jour
                    sbQuery.Append("UPDATE ");
                    sbQuery.Append(CGTSIM.Properties.Settings.Default.LienCourant);
                    sbQuery.Append(".dbo.tfp_w_membre_prof SET");

                    sbQuery.Append(" Tfp_w_membre_prof.NO_TEL_RESID = ");
                    if (dt.Rows[row]["Tel_residence"].ToString().Replace(" ", "").Replace("-", "") == string.Empty)
                        sbQuery.Append("NULL,");
                    else
                    {
                        sbQuery.Append("'");
                        sbQuery.Append(dt.Rows[row]["Tel_residence"].ToString().Replace(" ", "").Replace("-", ""));
                        sbQuery.Append("',");
                    }

                    sbQuery.Append(" Tfp_w_membre_prof.NO_TEL_BUR = ");
                    if (dt.Rows[row]["Tel_bureau"].ToString().Replace(" ", "").Replace("-", "") == string.Empty)
                        sbQuery.Append("NULL,");
                    else
                    {
                        sbQuery.Append("'");
                        sbQuery.Append(dt.Rows[row]["Tel_bureau"].ToString().Replace(" ", "").Replace("-", ""));
                        sbQuery.Append("',");
                    }

                    sbQuery.Append(" Tfp_w_membre_prof.NO_TEL_MOBIL = ");
                    if (dt.Rows[row]["Tel_mobile"].ToString().Replace(" ", "").Replace("-", "") == string.Empty)
                        sbQuery.Append("NULL,");
                    else
                    {
                        sbQuery.Append("'");
                        sbQuery.Append(dt.Rows[row]["Tel_mobile"].ToString().Replace(" ", "").Replace("-", ""));
                        sbQuery.Append("',");
                    }

                    sbQuery.Append(" Tfp_w_membre_prof.ADR_ELECTRNQ = '");
                    sbQuery.Append(dt.Rows[row]["Adr_courriel"].ToString().Replace(" ", "").Replace("-", ""));
                    sbQuery.Append("',");

                    sbQuery.Append(" Tfp_w_membre_prof.TYPE_ACCES_WEB = ");
                    if (dt.Rows[row]["Type_acces"].ToString() == "Propriétaire")
                        sbQuery.Append("'1',");
                    else if (dt.Rows[row]["Type_acces"].ToString() == "Notaire")
                        sbQuery.Append("'2',");
                    else
                        sbQuery.Append("'4',");

                    sbQuery.Append(" Tfp_w_membre_prof.STATUT_MEMBRE = ");
                    if (dt.Rows[row]["Statut"].ToString() == "Valide")
                        sbQuery.Append("'1'");
                    else
                        sbQuery.Append("'2'");

                    sbQuery.Append(" WHERE Code_acces = '");
                    sbQuery.Append(dt.Rows[row]["Code_acces"].ToString());
                    sbQuery.Append("'");

                    // On identifie la procédure stockée
                    SqlCommand sqlCmd = new SqlCommand(sbQuery.ToString(), conTfp);
                    sqlCmd.CommandType = CommandType.Text;

                    try
                    {
                        sqlCmd.Connection.Open();
                        sqlCmd.ExecuteScalar();

                        WaitWindow.Set("Traitement complété.", WaitWindow.Action.NoWait);
                    }

                    catch
                    {
                        MessageBox.Show("Un problème a été signalé par le serveur TFP.\r\nLe traitement demandé n'a pu être complété.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }

                    finally
                    {
                        sqlCmd.Connection.Close();
                        sqlCmd.Dispose();
                    }

                    sbQuery.Clear();

                    // On rafraîchit la grille
                    FormMembreInternet_Refresh(null, null);
                }
            }
        }

        private void btnEnvoyer_Click(object sender, EventArgs e)
        {
            if (grdIntervenant.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vous devez sélectionner au moins un dossier.", Application.ProductName + " - Courriel", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (MessageBox.Show("Désirez-vous transmettre par courriel les codes d'accès\r\ndes dossiers sélectionnés?", Application.ProductName + " - Courriel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // On récupère les membres sélectionnés
                foreach (DataGridViewRow dr in grdIntervenant.SelectedRows)
                    sendMail(dr.Cells["Adr_courriel"].Value.ToString(), dr.Cells["Code_acces"].Value.ToString(), dr.Cells["Type_acces"].Value.ToString(), dr.Cells["Langue"].Value.ToString());
            }
        }

        private void sendMail(string mailTo, string codeAcces, string langue, string typeAcces)
        {
            string sujet, corps;

            if (langue == "Français")
                sujet = "Code d'accès oublié";
            else
                sujet = "Forgotten access code";

            if (typeAcces == "Propriétaire")
                if (langue == "Français")
                    corps = System.IO.File.ReadAllText(@"Gabarits\ProprietaireInternetFr.html");
                else
                    corps = System.IO.File.ReadAllText(@"Gabarits\ProprietaireInternetAn.html");
            else
                if (langue == "Français")
                    corps = System.IO.File.ReadAllText(@"Gabarits\MembreInternetFr.html");
                else
                    corps = System.IO.File.ReadAllText(@"Gabarits\MembreInternetAn.html");

            MailMessage mailMsg = new MailMessage();

            // On construit le courriel
            mailMsg.From = new MailAddress(CGTSIM.Properties.Settings.Default.CourrielTaxe);
            mailMsg.IsBodyHtml = true;
            mailMsg.Subject = sujet;
            mailMsg.Body = string.Format(corps, codeAcces); ;

#if DEBUG
            mailMsg.To.Add(CGTSIM.Properties.Settings.Default.CourrielResponsable);
#else
            mailMsg.To.Add(mailTo);
#endif

            // On identifie le serveur SMTP
            SmtpClient smtpClient = new SmtpClient(CGTSIM.Properties.Settings.Default.SmtpServer, Convert.ToInt32(25));
            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential();

            // On envoi le courriel
            smtpClient.Credentials = credentials;
            smtpClient.Send(mailMsg);

            // On libère les ressources
            smtpClient.Dispose();
            mailMsg.Dispose();
        }

    }
}
