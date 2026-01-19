using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExpertPdf;
using CustomLibrary;
using CustomExtentions;

namespace CGTSIM
{
    public partial class FormIndexageArchive : FormDialog
    {
        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);
        
        // On trouve les répertoires des archives
        string[] dir = CGTSIM.Properties.Settings.Default.DuplicataDocument.Split(';');
        
        public FormIndexageArchive()
        {
            InitializeComponent();

            // On charge les évènements du formulaire
            Load += new System.EventHandler(FormIndexageArchive_Load);
        }

        private void FormIndexageArchive_Load(object sender, EventArgs e)
        {
            SqlCommand sql = new SqlCommand();
            sql.Connection = con;

            try
            {
                sql.Connection.Open();

                // On trouve la dernière année d'indexage des factures
                sql.CommandText = "SELECT MAX(Annee) FROM FactureReference";

                dir[0] = Path.Combine(dir[0], sql.ExecuteScalar().ToString());

                // On trouve la dernière année d'indexage des relevés
                sql.CommandText = "SELECT MAX(Annee) FROM ReleveReference";

                dir[1] = Path.Combine(dir[1], sql.ExecuteScalar().ToString());

                sql.Connection.Close();
            }

            finally
            {
                sql.Dispose();
            }

            radioButton_CheckedChanged(null, null);
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            // On défini les répertoires par défaut
            getDirControl.DefaultDir = getDirControl.txtFichier.Text = (radioButton1.Checked ? dir[0] : dir[1]);

            // On charge l'information des documents archivés
            getDirControl_Leave(null, null);
        }

        private void getDirControl_Leave(object sender, EventArgs e)
        {
            // On récupère le répertoire de base à partir du répertoire sélectionné
            string repertoire = getDirControl.txtFichier.Text.Substring(getDirControl.txtFichier.Text.Length - 4);
            
            int annee;

            int.TryParse(repertoire, out annee);

            if (annee < 2000)
            {
                MessageBox.Show("Le répertoire choisi est invalide.\r\nImpossible de récupérer les informations d'indexage.", Application.ProductName + " - Indexage", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string sqlCmd;

            // On identifie la commande de sélection d'information des documents archivés
            if (radioButton1.Checked)
                sqlCmd = string.Format("SELECT Fichier, COUNT(*) AS Nombre, SUM(FactureDetail.Total) AS Total FROM FactureReference JOIN FactureDetail ON FactureReference.Annee = FactureDetail.Annee AND FactureReference.Reference = FactureDetail.Reference WHERE FactureReference.Annee = {0} GROUP BY Fichier", annee);
            else
                sqlCmd = string.Format("SELECT Fichier, COUNT(*) AS Nombre, SUM(ReleveDetail.Total) AS Total FROM ReleveReference JOIN ReleveDetail ON ReleveReference.Annee = ReleveDetail.Annee AND ReleveReference.Reference = ReleveDetail.Reference WHERE ReleveReference.Annee = {0} GROUP BY Fichier", annee);

            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dtDocument;

            try
            {
                // On charge les informations d'indexage des documents
                da.SelectCommand = new SqlCommand(sqlCmd, con);
                dtDocument = new DataTable();

                da.FillSchema(dtDocument, SchemaType.Source);
                da.Fill(dtDocument);
                da.Dispose();

                grdIndexage.AutoGenerateColumns = false;
                grdIndexage.DataSource = dtDocument;

                grdIndexage.Columns["Fichier"].Width = 255;
                grdIndexage.Columns["Nombre"].Width = 100;
                grdIndexage.Columns["Total"].Width = 150;

                // On désactive le tri par colonne du "DataGridView"
                foreach (DataGridViewColumn column in grdIndexage.Columns)
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            catch
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nLe détail de l'indexage demandé ne peut pas s'afficher.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            finally
            {
                da.Dispose();
            }

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // On récupère l'année à partir du répertoire sélectionné
            int annee = int.Parse(getDirControl.txtFichier.Text.Substring(getDirControl.txtFichier.Text.Length - 4, 4));
            
            SqlCommand sql = new SqlCommand();

            if (radioButton1.Checked)
                sql.CommandText = string.Format("SELECT COUNT(*) FROM FactureReference WHERE Annee = {0}", annee);
            else
                sql.CommandText = string.Format("SELECT COUNT(*) FROM ReleveReference WHERE Annee = {0}", annee);

            sql.Connection = con;
            sql.Connection.Open();

            int count = (int)sql.ExecuteScalar();

            sql.Connection.Close();
            sql.Dispose();

            if (count > 0 && MessageBox.Show("Les documents du répertoire choisi ont déjà été indexés.\r\nDésirez-vous recommencer?", Application.ProductName + " - Indexage", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            DirectoryInfo dirInfo = new DirectoryInfo(getDirControl.txtFichier.Text);
            FileInfo[] files = dirInfo.GetFiles("*.pdf");

            if (files.Length == 0)
            {
                MessageBox.Show("Il n'y a aucun fichier PDF dans le répertoire indiqué.", Application.ProductName + " - Indexage", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string source, target;

            for (int x = 0; x < files.Length; x++)
            {
                source = Path.Combine(getDirControl.txtFichier.Text, files[x].Name);
                target = source.Replace(".pdf", ".txt");

                if (!File.Exists(target))
                {
                    MessageBox.Show("Assurez-vous que tous les fichiers PDF ont été convertis en format texte avec 'Zilla PDF to TXT' avant de continuer.\r\nN'oubliez-pas d'activer le bris de page dans les options.", Application.ProductName + " - Indexage", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    break;
                }

                if (File.Exists(target))
                {
                    if (radioButton1.Checked)
                        IndexageFacture(target, annee, x + 1);
                    else
                        IndexageReleve(target, annee, x + 1);

                    InsertTxtFile(Path.GetFileName(source), annee, x + 1);
                }
            }

            // On recharge l'information des documents archivés
            getDirControl_Leave(null, null);
        }

		private void IndexageFacture(string source, int annee, int reference)
        {
            WaitWindow.Set("Indexage des factures annuelles", WaitWindow.Action.NoWaitStayUp);

            string zero = "0.00".Replace(".", CultureInfo.CurrentUICulture.NumberFormat.NumberDecimalSeparator);

            string orgLine, txtLine, dossier, montant;
            bool newPage = false;
            int pageCount = 1, facteur = 1, parseValue;
            decimal total = 0;

            string[] facture = new string[8];

            // On initialise la matrice
            facture[0] = facture[1] = facture[2] = facture[3] = facture[4] = facture[6] = facture[7] = "";
            facture[5] = zero;

            // On ouvre le fichier source
            StreamReader textFile = new StreamReader(source, System.Text.Encoding.GetEncoding(1252), false, 128);

            using (System.IO.StreamWriter txtFile = new System.IO.StreamWriter(Path.Combine(Path.GetTempPath(), "IndexageFacture.txt")))
            {
                while (!textFile.EndOfStream)
                {
                    orgLine = textFile.ReadLine();
                    txtLine = orgLine.ToUpper().Trim();

                    if (pageCount == 1 || (orgLine.Contains("\f") && txtLine != ""))
                        newPage = true;

                    // On trouve le début de la page et on insère un nouvel enregistrement
                    if (newPage && (txtLine.Contains("NUMÉRO DE COMPTE") || txtLine.Contains("ACCOUNT NUMBER")))
                    {
                        // Si ce n'est pas un numéro de dossier, on saute 1 ligne de plus
                        while (!txtLine.Contains("-"))
                            txtLine = textFile.ReadLine().ToUpper().Trim();

                        dossier = txtLine.Replace("-", "");

                        WaitWindow.ChangeMessage(string.Format("{0}{1} - {2}", Path.GetFileNameWithoutExtension(source), ".PDF", dossier));

                        // On écrit le contenu de la matrice dans le fichier texte
                        if (facture[0] != "")
                        {
                            if ((facture[6] == "" || facture[6] == zero) && facture[7] != "")
                            {
                                facture[6] = facture[7];
                                facture[7] = zero;
                            }

                            for (int x = 0; x < facture.Length; x++)
                                txtFile.Write(facture[x].Replace(",", ".") + ";");

                            txtFile.WriteLine();
                        }

                        // On initialise la matrice
                        facture[0] = annee.ToString();
                        facture[1] = reference.ToString();
                        facture[2] = pageCount.ToString();
                        facture[3] = dossier;
                        facture[4] = "";
                        facture[5] = zero;
                        facture[6] = facture[7] = "";

                        facteur = 1;
                        total = 0;

                        pageCount++;

                        newPage = false;
                    }

                    // On trouve le numéro d'intervenant
                    if (txtLine.Contains("IDENTIFICATION - SITE WEB") || txtLine.Contains("ID NUMBER - WEB SITE"))
                    {
                        // Si ce n'est pas un numéro d'intervenant, on saute 1 ligne de plus
                        while (!int.TryParse(txtLine.Substring(0, Math.Min(txtLine.Length, 8)), out parseValue))
                            txtLine = textFile.ReadLine().ToUpper().Trim();

                        // On identifie l'intervenant externe
                        if (facture[4] == "")
                            facture[4] = txtLine.Substring(0, 7);
                    }

                    // On trouve le deuxième versement
                    if (facture[7] == "" && (txtLine.Contains("MONTANT À PAYER") || txtLine.Contains("AMOUNT DUE")))
                    {
                        // Si ce n'est pas un montant, on saute 1 ligne de plus
                        while (!txtLine.Contains("$"))
                            txtLine = textFile.ReadLine().ToUpper().Trim();

                        // On extrait le montant et le facteur (montant négatif)
                        montant = txtLine.Substring(0, txtLine.IndexOf("$") + 1).RemoveCharacters(" -$");
                        facteur = (txtLine.Contains("-") ? -1 : facteur);

                        // On identifie le deuxième versement et on met à jour le total
                        facture[7] = (montant == "" ? zero : montant);
                        total += decimal.Parse(facture[7]);
                    }

                    // On trouve le premier versement
                    if (facture[6] == "" && (txtLine.Contains("MONTANT À PAYER") || txtLine.Contains("AMOUNT DUE")))
                    {
                        // Si ce n'est pas un montant, on saute 1 ligne de plus
                        while (!txtLine.Contains("$"))
                            txtLine = textFile.ReadLine().ToUpper().Trim();

                        // On extrait le montant et le facteur (montant négatif)
                        montant = txtLine.Substring(0, txtLine.IndexOf("$") + 1).RemoveCharacters(" -$");
                        facteur = (txtLine.Contains("-") ? -1 : facteur);

                        // On identifie le premier versement et on met à jour le total
                        facture[6] = (montant == "" ? zero : montant);
                        total += decimal.Parse(facture[6]);
                    }

                    if (total > 0)
                    {
                        // On identifie le total
                        facture[5] = (total * facteur).ToString("#####0.00");

                        // Si la facture est négative alors il n'y a pas de versement
                        if (facteur == -1)
                            facture[6] = facture[7] = zero;
                    }
                }

                // On écrit la dernière ligne de la matrice dans le fichier texte
                if ((facture[6] == "" || facture[6] == zero) && facture[7] != "")
                {
                    facture[6] = facture[7];
                    facture[7] = zero;
                }

                for (int x = 0; x < facture.Length; x++)
                    txtFile.Write(facture[x].Replace(",", ".") + ";");

                txtFile.WriteLine();
            }

            // On ferme le fichier source
            textFile.Close();
            textFile.Dispose();

            // On efface le message
            WaitWindow.Clear();
        }

        private void IndexageReleve(string source, int annee, int reference)
        {
            WaitWindow.Set("Indexage des relevés de compte", WaitWindow.Action.NoWaitStayUp);

            string zero = "0.00".Replace(".", CultureInfo.CurrentUICulture.NumberFormat.NumberDecimalSeparator);

            string orgLine, txtLine, dossier, montant;
            bool newPage = false;
            int pageCount = 1, facteur = 1, parseValue;
            decimal total = 0;

            string[] releve = new string[7];

            // On initialise la matrice
            releve[0] = releve[1] = releve[2] = releve[3] = releve[4] = releve[5] = "";
            releve[6] = zero;

            // On ouvre le fichier source
            StreamReader textFile = new StreamReader(source, System.Text.Encoding.GetEncoding(1252), false, 128);

            using (System.IO.StreamWriter txtFile = new System.IO.StreamWriter(Path.Combine(Path.GetTempPath(), "IndexageReleve.txt")))
            {
                while (!textFile.EndOfStream)
                {
                    orgLine = textFile.ReadLine();
                    txtLine = orgLine.ToUpper().Trim();

                    if (pageCount == 1 || (orgLine.Contains("\f") && txtLine != ""))
                        newPage = true;

                    // On trouve le début de la page et on insère un nouvel enregistrement
                    if (newPage && (txtLine.Contains("NUMÉRO DE COMPTE") || txtLine.StartsWith("ACCOUNT NUMBER")))
                    {
                        // Si ce n'est pas un numéro de dossier, on saute 1 ligne de plus
                        while (!txtLine.Contains("-"))
                            txtLine = textFile.ReadLine().ToUpper().Trim();

                        dossier = txtLine.Replace("-", "");

                        WaitWindow.ChangeMessage(string.Format("{0}{1} - {2}", Path.GetFileNameWithoutExtension(source), ".PDF", dossier));

                        // On écrit le contenu de la matrice dans le fichier texte
                        if (releve[0] != "" && releve[4] != dossier)
                        {
                            for (int x = 0; x < releve.Length; x++)
                                txtFile.Write(releve[x].Replace(",", ".") + ";");

                            txtFile.WriteLine();

                            releve[0] = releve[1] = releve[2] = releve[3] = releve[4] = releve[5] = "";
                            releve[6] = zero;
                        }

                        // On initialise la matrice
                        if (releve[0] == "")
                        {
                            releve[0] = annee.ToString();
                            releve[1] = reference.ToString();
                            releve[2] = pageCount.ToString();
                            releve[4] = dossier;
                            releve[5] = "";
                            releve[6] = zero;
                        }

                        releve[3] = pageCount.ToString();
                        
                        pageCount++;

                        newPage = false;
                    }

                    // On trouve le numéro d'intervenant
                    if (txtLine.Contains("IDENTIFICATION - SITE WEB") || txtLine.Contains("ID NUMBER - WEB SITE"))
                    {
                        // Si ce n'est pas un numéro d'intervenant, on saute 1 ligne de plus
                        while (!int.TryParse(txtLine, out parseValue))
                            txtLine = textFile.ReadLine().ToUpper().Trim();

                        // On identifie l'intervenant externe
                        releve[5] = txtLine;
                    }

                    // On trouve le montant total du relevé
                    if (txtLine == "TOTAL")
                    {
                        // Si ce n'est pas un versement, on saute 1 ligne de plus
                        while (!txtLine.Contains("$") && !txtLine.Contains(","))
                            txtLine = textFile.ReadLine().ToUpper().Trim();

                        // On ne conserve que le deuxième montant
                        if (txtLine.CountCharacterOccurrence(",") == 2)
                            txtLine = txtLine.Substring(0, txtLine.FindCharacterPosition(",", 2));

                        // On ne conserve que les chiffres
                        facteur = (txtLine.Contains("-") ? -1 : 1);
                        montant = txtLine.RemoveCharacters(" -$");

                        releve[6] = (decimal.Parse(montant) * facteur).ToString("########0.00");

                        total += decimal.Parse(montant) * facteur;
                    }
                }

                // On écrit la dernière ligne de la matrice dans le fichier texte
                for (int x = 0; x < releve.Length; x++)
                    txtFile.Write(releve[x].Replace(",", ".") + ";");

                txtFile.WriteLine();
            }

            // On ferme le fichier source
            textFile.Close();
            textFile.Dispose();

            // On efface le message
            WaitWindow.Clear();
        }

        private void InsertTxtFile(string source, int annee, int reference)
        {
            string waitMsg, strProc, txtFile;

            // On identifie la machine et le répertoire local
            string sqlServer = CGTSIM.Properties.Settings.Default.CurrentDataSource;
            string localPath = @"C:\SqlTemp";

            // On vérifie si le répertoire temporaire de transfert de fichier pour SQL existe
            if (!Directory.Exists(localPath))
            {
                MessageBox.Show(string.Format("Le répertoire de transfert SQL '{0}' n'existe pas.\r\nIl doit être créé avant de continuer.", localPath), Application.ProductName + " - Importation des formulaires", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!sqlServer.StartsWith(Environment.MachineName))
                localPath = string.Concat(@"\\", sqlServer.Substring(0, sqlServer.LastIndexOf('\\')), @"\SqlTemp");

            if (radioButton1.Checked)
            {
                waitMsg = "nouvelles factures";
                strProc = "Insertion_Facture";
                txtFile = Path.Combine(localPath, "IndexageFacture.txt");
            }
            else
            {
                waitMsg = "nouveaux relevés";
                strProc = "Insertion_Releve";
                txtFile = Path.Combine(localPath, "IndexageReleve.txt");
            }

            WaitWindow.Set(string.Format("Insertion des {0} dans la table", waitMsg));

            // On copie le fichier sur le répertoire du serveur SQL
            File.Copy(Path.Combine(Path.GetTempPath(), Path.GetFileName(txtFile)), txtFile, true);

            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand(strProc, con);

            // On ajuste la durée d'attente à 5 min.
            sql.CommandTimeout = 18000;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.Parameters.AddWithValue("@Annee", annee);
            sql.Parameters.AddWithValue("@Reference", reference);
            sql.Parameters.AddWithValue("@Fichier", source);
            sql.Parameters.AddWithValue("@TxtFile", txtFile);
            sql.Parameters.Add(par);

            try
            {
                sql.Connection.Open();
                sql.ExecuteScalar();

                if ((int)par.Value != 0)
                    throw new Exception(string.Format("La procédure stockée '{0}' a retourné ue erreur.", sql.CommandText));
            }

            catch (Exception ex)
            {
                MessageBox.Show(string.Format("{0}\r\nLe traitement est annulé.", ex.Message), Application.ProductName + " - Chargement", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            finally
            {
                sql.Connection.Close();
                sql.Dispose();
            }

            WaitWindow.Clear();

            // On efface le fichier temporaire
            File.Delete(txtFile);
        }

    }
}
