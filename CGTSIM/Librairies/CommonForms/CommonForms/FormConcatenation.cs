using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using HtmlTools; 
using CGTSIM;

namespace CommonForms
{
    public partial class FormConcatenation : FormDialog
    {
        private const string htmlFile = @"C:\Temp\Concatenation.html";
        private const string defautDir = @"C:\Temp";

        // On identifie le rapport HTML
        HtmlReport logHtml = null;

        public FormConcatenation()
        {
            InitializeComponent();

            // On identifie les répertoires par défaut
            getFileControl.DefaultDir = putFileControl1.DefaultDir = putFileControl2 .DefaultDir = defautDir;
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                lblAjouter.Text = "Fichiers à exclure (2)";
                lblResultat.Text = "Résultat (1 - 2)";
                lblRejet.Text = "Liste des rejets";
            }
            else
            {
                lblAjouter.Text = "Fichiers à ajouter (2)";
                lblResultat.Text = "Résultat (1 + 2)";
                lblRejet.Text = "Liste des doublons";
            }
        }

        private void getFileControl_Validated(object sender, EventArgs e)
        {
            // On change les répertoires par défaut
            putFileControl1.DefaultDir = putFileControl2.DefaultDir = Path.GetDirectoryName(getFileControl.txtFichier.Text);
        }

        private void putFileControl1_Validating(object sender, CancelEventArgs e)
        {
            if (putFileControl1.FileAlreadyExist && MessageBox.Show("Le fichier spécifié existe déjà.\r\nDésirez-vous le remplacer?", Application.ProductName + " - Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }

            if (getFileControl.txtFichier.Text == putFileControl1.txtFichier.Text && MessageBox.Show("Le fichier résultat est identique au fichier de départ.\r\nDésirez-vous continuer?", Application.ProductName + " - Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }

            foreach (string item in listBox.Items)
            {
                if (putFileControl1.txtFichier.Text == item && MessageBox.Show("Le fichier résultat est identique à un des fichiers à traiter.\r\nDésirez-vous continuer?", Application.ProductName + " - Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }
            }

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (getFileControl.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez d'abord indiquer le fichier de départ.", Application.ProductName + " - Concatenation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = Path.GetDirectoryName(getFileControl.txtFichier.Text);
            openFileDialog.Filter = getFileControl.Filter;
            openFileDialog.RestoreDirectory = true;

            // On ouvre la fenêtre de dialogue pour choisir le fichier.
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = openFileDialog.FileName;
                string extension = "";

                // On vérifie si le contrôle est vide et que le filtre a été défini
                if (!string.IsNullOrWhiteSpace(fileName) && !string.IsNullOrWhiteSpace(openFileDialog.Filter))
                {
                    if (fileName.Contains("."))
                        extension = fileName.Substring(fileName.LastIndexOf("."));

                    if (!openFileDialog.Filter.Contains("*.*") && !openFileDialog.Filter.Contains(extension))
                    {
                        MessageBox.Show("L'extension du nom de fichier saisie est invalide.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // On vérifie si le fichier indiqué existe
                if (!string.IsNullOrWhiteSpace(fileName) && !File.Exists(fileName))
                {
                    MessageBox.Show("Le fichier indiqué n'existe pas.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // On vérifie si le fichier indiqué correspond au fichier de départ
                if (fileName == getFileControl.txtFichier.Text)
                {
                    MessageBox.Show("Le fichier à traiter doit être différent du fichier de départ.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                foreach (string item in listBox.Items)
                {
                    if (fileName == item)
                    {
                        MessageBox.Show("Le fichier indiqué est déjà inclus dans la liste.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                listBox.Items.Add(fileName);
                listBox.Refresh();
            }
        }

        private void btnEnlever_Click(object sender, EventArgs e)
        {
            while (listBox.SelectedIndex >= 0)
                listBox.Items.RemoveAt(listBox.SelectedIndex);

            listBox.Refresh();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // On vérifie si tous les fichiers sont indiqués
            if (getFileControl.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez indiquer le fichier de départ.", Application.ProductName + " - Concaténation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (putFileControl1.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez indiquer le fichier final du résultat.", Application.ProductName + " - Concaténation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (listBox.Items.Count == 0)
            {
                MessageBox.Show("Vous devez indiquer au moins un fichier à traiter.", Application.ProductName + " - Concaténation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // On initialise le rapport HTML
            logHtml = new HtmlReport();

            logHtml.ColumnCount = 5;
            logHtml.HtmlTitle = "Journal de suivi";
            logHtml.OutputFile = htmlFile;

            // On crée l'entête du document
            logHtml.WriteHtmlHeader("Compte rendu de la concaténation", "Suivi des transactions");

            // On crée les entêtes de colonne
            logHtml.WriteHtmlCellHeader("Fichier");
            logHtml.WriteHtmlCellHeader("Lignes");

            if (radioButton1.Checked)
            {
                logHtml.WriteHtmlCellHeader("Retraits");
                logHtml.WriteHtmlCellHeader("Rejets");
            }
            else
            {
                logHtml.WriteHtmlCellHeader("Ajouts");
                logHtml.WriteHtmlCellHeader("Doublons");
            }

            logHtml.WriteHtmlCellHeader("Total");

            // On charge le fichier de départ
            string[] fileArray = File.ReadAllLines(getFileControl.txtFichier.Text);

            for (int i = 0; i < fileArray.Length; i++)
                fileArray[i] = fileArray[i].Replace("\"", "").Replace("'", "").Replace("-", "").Replace(",", "").Replace(";", "");

            HashSet<string> hSetDepart = new HashSet<string>(fileArray);

            // On inscrit les données de départ
            logHtml.WriteHtmlCellData(getFileControl.txtFichier.Text);
            logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);

            int compteur, total = 0, depart = hSetDepart.Count;

            // On initialise les "HashSet" de traitement et des rejets/doublons
            HashSet<string> hSetFichier = new HashSet<string>(); ;
            HashSet<string> hSetRejet = new HashSet<string>();

            // On charge les fichiers à concaténer ou extraire
            foreach (string item in listBox.Items)
            {
                fileArray = File.ReadAllLines(item);

                for (int i = 0; i < fileArray.Length; i++)
                    fileArray[i] = fileArray[i].Replace("\"", "").Replace("'", "").Replace("-", "").Replace(",", "").Replace(";", "");

                // On initialise le "HashSet" à traiter
                hSetFichier = new HashSet<string>(fileArray);

                // On ajoute le "HashSet" à traiter au HashSet de rejet
                foreach (string i in hSetFichier)
                    hSetRejet.Add(i);

                compteur = hSetDepart.Count;

                if (radioButton1.Checked)
                {
                    hSetRejet.ExceptWith(hSetDepart);
                    hSetDepart.ExceptWith(hSetFichier);
                }
                else
                {
                    hSetRejet.IntersectWith(hSetDepart);
                    hSetDepart.UnionWith(hSetFichier);
                }

                // On ajoute les données traitées
                logHtml.WriteHtmlCellData(item);
                logHtml.WriteHtmlCellData(hSetFichier.Count.ToString(), HtmlReport.TextAlignment.Right, false);

                if (radioButton1.Checked)
                {
                    logHtml.WriteHtmlCellData((compteur - hSetDepart.Count).ToString(), HtmlReport.TextAlignment.Right, false);
                    logHtml.WriteHtmlCellData((hSetFichier.Count - (compteur - hSetDepart.Count)).ToString(), HtmlReport.TextAlignment.Right, false);

                    total += compteur - hSetDepart.Count;
                }
                else
                {
                    logHtml.WriteHtmlCellData((hSetDepart.Count - compteur).ToString(), HtmlReport.TextAlignment.Right, false);
                    logHtml.WriteHtmlCellData((hSetFichier.Count - (hSetDepart.Count - compteur)).ToString(), HtmlReport.TextAlignment.Right, false);

                    total += hSetDepart.Count - compteur;
                }

                logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);
            }

            // On ajoute le résultat final
            logHtml.WriteHtmlCellData(putFileControl1.txtFichier.Text);
            logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);

            // On crée une nouvelle section pour les totaux
            logHtml.HtmlNewSection("Résumé des transactions");
            logHtml.ColumnCount = 4;

            logHtml.WriteHtmlCellHeader("Départ");

            // On crée les entêtes de colonne
            if (radioButton1.Checked)
            {
                logHtml.WriteHtmlCellHeader("Retraits");
                logHtml.WriteHtmlCellHeader("Rejets");
            }
            else
            {
                logHtml.WriteHtmlCellHeader("Ajouts");
                logHtml.WriteHtmlCellHeader("Doublons");
            }

            logHtml.WriteHtmlCellHeader("Final");

            // On ajoute les totaux
            logHtml.WriteHtmlCellData(depart.ToString(), HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData(total.ToString(), HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData(hSetRejet.Count.ToString(), HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);

            // On produit la liste des rejets
            if (hSetRejet.Count > 0 && putFileControl2.txtFichier.Text != string.Empty)
            {
                using (StreamWriter rejectFile = new StreamWriter(putFileControl2.txtFichier.Text))
                {
                    foreach (string rejet in hSetRejet)
                        rejectFile.WriteLine(rejet);

                    rejectFile.Close();
                }
            }

            // On enregistre le document HTML
            logHtml.HtmlDocToFile();

            // On copie le résultat dans le fichier final
            using (StreamWriter stream = new StreamWriter(putFileControl1.txtFichier.Text))
            {
                foreach (string item in hSetDepart)
                {
                    if (chkQuote.Checked)
                    {
                        stream.Write("\"");
                        stream.Write(item);
                        stream.WriteLine("\"");
                    }
                    else
                        stream.WriteLine(item);
                }

                stream.Close();
            }

            // On ouvre le document HTML
            logHtml.HtmlOpenFile(htmlFile);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // On désactive les validations pour éviter les messages d'erreur
            AutoValidate = AutoValidate.Disable;

            // On dispose du wrapper IE
            if (logHtml != null)
                logHtml.Dispose();

            // On ferme le formulaire
            Close();
        }
        
        private void btnLog_Click(object sender, EventArgs e)
        {
            logHtml.HtmlOpenFile(htmlFile);
        }

    }
}
