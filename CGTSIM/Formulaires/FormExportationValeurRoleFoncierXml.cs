using CGTSIM.Abstraite;
using CGTSIM.Concrete;
using CGTSIM.Entite;
using CGTSIM.Helper;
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
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CGTSIM
{
    public partial class FormExportationValeurRoleFoncierXml :FormDialog
    {
        private IDeserialisation<Object> deserialisation;
        private IExportationValeurRoleFoncierMtl exportationValeurRoleFoncierMtl;
        private IAdressage adressage;
        private IExtractionDataXml extractionDataXml;
        //private IExtractionRole extractionRole;
        private IRemoteViewAdressage remoteViewAdressage;
        private Dictionary<string, CodeLien> dicCodeLiens;
        private Dictionary<string, Generique> dicCodeVoieGenerique;
        private string nomXls;
        //private Dictionary<string, DepotRole> depotRoleDic;
        //private GroupBox groupBox1;

        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);
        public FormExportationValeurRoleFoncierXml()
        {
            InitializeComponent();
            deserialisation = new Deserialisation<Object>();
            exportationValeurRoleFoncierMtl = new ExportationValeurRoleFoncierMtl();
            remoteViewAdressage = new RemoteViewAdressage();
            dicCodeLiens = remoteViewAdressage.RetournerDicCodeLien();
            dicCodeVoieGenerique = remoteViewAdressage.RetournerDicCodeVoieGenerique();
            adressage = new Adressage(new RemoteViewAdressage(),dicCodeLiens,dicCodeVoieGenerique);
            extractionDataXml = new ExtractionDataXml();
            nomXls = "ValeurRole";


        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string pathDirectory,  lcAdresse;
            string no_Foncier, val_Ter, val_Bat, val_Imm;
            XElement blocAdrUnite, blocFoncierXe;
            List<FileInfo> listFichiersRoleXml = null;
            List<Role> listDesRoles = new List<Role>();
            String[] gaAdresse = new String[13];
            if (getDirControl1.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez d'abord spécifier le dossier du dépôt de rôle.", Application.ProductName + " - Extraction", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else
            {
                WaitWindow.Set("Exportation des valeurs du rôle foncier sous format *.CSV");
                pathDirectory = getDirControl1.txtFichier.Text.Trim();
                DirectoryInfo dirDepotRole = new DirectoryInfo(pathDirectory);
                listFichiersRoleXml = dirDepotRole.GetFiles("*.XML").Where(x => x.Name.StartsWith("RL")).ToList();
                foreach (FileInfo fichier in listFichiersRoleXml)
                {
                    XDocument doc = new XDocument();
                    doc = XDocument.Load(Path.Combine(fichier.FullName));
                    //2. Extraction des certificats
                    IEnumerable<XElement> listRolesDuFichier = extractionDataXml.RetournerListeRole(doc);
                    foreach (var roleXe in listRolesDuFichier)
                    {
                        blocAdrUnite = extractionDataXml.ExtraireBlocParNomPourUnRole(roleXe, "RL0101x").FirstOrDefault();
                        gaAdresse[0] = blocAdrUnite.TryGetElementValue("RL0101Ax")+ blocAdrUnite.TryGetElementValue("RL0101Bx"); // Civique_début
                        gaAdresse[1] = blocAdrUnite.TryGetElementValue("RL0101Cx") + blocAdrUnite.TryGetElementValue("RL0101Dx");// Civique_Fin
                        gaAdresse[7] = adressage.Decoder_TypeVoie(blocAdrUnite.TryGetElementValue("RL0101Ex")) ;// Type voie
                        gaAdresse[8] = adressage.Decoder_TypeLien(blocAdrUnite.TryGetElementValue("RL0101Fx")) ;// Type lien
                        gaAdresse[9] = blocAdrUnite.TryGetElementValue("RL0101Gx") + " " + blocAdrUnite.TryGetElementValue("RL0101Hx");// nom voie
                                                                                                                                 //lcAdresse = exportationValeurRoleFoncierMtl.BuildAdresse("F","",gaAdresse);
                        lcAdresse = adressage.BuildAdresse("F", "", gaAdresse).RemoveExtraBlank().Trim().Html2Text();
                        blocFoncierXe = extractionDataXml.ExtraireBlocParNomPourUnRole(roleXe, "RL0106A").FirstOrDefault();
                        no_Foncier = (blocFoncierXe != null? blocFoncierXe.Value:"") ;
                        XElement val_TerXe = extractionDataXml.ExtraireBlocParNomPourUnRole(roleXe, "RL0402A").FirstOrDefault();
                        val_Ter = (val_TerXe!=null? val_TerXe.Value: "0") ;
                        XElement val_BatXe = extractionDataXml.ExtraireBlocParNomPourUnRole(roleXe, "RL0402A").FirstOrDefault();
                        val_Bat = (val_BatXe != null ? val_BatXe.Value : "0");
                        XElement val_ImmXe = extractionDataXml.ExtraireBlocParNomPourUnRole(roleXe, "RL0402A").FirstOrDefault();
                        val_Imm = (val_ImmXe != null ? val_ImmXe.Value : "0");
                        
                        Role role = new Role()
                        {
                            No_Dossier = no_Foncier.Replace("-F",""),// no_Corpo.Trim() + no_Foncier.Substring(indexNoFoncier,8),
                            Adresse = lcAdresse,
                            Val_Ter = Decimal.Parse(val_Ter),
                            Val_Bat = Decimal.Parse(val_Bat),
                            Val_Imm = Decimal.Parse(val_Imm)

                        };
                        listDesRoles.Add(role);
                    }
                }
            }

            if (listDesRoles.Count > 0)
            {
                exportationValeurRoleFoncierMtl.WriteListRoleToCsv(listDesRoles, pathDirectory);
            }
            WaitWindow.Clear();
            MessageBox.Show(string.Format("Le fichier CSV a été crée sous \nle nom de: {0} ", nomXls + ".CSV"));
        }

        private void getDirControl1_Load(object sender, EventArgs e)
        {
            getDirControl1.DefaultDir = Properties.Settings.Default.Path_RoleXml_Loc;
        }
    }
}
