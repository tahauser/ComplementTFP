using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using CustomLibrary;
using HtmlTools; 

namespace CGTSIM
{
    public partial class FormExclusionGroupe : FormDialog
    {
        private const string htmlFile = @"C:\Temp\ExclusionGroupe.html";

        // On identifie le rapport HTML
        HtmlReport logHtml = null;
        
        public FormExclusionGroupe()
        {
            InitializeComponent();

            // On identifie les répertoires par défaut
            getFileControl.DefaultDir = putFileControl.DefaultDir = CGTSIM.Properties.Settings.Default.RepertoireRappel;

            // On récupère la liste des groupes
            DirectoryInfo di = new DirectoryInfo(CGTSIM.Properties.Settings.Default.GroupFolder);
            DirectoryInfo[] dirList = di.GetDirectories("gr*");

            // On initialise les valeurs du spinner
            if (dirList.Length == 0)
                spnGroupe.Maximum = spnGroupe.Minimum = spnGroupe.Value = 0;
            else
            {
                spnGroupe.Value = spnGroupe.Maximum = decimal.Parse(dirList[dirList.Length - 1].ToString().Substring(2));
                spnGroupe.Minimum = decimal.Parse(dirList[0].ToString().Substring(2,4));
            }
        }

        private void getFileControl_Validated(object sender, EventArgs e)
        {
            // On change les répertoires par défaut
            if (getFileControl.txtFichier.Text != string.Empty)
                putFileControl.DefaultDir = Path.GetDirectoryName(getFileControl.txtFichier.Text);
        }

        private void putFileControl_Validating(object sender, CancelEventArgs e)
        {
            if (putFileControl.FileAlreadyExist && MessageBox.Show("Le fichier spécifié existe déjà.\r\nDésirez-vous le remplacer?", Application.ProductName + " - Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }
        }

        private void spnGroupe_Validating(object sender, CancelEventArgs e)
        {
            // On vérifie si la valeur saisie est entre les valeurs minimales et maximales
            if (decimal.Parse(spnGroupe.Text) < spnGroupe.Minimum)
            {
                MessageBox.Show(string.Format("La valeur saisie est invalide.\r\nLe valeur minimum permise est : {0:F0}", spnGroupe.Minimum), Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
            }
            else if (decimal.Parse(spnGroupe.Text) > spnGroupe.Maximum)
            {
                MessageBox.Show(string.Format("La valeur saisie est invalide.\r\nLe valeur maximum permise est : {0:F0}", spnGroupe.Maximum), Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
            }
            else
            {
                e.Cancel = false;
            }
        }

        private void spnGroupe_Enter(object sender, EventArgs e)
        {
            // Simule la touche "Tout sélectionner"
            SendKeys.Send("^(A)");
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (getFileControl.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez d'abord indiquer le fichier de départ.", Application.ProductName + " - Exclusion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (putFileControl.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez indiquer le fichier de résultat.", Application.ProductName + " - Exclusion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (getFileControl.txtFichier.Text == putFileControl.txtFichier.Text)
            {
                MessageBox.Show("Assurez-vous que le fichier résultat porte un nom\r\ndifférent du fichier de départ.", Application.ProductName + " - Exclusion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // On lie le fichier de départ dans une matrice
            string[] fileArray = File.ReadAllLines(getFileControl.txtFichier.Text);

            for (int i = 0; i < fileArray.Length; i++)
                fileArray[i] = fileArray[i].Replace("'", "").Replace("\"", "").Replace("-", "").Replace(";", "");

            // On initialise le "HashSet" du fichier de départ
            HashSet<string> hSetDepart = new HashSet<string>(fileArray);

            int total = hSetDepart.Count;

            // On initialise le rapport HTML
            logHtml = new HtmlReport();

            logHtml.ColumnCount = 4;
            logHtml.HtmlTitle = "Journal de suivi";
            logHtml.OutputFile = htmlFile;

            // On crée l'entête du document
            logHtml.WriteHtmlHeader("Compte rendu de l'exclusion des groupes non intégrés", "Suivi des transactions");

            // On crée les entêtes de colonne
            logHtml.WriteHtmlCellHeader("Fichier");
            logHtml.WriteHtmlCellHeader("Lignes");
            logHtml.WriteHtmlCellHeader("Rejets");
            logHtml.WriteHtmlCellHeader("Total");

            // On inscrit les données de départ
            logHtml.WriteHtmlCellData(getFileControl.txtFichier.Text);
            logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);

            int groupe = (int)spnGroupe.Value;
            List<string> groupList = new List<string>();

            // On charge la liste des dossiers à partir des groupes non intégrés
            while (groupe <= spnGroupe.Maximum)
            {
                // On récupère la liste des groupes
                DirectoryInfo di = new DirectoryInfo(Path.Combine(CGTSIM.Properties.Settings.Default.GroupFolder, string.Format("gr{0}", groupe)));
                FileInfo[] fileList = di.GetFiles("CEFO????.10");

                if (fileList.Length == 0)
                    break;

                // On lie le fichier du groupe
                string[] lines = File.ReadAllLines(Path.Combine(di.FullName, fileList[0].Name));

                foreach (string line in lines)
                {
                    if (line != string.Empty)
                        groupList.Add(line.Substring(314, 2) + line.Substring(4, 8));
                }

                groupe++;
            }

            // On initialise le "HashSet" du fichier de résultat
            HashSet<string> hSetGroup = new HashSet<string>(groupList);

            // On met à jour le fichier résultat
            hSetDepart.ExceptWith(hSetGroup);

            total -= hSetDepart.Count;

            // On copie le résultat dans le fichier final
            using (StreamWriter stream = new StreamWriter(putFileControl.txtFichier.Text))
            {
                foreach (string item in hSetDepart)
                    stream.WriteLine(item);

                stream.Close();
            }

            // On ajoute les données des groupes exclus
            logHtml.WriteHtmlCellData(string.Format("Groupes {0} à {1}", spnGroupe.Value, groupe - 1));
            logHtml.WriteHtmlCellData(groupList.Count.ToString(), HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData((groupList.Count - total).ToString(), HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData(total.ToString(), HtmlReport.TextAlignment.Right, false);

            // On ajoute les données du fichier résultat
            logHtml.WriteHtmlCellData(putFileControl.txtFichier.Text);
            logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData("0", HtmlReport.TextAlignment.Right, false);
            logHtml.WriteHtmlCellData(hSetDepart.Count.ToString(), HtmlReport.TextAlignment.Right, false);

            // On enregistre le document HTML
            logHtml.HtmlDocToFile();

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
            // On ouvre le document HTML
            logHtml.HtmlOpenFile(htmlFile);
        }

    }
}
