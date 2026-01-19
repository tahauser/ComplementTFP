using CGTSIM.Abstraite;
using CGTSIM.Concrete;
using CGTSIM.Entite;
using CustomLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CGTSIM
{
    public partial class FormExtractionCourrierCertifie : FormDialog
    {
        private SqlConnection con;
        string pathDirectory;
      //private DataTable dataTable;
        private string nomFichier;
        private string nomFichierSansExtention;
        private readonly IRemoteViewAdressage remoteViewAdessage;
        private readonly string pathDirectoryCible;
        private List<string> listCourrierCertifie;
        private string dateHeure ;
        private List<string> listDossierInexistant;
        private HashSet<string> numerosDossiers;
        private DataTable dtDossier;
        private readonly ICourrierCertifie courrierCertifie;

        public FormExtractionCourrierCertifie()
        {
            InitializeComponent();
            con = Connection.ConnectApplication.CreateConnection(false);
            remoteViewAdessage = new RemoteViewAdressage();
            courrierCertifie = new CGTSIM.Concrete.CourrierCertifie();
            pathDirectoryCible = Properties.Settings.Default.PathDirectoryCibleCourrierCertifie;

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);

            // On charge les évènements du formulaire
            Load += new System.EventHandler(Form_Load);
        }

        private void Form_Load(object sender, EventArgs e)
        {
            dtpDateEnvoi.Value = DateTime.Now.Date;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            
            if (getFileControl1.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez d'abord spécifier le fichier des numéros de dossiers à traiter.", Application.ProductName + " - Extraction", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else
            {
                nomFichier = Path.GetFileName(getFileControl1.txtFichier.Text);
                nomFichierSansExtention = Path.GetFileNameWithoutExtension(getFileControl1.txtFichier.Text);
                pathDirectory = Path.GetDirectoryName(getFileControl1.txtFichier.Text);
                WaitWindow.Set();

                // On construit la table des numéros de dossier à partir du fichier texte
                // dtDossier = new DataTable();
                // dtDossier.Columns.Add("No_dossier");

                numerosDossiers = new HashSet<string>(File.ReadAllLines(getFileControl1.txtFichier.Text));

                // On rempli la table à partir des éléments de la liste
                dtDossier = courrierCertifie.CreerDataTableApartirFichierTxt(numerosDossiers);

                Int32 count = remoteViewAdessage.Extraction_CourrierCertifie(dtDossier,dtpDateEnvoi.Value,NumeroEtape.Value.ToString());

                // On vérifie si la procédure stockée a retourné une erreur
                if (count > 0)
                {
                    MessageBox.Show(string.Format("Une erreur {0} a été signalé par le serveur SQL.\r\nLe traitement ne peut être complété.", count), Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                else
                {
                    // Retourner les données génerées par l'extraction
                    dateHeure = DateTime.Now.ToString("yyyyMMMdd") + "_" + DateTime.Now.ToString("HH") + "h" + DateTime.Now.ToString("mm");
                    DataTable dtListeCourrierCertifie = remoteViewAdessage.RetournerDataTable("ps_Liste_CourrierCertifie");

                    // Identifier les numéros de dossier inéxistants et génerer le fichier des anomalies/rejets
                    if (dtListeCourrierCertifie.Rows.Count != numerosDossiers.Count)
                    {
                        IEnumerable<string> dossiersInexistant = numerosDossiers.Except(dtListeCourrierCertifie.AsEnumerable().Select(x => x.Field<string>("Date_Ndoss_Netape").Substring(7, 10)).ToList<string>());
                        listDossierInexistant = dossiersInexistant.ToList<string>();
                        courrierCertifie.CopierListDossierSurDisque(listDossierInexistant, pathDirectoryCible, nomFichierSansExtention.ToUpper() + "rejet_" + dateHeure + ".txt");
                    }
                        
                    //Génerer le fichier des courriers certifiés
                    listCourrierCertifie = courrierCertifie.TransformerDataTableEnListeGenerique(dtListeCourrierCertifie);

                    //Copier sur disque le fichier des courriers certifiés
                    courrierCertifie.CopierListDossierSurDisque(listCourrierCertifie, pathDirectoryCible, nomFichierSansExtention.ToUpper() + "cc_" + dateHeure + ".txt");

                    //MessageBox.Show("Traitement terminé!", "Courrier certifié", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // On doit forcer la fermeture de la fenêtre avant de continuer
                    WaitWindow.Clear();
                }

            }
        }

       
    }
}
