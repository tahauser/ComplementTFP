using CGTSIM.Abstraite;
using CGTSIM.Entite;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CGTSIM.Helper;
namespace CGTSIM.Concrete
{
    public class AffichageRapport:IAffichageRapport
    {
        
        private readonly IRemoteViewAdressage remoteViewAdressage;
        private FormBrowse formBrowse;
        private DataTable dataTable;

        public AffichageRapport(IRemoteViewAdressage _remoteViewAdressage)
        {
            
            remoteViewAdressage = _remoteViewAdressage;
            
        }

        public AffichageRapport()
        {

        }
        public void AfficherRapportSommaireRole(List<SommaireRole> _listSomRole)
        {
            // On initialise les paramètres du rapport
            string title = "Somaire du rôle d'évaluation foncière";
            string report = "RapportSommaireRole.rdlc";
            // On remplit la "DataTable"
            //DataTable dtDossiers = remoteViewAdressage.RetournerDataTable("ps_Liste_Adresse", numLot);
            Form formPrint = new FormPreviewReport(_listSomRole, report, title, " ");
            formPrint.ShowDialog();
            //LocalReport MonRapport = new LocalReport();
            //MonRapport.ReportEmbeddedResource = report;
            //MonRapport.DataSources.Add(dtDossiers);

        }
        public void AfficherRapportAdresse(int numLot)
        {
            // On initialise les paramètres du rapport
            string title = "Liste comparative des adresses";
            string report = "RapportAdresse.rdlc";
            // On remplit la "DataTable"
            DataTable dtDossiers = remoteViewAdressage.RetournerDataTable("ps_Liste_Adresse",numLot);
            Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ");
            formPrint.ShowDialog();
            //LocalReport MonRapport = new LocalReport();
            //MonRapport.ReportEmbeddedResource = report;
            //MonRapport.DataSources.Add(dtDossiers);

        }

        public void AfficherRapportAnalyseAvecRegroupement(int numLot)
        {
            string title = "Analyse des dossiers en recouvrement";
            string report = "MainReport2.rdlc";

            // On remplit la "DataTable"
            DataTable dtDossiers = remoteViewAdressage.RetournerDataTable("ps_Liste_AnalyseDossiersEnRecouvrement",numLot);
            DataTable dtAnalyse = remoteViewAdressage.RetournerDataTable("ps_Liste_AnalyseDossiersEnRecouvrement",numLot);
            DataTable dtGroupe = remoteViewAdressage.RetournerDataTable("ps_Liste_GroupeAnalyse",numLot);

            Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ", dtAnalyse, dtGroupe, null);
            formPrint.ShowDialog();
           
        }

        public void AfficherRapportAnalyseAvecRegroupementEtNotes(int numLot)
        {
            string title = "Analyse des dossiers en recouvrement";
            string report = "MainReport1.rdlc";

            DataTable dtDossiers = remoteViewAdressage.RetournerDataTable("ps_Liste_AnalyseDossiersEnRecouvrement",numLot);
            DataTable dtAnalyse = remoteViewAdressage.RetournerDataTable("ps_Liste_AnalyseDossiersEnRecouvrement",numLot);
            DataTable dtGroupe = remoteViewAdressage.RetournerDataTable("ps_Liste_GroupeAnalyse",numLot);
            DataTable dtNote = remoteViewAdressage.RetournerDataTable("ps_ListeNote",numLot);

            Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ", dtAnalyse, dtGroupe, dtNote);
            formPrint.ShowDialog();
            
        }

        public void AfficherRapportCertificatsGroupesWithSubReport(int numLot)
        {
            
            string title = "Certificat du président";
            string report = "MainReportCertificatsGroupes.rdlc";

            DataTable dtDossiers = remoteViewAdressage.RetournerDataTable("ps_Liste_GroupeCertificatByLot", numLot);
            DataTable dtDetail = remoteViewAdressage.RetournerDataTable("ps_Liste_CertificatPresident",numLot);
                
            Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ", dtDetail,numLot.ToString());
            formPrint.ShowDialog();
           


        }


        public void AfficherRapportCertificatEndos(int numLot)
        {
            string title = "Endos Certificat";
            string report = "NewRapportCertificatEndos.rdlc";

            //string pNo_Parent = "";
            DataTable dtDossiers = remoteViewAdressage.RetournerDataTable("ps_Liste_CertificatPresident", numLot);
            Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ");
            formPrint.ShowDialog();
            
        }

        public void AfficherRapportListeTaxes(int numLot)
        {
            string title = "Liste des taxes à reçevoir";
            string report = "RapportListeTaxes.rdlc";
            DataTable dtDossiers = remoteViewAdressage.RetournerDataTable("ps_Liste_CertificatPresident", numLot);
            Form formPrint = new FormPreviewReport(dtDossiers, report, title, " ");
            formPrint.ShowDialog();
        }

        public void AfficherRapportListeFraisJudiciaires(int numLot)
        {

            //string title = "Liste des frais judiciaires";
            //string report = "RapportListeFraisJudiciaires.rdlc";
            DataTable dtDossiers = remoteViewAdressage.RetournerDataTable("ps_Liste_CertificatPresident", numLot);

            dataTable = ConstruireDataTable(dtDossiers, ref dataTable);

            string title = "Liste des frais judiciaires";
            string report = "RapportListeFrais.rdlc";
            string subTitle = (new StringBuilder("Numéro du lot : ").Append(numLot.ToString())).ToString();
            Form formPrint = new FormPreviewReport(dataTable, report, title, subTitle);
            formPrint.ShowDialog();

            DataTable dataTableToExport = new DataTable();
            dataTableToExport = ArrangerDataTableToExport();

            // On ajuste les propriétés du formulaire "formBrowse"
            formBrowse = new FormBrowse();
            formBrowse.Text = "Liste des frais judiciaires";
            formBrowse.DisplayTable = dataTableToExport;
            formBrowse.FilePath = System.IO.Path.GetTempPath();
            formBrowse.FileName = "ListeFraisJudiciaire";
            formBrowse.ShowPrintButton = false;
            formBrowse.ShowDialog();

            //string title = "Liste des frais judiciaires";
            //string report = "RapportListeFrais.rdlc";
            //string subTitle = (new StringBuilder("Numéro du lot : ").Append(numLot.ToString())).ToString();
            //Form formPrint = new FormPreviewReport(dataTable, report, title, subTitle);
            //formPrint.ShowDialog();

        }

        private DataTable ArrangerDataTableToExport()
        {
            DataTable dataTableToExport = dataTable;
            dataTableToExport.Columns.Remove("MtRegroupement");
            dataTableToExport.Columns.Remove("MtFraisRegroupement");
            dataTableToExport.Columns.Remove("MtIndividuel");
            dataTableToExport.Columns.Remove("MtFraisIndividuel");
            dataTableToExport.Columns.Remove("IsCertificatUnique");
            dataTableToExport.Columns.Remove("NbDossierIndividuel");
            dataTableToExport.Columns.Remove("NbDossiersRegroupes");
            dataTableToExport.Columns.Remove("NbDossiersMandat");
            dataTableToExport.Columns.Remove("NbMandat");
            dataTableToExport.Columns.Remove("TotFraisRegroupement");
            dataTableToExport.Columns.Remove("TotalRegroupement");
            dataTableToExport.Columns.Remove("NbRegroupement");
            return dataTableToExport;
        }

        public System.Data.DataTable ConstruireDataTable(DataTable dtDossiers, ref System.Data.DataTable dataTable)
        {
            //var sum = dtDossiers.GroupBy(a => a.Name).Select(a => new { Total = a.Sum(b => b.value), Name = a.Key }).OrderByDescending(a => a.Total).ToList();
            //List<Dossier>
            Dictionary<string, FraisJudiciaire> dicFraisJud = new Dictionary<string, FraisJudiciaire>();
            List<FraisJudiciaire> listFraisJud = new List<FraisJudiciaire>();


            dataTable = new System.Data.DataTable();
            dataTable.Columns.Add("No_Parent");
            dataTable.Columns.Add("No_Dossier");
            dataTable.Columns.Add("Proprio");
            dataTable.Columns.Add("Total");
            dataTable.Columns.Add("Frais");
            dataTable.Columns.Add("IsCertificatUnique");
            dataTable.Columns.Add("NbDossierIndividuel");
            dataTable.Columns.Add("NbRegroupement");
            dataTable.Columns.Add("NbDossiersRegroupes");
            dataTable.Columns.Add("NbMandat");
            dataTable.Columns.Add("NbDossierMandat");
            dataTable.Columns.Add("TotFraisRegroupement");
            dataTable.Columns.Add("TotalRegroupement");

            //=Fields!TarifCertificat.Value + Microsoft.VisualBasic.Interaction.IIF(Fields!GENRE.Value = "M", Fields!FraisPhysique.Value, Fields!FraisMorale.Value)
            //Fields!Proprio.Value & IIF(Fields!IsCertificatUnique.Value =false," (R)","")

            decimal totFraisRegroupement = 0;
            decimal totFraisIndividuel = 0;
            int nbDossierIndividuel = 0;
            int nbDossierRegroupes = 0;
            int nbDossierMandat = 0;
            int nbRegroupement = 0;
            int nbMandat = 0;
            foreach (DataRow row in dtDossiers.Rows)
            {

                //var row1 = dataTable.NewRow();
                //row1["No_Parent"] = row.Field<string>("No_Parent");
                //row1["No_Dossier"] = row.Field<string>("No_Dossier");
                //row1["Proprio"] = (row.Field<bool>("IsCertificatUnique") == false?row.Field<string>("Proprio") + " (R)": row.Field<string>("Proprio"));
                //row1["Total"] = row.Field<decimal>("Solde1");
                //row1["Frais"] = (row.Field<string>("Genre") == "M" ? row.Field<decimal>("TarifCertificat") + row.Field<decimal>("FraisPhysique") : row.Field<decimal>("TarifCertificat") + row.Field<decimal>("FraisMorale")) ;
                //row1["Adresse"] = obj.Value.Adresse;
                //row1["Proprietaire"] = obj.Value.Proprio;
                //dataTable.Rows.Add(row1);
                //var x1 = row.Field<string>("No_Parent").ToString().Trim();
                //var x2 = (row.Field<string>("Genre") == "M" ? row.Field<decimal>("TarifCertificat") + row.Field<decimal>("FraisPhysique") : row.Field<decimal>("TarifCertificat") + row.Field<decimal>("FraisMorale"));

                /* 2022-11-25
                if (!dicFraisJud.ContainsKey(row.Field<string>("No_Parent").ToString().Trim()))
                    dicFraisJud.Add(row.Field<string>("No_Parent").ToString().Trim(),
                                    new FraisJudiciaire() {
                                        No_Parent = row.Field<string>("No_Parent"),
                                        No_Dossier = row.Field<string>("No_Dossier"),
                                        Proprio = (row.Field<bool>("IsCertificatUnique") == false ? row.Field<string>("Proprio") + " (R)" : row.Field<string>("Proprio")),
                                        Total = row.Field<decimal>("Montant"),
                                        Frais = (row.Field<string>("Genre") == "M" ? row.Field<decimal>("TarifCertificat") + row.Field<decimal>("FraisPhysique") : row.Field<decimal>("TarifCertificat") + row.Field<decimal>("FraisMorale"))
                                    }); 
                */
                string key = row.Field<string>("No_Parent").ToString().Trim() + row.Field<string>("No_Dossier").ToString().Trim();
                if (!dicFraisJud.ContainsKey(row.Field<string>("No_Parent").ToString().Trim()))
                    dicFraisJud.Add(row.Field<string>("No_Parent").ToString().Trim(),
                                    new FraisJudiciaire()
                                    {
                                        No_Parent = row.Field<string>("No_Parent"),
                                        No_Dossier = row.Field<string>("No_Dossier"),
                                        Proprio = (row.Field<bool>("IsCertificatUnique") == false ? row.Field<string>("Proprio") + " (R)" : row.Field<string>("Proprio")),
                                        Total = row.Field<decimal>("TotSoldeByNoParent"),
                                        Frais = (row.Field<string>("Genre") == "M" ? row.Field<decimal>("TarifCertificat") + row.Field<decimal>("FraisPhysique") : row.Field<decimal>("TarifCertificat") + row.Field<decimal>("FraisMorale")),
                                        IsCertificatUnique = row.Field<bool>("IsCertificatUnique"),
                                        NbDossiersRegroupes = (!String.IsNullOrEmpty(row.Field<string>("List")) ? row.Field<string>("List").Split(',').Count() : 0),
                                        MtRegroupement = (row.Field<bool>("IsCertificatUnique") == false ? row.Field<decimal>("TotSoldeByNoParent") : 0),
                                        MtIndividuel = (row.Field<bool>("IsCertificatUnique") == true ? row.Field<decimal>("TotSoldeByNoParent") : 0),

                                    }); 
                else
                {
                    if (!dicFraisJud[row.Field<string>("No_Parent").ToString().Trim()].IsCertificatUnique)
                    {
                        
                    }
                }

                
            }

            foreach (var obj in dicFraisJud)
            {
                if(obj.Value.IsCertificatUnique)
                {
                    totFraisIndividuel = totFraisIndividuel + obj.Value.Frais;
                    obj.Value.MtFraisRegroupement = 0;
                    obj.Value.MtFraisIndividuel = obj.Value.Frais;
                    obj.Value.MtFraisRegroupement = 0;
                    nbDossierIndividuel++;
                }
                else
                {
                    totFraisRegroupement = totFraisRegroupement + obj.Value.Frais;
                    obj.Value.MtFraisRegroupement = obj.Value.Frais;
                    obj.Value.MtFraisIndividuel = 0;
                    nbRegroupement++;
                    nbDossierRegroupes = nbDossierRegroupes + obj.Value.NbDossiersRegroupes;
                }
            }
            nbMandat = nbRegroupement + nbDossierIndividuel;
            nbDossierMandat = nbDossierRegroupes + nbDossierIndividuel;
            
            foreach (var obj in dicFraisJud)
            {
                obj.Value.NbMandat = nbMandat;
                obj.Value.NbDossiersMandat = nbDossierMandat;
                obj.Value.NbRegroupement = nbRegroupement;
                obj.Value.NbDossierIndividuel = nbDossierIndividuel;
            }   

                //dataTable= 
                return dicFraisJud.Values.ToList().ToDataTable();
        }

        public void AfficherRapportListeHuissiers(int numLot)
        {
            string[] listCoproprio;
            List<AdressePostaleSegmentee> listAdresse = remoteViewAdressage.RetournerListeAdrPostaleParLot(numLot);
            Dictionary<string, AdressePostaleSegmentee> dicAdresse = new Dictionary<string, AdressePostaleSegmentee>();
            // Remplir le dictionnaire des adresses
            foreach (AdressePostaleSegmentee adr in listAdresse)
            {
                if (!dicAdresse.ContainsKey(adr.NO_DOSS.Trim()))
                    dicAdresse.Add(adr.NO_DOSS.Trim(), adr);
            }
            List<Compte> listDesComptesParLot = remoteViewAdressage.RetournerListeCompteParLot(numLot);
            List<Compte> listDesComptesPourChaqueProprio = new List<Compte>();
            List<FormatExcelListeHuissier> listSuiviPourHhuissier = new List<FormatExcelListeHuissier>();
            foreach (Compte compte in listDesComptesParLot)
            {
                if (String.Compare(compte.Coproprio.Trim(), "{Aucun};") == 0)
                {
                    compte.Defendeur = compte.Proprio.Trim();
                    compte.Destinataire = compte.Proprio.Trim();
                    listDesComptesPourChaqueProprio.Add(compte);
                }
                else
                {
                    listCoproprio = compte.Coproprio.Split(';').Where(x => !String.IsNullOrEmpty(x)).ToArray();

                    //On ajoute la ligne principale du proprio
                    if (listCoproprio.Count() > 4)
                    {
                        compte.Defendeur = compte.Proprio.Trim() + " ET AL. ";
                    }
                    else
                    {
                        compte.Defendeur = compte.Proprio.Trim() + " ET " + compte.Coproprio.Trim();
                    }
                    compte.Destinataire = compte.Proprio.Trim();
                    listDesComptesPourChaqueProprio.Add(compte);

                    //Pour chaque Coproprio, on rajoute une ligne
                    foreach (string coproprio in listCoproprio)
                    {
                        Compte newCompte = new Compte()
                        {
                            No_Dossier = compte.No_Dossier,
                            Proprio = compte.Proprio,
                            Coproprio = compte.Coproprio
                        };
                        if (listCoproprio.Count() > 4)
                        {
                            newCompte.Defendeur = newCompte.Proprio.Trim() + " ET AL. ";
                        }
                        else
                        {
                            newCompte.Defendeur = newCompte.Proprio.Trim() + " ET " + newCompte.Coproprio.Trim();
                        }
                        newCompte.Destinataire = coproprio.Trim();
                        listDesComptesPourChaqueProprio.Add(newCompte);
                    }
                }
            }

            //Remplir la liste de suivi pour l'huissier
            listSuiviPourHhuissier = RemplirListeSuiviPourHuissier(numLot,  dicAdresse, listDesComptesPourChaqueProprio);
            DataTable dataTable = listSuiviPourHhuissier.ToDataTable<FormatExcelListeHuissier>();
            ChangerNomColonneListeSuiviPourHuissier(ref dataTable);

            // On ajuste les propriétés du formulaire "formBrowse"
            formBrowse = new FormBrowse();
            formBrowse.Text = "Liste pour Huissier";
            formBrowse.DisplayTable = dataTable;//listSuiviPourHhuissier.ToDataTable<FormatExcelListeHuissier>();
            formBrowse.FilePath = System.IO.Path.GetTempPath();
            formBrowse.FileName = "ListeHuissier";
            formBrowse.ShowPrintButton = false;
            formBrowse.ShowDialog();
        }

        private List<FormatExcelListeHuissier>  RemplirListeSuiviPourHuissier(int numLot, Dictionary<string, AdressePostaleSegmentee> dicAdresse, List<Compte> listDesComptesPourChaqueProprio)
        {
            AdressePostaleSegmentee adrPostSeg = null;
            string codePost = "";
            List<FormatExcelListeHuissier> listSuiviPourHhuissier = new List<FormatExcelListeHuissier>();
            foreach (Compte compte in listDesComptesPourChaqueProprio)
            {
                FormatExcelListeHuissier felh = new FormatExcelListeHuissier();
                felh.Colonne_c = "500";
                felh.Colonne_d = "02";
                felh.Colonne_f = compte.No_Dossier + "-" + numLot.ToString().PadLeft(3, '0');
                felh.Colonne_k = "1";
                felh.Colonne_m = "COMITE DE GESTION DE LA TAXE SCOLAIRE DE L'ILE DE MONTREAL";
                felh.Colonne_n = "DM";
                felh.Colonne_q = "DF";
                felh.Colonne_au = "C2";
                felh.Colonne_p = compte.Defendeur;
                felh.Colonne_v = compte.Destinataire;
                if (dicAdresse.TryGetValue(compte.No_Dossier.Trim(), out adrPostSeg))
                {
                    codePost = (!String.IsNullOrEmpty(adrPostSeg.CODE_POST) ? adrPostSeg.CODE_POST.Trim() : "");
                    felh.Colonne_w = (adrPostSeg.NO_CIV == null ? "" : adrPostSeg.NO_CIV.ToString());
                    felh.Colonne_y = (!String.IsNullOrEmpty(adrPostSeg.NOM_VOIE_CV) ? adrPostSeg.NOM_VOIE_CV.Trim() : adrPostSeg.NOM_VOIE_IE);
                    felh.Colonne_z = (!String.IsNullOrEmpty(adrPostSeg.NO_UNIT) ? adrPostSeg.NO_UNIT.Trim() : " ");
                    felh.Colonne_aa = (!String.IsNullOrEmpty(adrPostSeg.NOM_MUN_CV) ? adrPostSeg.NOM_MUN_CV.Replace(" QC", "").Trim() : adrPostSeg.NOM_MUN_IE.Replace(" QC", ""));
                    felh.Colonne_ab = "QC";
                    felh.Colonne_ac = "CA";
                    felh.Colonne_ad = (codePost.Length > 3 ? codePost.Insert(3, " ") : codePost);
                }

                listSuiviPourHhuissier.Add(felh);
            }
            return listSuiviPourHhuissier;
        }

        private  void ChangerNomColonneListeSuiviPourHuissier(ref DataTable dataTable)
        {
            dataTable.Columns["Colonne_a"].ColumnName = "Cause";
            dataTable.Columns["Colonne_b"].ColumnName = "Cause autre";
            dataTable.Columns["Colonne_c"].ColumnName = "District";
            dataTable.Columns["Colonne_d"].ColumnName = "Cour";
            dataTable.Columns["Colonne_e"].ColumnName = "Circonscription";
            dataTable.Columns["Colonne_f"].ColumnName = "Dossier client";
            dataTable.Columns["Colonne_g"].ColumnName = "Contact";
            dataTable.Columns["Colonne_h"].ColumnName = "Au soin de";
            dataTable.Columns["Colonne_i"].ColumnName = "Dette";
            dataTable.Columns["Colonne_j"].ColumnName = "Dette total";
            dataTable.Columns["Colonne_k"].ColumnName = "Perception";
            dataTable.Columns["Colonne_l"].ColumnName = "Note (tél.)";
            dataTable.Columns["Colonne_m"].ColumnName = "Demandeur";
            dataTable.Columns["Colonne_n"].ColumnName = "Demandeur type";
            dataTable.Columns["Colonne_o"].ColumnName = "Demandeur liens";
            dataTable.Columns["Colonne_p"].ColumnName = "Defendeur";
            dataTable.Columns["Colonne_q"].ColumnName = "Defendeur type";
            dataTable.Columns["Colonne_r"].ColumnName = "Procedure";
            dataTable.Columns["Colonne_s"].ColumnName = "Date présentable";
            dataTable.Columns["Colonne_t"].ColumnName = "Date limite";
            dataTable.Columns["Colonne_u"].ColumnName = "Palais";
            dataTable.Columns["Colonne_v"].ColumnName = "Destinataire";
            dataTable.Columns["Colonne_w"].ColumnName = "Civiq";
            dataTable.Columns["Colonne_x"].ColumnName = "Artere";
            dataTable.Columns["Colonne_y"].ColumnName = "Rue";
            dataTable.Columns["Colonne_z"].ColumnName = "Bureau";
            dataTable.Columns["Colonne_aa"].ColumnName = "Ville";
            dataTable.Columns["Colonne_ab"].ColumnName = "Province";
            dataTable.Columns["Colonne_ac"].ColumnName = "Pays";
            dataTable.Columns["Colonne_ad"].ColumnName = "Code postal";
            dataTable.Columns["Colonne_ae"].ColumnName = "Per diem";
            dataTable.Columns["Colonne_af"].ColumnName = "Date intérêt";
            dataTable.Columns["Colonne_ag"].ColumnName = "Montant versement";
            dataTable.Columns["Colonne_ah"].ColumnName = "Date versement";
            dataTable.Columns["Colonne_ai"].ColumnName = "Nombre de mois de retard";
            dataTable.Columns["Colonne_aj"].ColumnName = "Permis";
            dataTable.Columns["Colonne_ak"].ColumnName = "Permis statut";
            dataTable.Columns["Colonne_al"].ColumnName = "Date de naissance";
            dataTable.Columns["Colonne_am"].ColumnName = "Plaque";
            dataTable.Columns["Colonne_an"].ColumnName = "Marque";
            dataTable.Columns["Colonne_ao"].ColumnName = "Model";
            dataTable.Columns["Colonne_ap"].ColumnName = "Numéro de série";
            dataTable.Columns["Colonne_aq"].ColumnName = "Annèe";
            dataTable.Columns["Colonne_ar"].ColumnName = "Couleur";
            dataTable.Columns["Colonne_as"].ColumnName = "Contrat";
            dataTable.Columns["Colonne_at"].ColumnName = "Ventilation";
            dataTable.Columns["Colonne_au"].ColumnName = "Classe";
            dataTable.Columns["Colonne_av"].ColumnName = "Document";
        }
    }
}
