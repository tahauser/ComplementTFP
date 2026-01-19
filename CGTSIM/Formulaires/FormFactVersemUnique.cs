using CGTSIM.Abstraite;
using CGTSIM.Concrete;
using CustomLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CGTSIM
{
    public partial class FormFactVersemUnique : FormDialog
    {
        private IRemoteViewAdressage remoteViewAdressage;
        private string cheminParDefaut;
        private string cheminTempo;

        // On crée le formulaire d'affichage
        FormBrowse formBrowse = new FormBrowse();
        
        // On trouve l'année scolaire courante
        DateTime current = new DateTime(DateTime.Today.Year, 6, 30);

        public FormFactVersemUnique()
        {
            InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On fixe la grandeur minimum de la fenêtre, si différente de "FormChild"
            MinimumSize = Size;

            if (DateTime.Today <= current)
                current = current.AddYears(-1);

            // On charge les évènements du formulaire
            Load += new System.EventHandler(Form_Load);
        }

        private void Form_Load(object sender, EventArgs e)
        {
            cheminParDefaut = Path.Combine(Properties.Settings.Default.DefaultDir);
            cheminTempo = Path.Combine(Path.GetTempPath());
            remoteViewAdressage = new RemoteViewAdressage();

            if (Directory.Exists(cheminParDefaut))
                getFileControl.DefaultDir = cheminParDefaut;

            ntbAnnee.Value = ntbAnnee.MaxValue = current.Year;
            lblDate.Text = Complement.Utilitaire.DateFacturation((int)ntbAnnee.Value).ToString("yyyy/MM/dd");
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            DataTable dtDossier = new DataTable();
            dtDossier.Columns.Add("No_dossier");

            DataTable dtResultat = null;
            
            if (getFileControl.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez d'abord indiquer un nom de fichier.", Application.ProductName + " - " + Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            FileInfo fi = new FileInfo(getFileControl.txtFichier.Text);
            string ext = fi.Extension.ToUpper();
            if (ext != ".TXT")
            {
                MessageBox.Show("Le format du fichier est invalide.", Application.ProductName + " - " + Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            List<string> listUnitToTest = File.ReadAllLines(getFileControl.txtFichier.Text).ToList();
            if (listUnitToTest!= null && listUnitToTest.Count() > 0)
            {
                WaitWindow.Set("Analyse du fichier d'entrée en cours");

                listUnitToTest.Distinct().ToList().ForEach(x => dtDossier.Rows.Add(Regex.Replace(x, "[^0-9]", "")));
                dtResultat = remoteViewAdressage.RetournerListDossierVersementUniqueToDataTable(dtDossier, Complement.Utilitaire.DateFacturation((int)ntbAnnee.Value));

                WaitWindow.Clear();

                if (dtResultat.Rows.Count > 0)
                {
                    // On crée le formulaire d'affichage
                    FormBrowse formBrowse = new FormBrowse();

                    // On ajuste les propriétés du formulaire "formBrowse"
                    formBrowse.Text = Text;
                    formBrowse.DisplayTable = dtResultat;
                    formBrowse.DisplayColumn = int.MaxValue;
                    formBrowse.FilePath = Path.GetTempPath();
                    formBrowse.FileName = "UniteVersementUnique";
                    formBrowse.ShowPrintButton = false;
                    formBrowse.ShowDialog();
                }
            }
            else MessageBox.Show("Le fichier de départ est vide.", Application.ProductName + " - " + Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void ntbAnnee_Validated(object sender, EventArgs e)
        {
            int valeur = (int)((CustomControl.NumericTextBox)sender).Value;
            lblDate.Text = Complement.Utilitaire.DateFacturation(valeur).ToString("yyyy/MM/dd");
        }

    }
}
