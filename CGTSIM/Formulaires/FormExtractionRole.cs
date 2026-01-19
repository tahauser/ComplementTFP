using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CGTSIM.Entite;
//using CGTSIM.Formulaires;
using CustomLibrary;
using System.Data.SqlClient;
using System.IO;

using CGTSIM.Abstraite;
using CGTSIM.Concrete;
using System.Xml.Linq;
using CGTSIM.Helper;

namespace CGTSIM
{
    public partial class FormExtractionRole : FormDialog
    {
       
        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);
        
        // On crée le formulaire d'affichage
        private FormBrowse formBrowse; //= new FormBrowse();
        Dictionary<string, DepotRole> depotRoleDic;
        //FormExportationDataRoleHarwood formExportationDataRoleHarwood;
        //string pathDirectory;
        private IExtractionRole extractionRole;
        private IAffichageRapport affichageRapport;
        private IExtractionDataXml extractionDataXml;
        private DataTable dataTable;
        
        public FormExtractionRole()
        {
            InitializeComponent();
            extractionRole = new ExtractionRole();
            affichageRapport = new AffichageRapport();
            extractionDataXml = new ExtractionDataXml();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string pathDirectory;
            string nomFichier;
            
            if (getFileControl1.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez d'abord spécifier le fichier des rôles de Harwood à traiter.", Application.ProductName + " - Extraction", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else
            { 
                nomFichier = Path.GetFileName(getFileControl1.txtFichier.Text);
                
                if (!nomFichier.StartsWith("SR") && radioButton1.Checked)
                {
                    MessageBox.Show("Le fichier sélectionné ne semble pas être un fichier rôle de Harwood!", Application.ProductName + " - Extraction", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                else if (!nomFichier.StartsWith("RL") && radioButton2.Checked)
                {
                    MessageBox.Show("Le fichier sélectionné ne semble pas être un fichier sommaire de Harwood!", Application.ProductName + " - Extraction", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }

            if (radioButton1.Checked)    // Sommaire du rôle
            {
                pathDirectory = Path.GetDirectoryName(getFileControl1.txtFichier.Text);
                string villeTrouve = new DirectoryInfo(pathDirectory).Parent.Name;
                // Charger le fichier XML du sommaire des rôles
                XDocument doc  = new XDocument();
                doc = XDocument.Load(getFileControl1.txtFichier.Text);
                // Remplir la source de données pour le rapport
                List<SommaireRole> listSommaireRole = extractionDataXml.RemplirDataXml(doc, villeTrouve);
                // Afficher le rapport
                affichageRapport.AfficherRapportSommaireRole(listSommaireRole);
            }
            else    // Données du rôle
            {
                pathDirectory = Path.GetDirectoryName(getFileControl1.txtFichier.Text);
                depotRoleDic = extractionRole.TraiterFichierRole(getFileControl1.txtFichier.Text);
                dataTable = extractionRole.ConstruireDataTable(depotRoleDic, ref dataTable);

                // On ajuste les propriétés du formulaire "formBrowse"
                formBrowse = new FormBrowse();
                formBrowse.Text = "Données du rôle Harwood";
                formBrowse.DisplayTable = dataTable;
                formBrowse.FilePath = pathDirectory + "\\" + "DEPOTROLE";
                formBrowse.FileName = "DEPOTROLE";
                formBrowse.ShowPrintButton = false;
                formBrowse.ShowDialog();
                
            }
        }


        public IEnumerable<XElement> ExtraireBlocParNom(XElement certificat, XName nomElement)
        {
            IEnumerable<XElement> partieXml = certificat.Descendants().Where(x => x.Name == nomElement);
            return partieXml;
        }
    }
}
