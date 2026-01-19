using CGTSIM.Abstraite;
using CGTSIM.Concrete;
using CGTSIM.Entite;
using CGTSIM.Helper;
using CustomLibrary;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CGTSIM
{
    public class FormExportationValeurRoleFoncierMtl:FormDialog
    {
        private CustomControl.GetFileControl getFileControl1;
        private Label label1;
        private IDeserialisation<Object> deserialisation;
        private IExportationValeurRoleFoncierMtl exportationValeurRoleFoncierMtl;
        private IAdressage adressage;
        private IRemoteViewAdressage remoteViewAdressage;
        private Dictionary<string, CodeLien> dicCodeLien;
        private Dictionary<string, Generique> dicCodeVoieGenerique;
        private string nomXls;
        //private Dictionary<string, DepotRole> depotRoleDic;
        private GroupBox groupBox1;

        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        public FormExportationValeurRoleFoncierMtl()
        {
            InitializeComponent();
            deserialisation = new Deserialisation<Object>();
            exportationValeurRoleFoncierMtl = new ExportationValeurRoleFoncierMtl();
            remoteViewAdressage = new RemoteViewAdressage();
            dicCodeVoieGenerique = remoteViewAdressage.RetournerDicCodeVoieGenerique();
            dicCodeLien = remoteViewAdressage.RetournerDicCodeLien();
            adressage = new Adressage(new RemoteViewAdressage(),dicCodeLien,dicCodeVoieGenerique);
        }
        
        private void InitializeComponent()
        {
            this.getFileControl1 = new CustomControl.GetFileControl();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(190, 124);
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(270, 124);
            // 
            // getFileControl1
            // 
            this.getFileControl1.Filter = "(Fichier unité .010)|*.010|(all files *.*)|*.*";
            this.getFileControl1.Location = new System.Drawing.Point(15, 35);
            this.getFileControl1.Name = "getFileControl1";
            this.getFileControl1.Size = new System.Drawing.Size(500, 22);
            this.getFileControl1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Fichier";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.getFileControl1);
            this.groupBox1.Location = new System.Drawing.Point(5, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(525, 80);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // FormExportationValeurRoleFoncierMtl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(534, 161);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormExportationValeurRoleFoncierMtl";
            
            this.Text = "Exportation des valeurs du rôle";
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }


      
        private void btnOk_Click(object sender, EventArgs e)
        {
            string pathDirectory;
            string nomFichierUnite;
            string nomFichierValeur;
            string lcAdresse;
            
            List<Unite> listDesUnites;
            List<Valeur> listDesValeurs;
            Unite existUnite;
            Dictionary<Int32, Unite> UniteDic = new Dictionary<Int32, Unite>();
            List<Role> listDesRoles = new List<Role>();

            String[] gaAdresse = new String[13];
            if (getFileControl1.txtFichier.Text == string.Empty)
            {
                MessageBox.Show("Vous devez d'abord spécifier le fichier des unités à traiter.", Application.ProductName + " - Extraction", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else
            {
                nomFichierUnite = Path.GetFileName(getFileControl1.txtFichier.Text);
                nomFichierValeur = Path.GetFileNameWithoutExtension(getFileControl1.txtFichier.Text)+".030";
                if (!nomFichierUnite.StartsWith("RFC"))
                    MessageBox.Show("Le fichier sélectionné ne semble pas etre un fichier des unités de la ville de Montréal!", Application.ProductName + " - Exportation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                else
                {
                    WaitWindow.Set("Exportation des valeurs du rolefoncier sous format .CSV");
                    pathDirectory = Path.GetDirectoryName(getFileControl1.txtFichier.Text);
                    listDesUnites = deserialisation.Deserializer<Unite>(getFileControl1.txtFichier.Text).OrderBy(x=>x.No_ID).ToList();
                    listDesValeurs = deserialisation.Deserializer<Valeur>(pathDirectory + "\\" + nomFichierValeur).OrderBy(x => x.No_Id).ToList();
                    nomXls = pathDirectory + "\\" + "ValeurRole";
                    foreach (Unite obj in listDesUnites)
                    {
                        UniteDic.Add(Int32.Parse(obj.No_ID.Trim()),obj);
                    }
                    
                    foreach (var obj in listDesValeurs)
                    {
                        lcAdresse = "";
                        if (UniteDic.TryGetValue(Int32.Parse(obj.No_Id.Trim()),out existUnite))
                        { 
                            gaAdresse[0] = existUnite.Civique_1;// Civique_début
                            gaAdresse[1] = existUnite.Civique_2;// Civique_Fin
                            gaAdresse[7] = existUnite.Code_voie;// Type voie
                            gaAdresse[8] = existUnite.Lien_Voie;// Type lien
                            gaAdresse[9] = existUnite.Nom_Voie.Html2Text();// nom voie
                            //lcAdresse = exportationValeurRoleFoncierMtl.BuildAdresse("F","",gaAdresse);
                            lcAdresse = adressage.BuildAdresse("F", "", gaAdresse);

                            Role role = new Role()
                            {
                                No_Dossier = existUnite.No_Corpo.Trim() + existUnite.No_ID.Trim(),
                                Adresse = lcAdresse,
                                Val_Ter = Decimal.Parse(obj.Val_Ter.Trim()),
                                Val_Bat = Decimal.Parse(obj.Val_Bat.Trim()),
                                Val_Imm = Decimal.Parse(obj.ValeurTot.Trim())

                            };
                            listDesRoles.Add(role);
                        }
                    }

                    if (listDesRoles.Count > 0)
                    {
                        exportationValeurRoleFoncierMtl.WriteListRoleToCsv(listDesRoles, pathDirectory);
                    }
                    WaitWindow.Clear();
                    MessageBox.Show(string.Format("Le fichier CSV a été crée sous \nle nom de: {0} ", nomXls + ".CSV"));

                } 
            }
        }

        


    }
}
