using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CGTSIM.Abstraite;
using CGTSIM.Concrete;
using CGTSIM.Entite;
using Microsoft.Reporting.WinForms;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;


namespace CGTSIM
{
    public partial class FormPreviewReport : FormPreview
    {
        DataTable dataTable;
        List<SommaireRole> listSomRole;
        string reportName, reportSubTitle,numLot;//, pNo_Parent;
        DataTable subReportAnalyse, subReportGroupe, subReportNote, subReportCertificatsGroupes;
        private ReportDataSource rdsCertificatGroupe;
        private ITransformPdfToText transformPdfToText;
        private IAnalyseText analyseText;
        private IExtractionSource extractionSource;
        public FormPreviewReport(DataTable dt, 
                                            string report, 
                                            string name, string subTitle, 
                                            DataTable dtSubReportAnalyse, 
                                            DataTable dtSubReportGroupe, 
                                            DataTable dtSubReportNote)
        {
            InitializeComponent();

            // On ajuste le titre du formulaire
            this.Text = name;

            // On identifie la "DataTable"
            dataTable = dt;
            subReportAnalyse = dtSubReportAnalyse;
            subReportGroupe = dtSubReportGroupe;
            subReportNote = dtSubReportNote;
            // On configure les paramètres du rapport
            reportName = report;
            reportSubTitle = subTitle;
            // On charge les évènements du formulaire
            Load += new System.EventHandler(FormPreview_Load1);
        }

        private void FormPreview_Load1(object sender, EventArgs e)
        {
            // On définit les propriétés du rapport
            ReportDataSource rds = new ReportDataSource();
            ReportParameter[] param = new ReportParameter[5];

            // Paramètres communs à tous les rapports
            param[0] = new ReportParameter("Compagnie", Application.CompanyName);
            param[1] = new ReportParameter("Titre", Text);
            param[2] = new ReportParameter("SousTitre", reportSubTitle);
            param[3] = new ReportParameter("Application", Properties.Resources.ApplicationName + " (" + Connection.ConnectApplication.GetCurrentUser() + ")");
            param[4] = new ReportParameter("No_dossier");
            // On configure le "ReportDataSource"
            rds.Name = "ReportSource";
            rds.Value = dataTable;

            // On identifie le répertoire des rapports
            string path = Properties.Settings.Default.ReportFolder;

            // On configure le "ReportViewer"
            reportViewer.Reset();
            reportViewer.LocalReport.ReportPath = Path.Combine(path, reportName);

            if (rds.Name != null)
                reportViewer.LocalReport.DataSources.Add(rds);

            reportViewer.LocalReport.DataSources.Add(new ReportDataSource() { Name = "ReportSourceGroupe", Value = subReportGroupe });
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource() { Name = "ReportSourceNote", Value = subReportNote });
            reportViewer.LocalReport.SetParameters(param);
            //reportViewer.Reset();
            reportViewer.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(Detail_SubreportProcessing);
            
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 75;


            reportViewer.RefreshReport();
        }

        void Detail_SubreportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            DataTable dtAnalyse = null;
            DataTable dtGroupe = null;
            DataTable dtNote = null;
            //DataRow[] rows = null;
            DataView dataView = null;

            //int count = 0;
            string No_dossier = e.Parameters["No_dossier"].Values[0].ToString();

            if (subReportAnalyse != null)
            {   
                dataView = subReportAnalyse.DefaultView; 
                dataView.RowFilter="No_Dossier = '" + No_dossier + "'";

                dtAnalyse = (dataView.Count> 0?subReportAnalyse.AsEnumerable()
                            .Where(r => r.Field<string>("No_Dossier") == No_dossier)
                            .OrderBy(x => x.Field<string>("No_Dossier"))
                            .CopyToDataTable():null);
                ReportDataSource rds = new ReportDataSource("ReportSourceAnalyse", dtAnalyse);
                e.DataSources.Add(rds);
            }
            
            if (subReportGroupe != null)
            {   dataView = subReportGroupe.DefaultView; 
                dataView.RowFilter="No_Parent = '" + No_dossier + "'";
                
                dtGroupe = (dataView.Count > 0?subReportGroupe.AsEnumerable()
                            .Where(r => r.Field<string>("No_Parent") == No_dossier)
                            .OrderBy(x => x.Field<string>("No_Dossier"))
                            .CopyToDataTable():null);

                if (dtGroupe != null)
                {
                    ReportDataSource rds1 = new ReportDataSource("ReportSourceGroupe", dtGroupe);
                    e.DataSources.Add(rds1);
                }
            }

            if (subReportNote != null)
            {
                dataView = subReportNote.DefaultView;
                dataView.RowFilter = "No_Dossier = '" + No_dossier + "'";


                dtNote = (dataView.Count > 0 ? subReportNote.AsEnumerable()
                        .Where(r => r.Field<string>("No_dossier") == No_dossier)
                        .OrderByDescending(x => x.Field<int>("Id_Note"))
                        .CopyToDataTable() : subReportNote);

                ReportDataSource rds2 = new ReportDataSource("ReportSourceNote", dtNote);
                e.DataSources.Add(rds2);
            }
        }


        public FormPreviewReport(DataTable dt, string report, string name, string subTitle, DataTable dtSubReportCertificatsGroupes,string _numLot)
        {
            InitializeComponent();
            transformPdfToText = new TransformPdfToText();
            analyseText = new AnalyseText();
            extractionSource = new ExtractionSource();
            // On ajuste le titre du formulaire
            this.Text = name;

            // On identifie la "DataTable"
            dataTable = dt;

            // On configure les paramètres du rapport
            reportName = report;
            reportSubTitle = subTitle;

            subReportCertificatsGroupes = dtSubReportCertificatsGroupes;
            numLot = _numLot;
            // On charge les évènements du formulaire
            Load += new System.EventHandler(FormPreview_LoadMainReportCertificatsGroupes);
        }

        private  void FormPreview_LoadMainReportCertificatsGroupes(object sender, EventArgs e)
        {
            //string pathExport = Properties.Settings.Default.PathExportCertifPresidentPDF;
            string nomFichier = (new StringBuilder("CertificatPresident_").Append("Lot_").Append(numLot).Append("_").Append(DateTime.Now.ToShortDateString().ToString()).Append(".pdf")).ToString();
            
            // On définit les propriétés du rapport
            ReportDataSource rds = new ReportDataSource();
            ReportParameter[] param = new ReportParameter[5];

            // Paramètres communs à tous les rapports
            param[0] = new ReportParameter("Compagnie", Application.CompanyName);
            param[1] = new ReportParameter("Titre", Text);
            param[2] = new ReportParameter("SousTitre", reportSubTitle);
            param[3] = new ReportParameter("Application", Properties.Resources.ApplicationName + " (" + Connection.ConnectApplication.GetCurrentUser() + ")");
            param[4] = new ReportParameter("pNo_Parent");
            // On configure le "ReportDataSource"
            rds.Name = "ReportSource";
            rds.Value = dataTable;

            // On identifie le répertoire des rapports
            string path = Properties.Settings.Default.ReportFolder;

            // On configure le "ReportViewer"
            reportViewer.Reset();
            reportViewer.LocalReport.ReportPath = Path.Combine(path, reportName);

            if (rds.Name != null)
                reportViewer.LocalReport.DataSources.Add(rds);

            reportViewer.LocalReport.DataSources.Add(new ReportDataSource() { Name = "ReportSourceDetails", Value = subReportCertificatsGroupes });

            reportViewer.LocalReport.SetParameters(param);
            //reportViewer.Reset();
            reportViewer.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(DetailSubReportCertificatsGroupes_SubreportProcessing);

            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);

            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 75;

            //LocalReport MonRapport = new LocalReport();
            //MonRapport.ReportEmbeddedResource = Path.Combine(path, reportName);//@reportName;
            //MonRapport.DataSources.Add(rds);
            //MonRapport.DataSources.Add(new ReportDataSource("ReportSourceDetails"));
            //MonRapport.ReportPath = Path.Combine(path, reportName);
            //MonRapport.SetParameters(param);
            //MonRapport.PrintToPrinter();

            reportViewer.RefreshReport();
            
            //SavePDF(reportViewer, Path.Combine(pathExport,nomFichier));
            
            //string[] extractedText;
            //extractedText = transformPdfToText.TransformerPdfToText(Path.Combine(pathExport, nomFichier));
            //Dictionary<Int64, IndexCertificatPresidentPdf> listIndexCertifPresident = analyseText.RetournerIndexPdfCertificatPresident(extractedText);
            ////Ouvrir le fichier pdf global des relevés
            //PdfDocument globalDoc = PdfReader.Open(Path.Combine(pathExport, nomFichier), PdfDocumentOpenMode.Import);
            ////Supprimer les certificats déja éxistants dans le dossier de destination
            //DirectoryInfo directory = new DirectoryInfo(pathExport);

            //directory.EnumerateFiles().Where(x=>x.Name.StartsWith("CP_")).ToList().ForEach(f => f.Delete());
            //string nomPieceJointe="";
            //foreach (KeyValuePair<Int64, IndexCertificatPresidentPdf> objCp in listIndexCertifPresident)
            //{
            //     nomPieceJointe = extractionSource.ExtractPagesCertificatDuPresidentParNoParent(objCp.Value, globalDoc, pathExport);
            //}

            ////Imprimer via adobe reader
            //Process p = new Process();
            //p.StartInfo = new ProcessStartInfo()
            //{
            //    CreateNoWindow = true,
            //    Verb = "print",
            //    FileName = nomPieceJointe, //put the correct path here
                
            //};
            //p.Start();
        }
        /*
        private static void ExecuteRawFilePrinter()
        {
            Process process = new Process();
            process.StartInfo.FileName = @"C:\Program Files (x86)\Adobe\Acrobat Reader DC\AcroRd32.exe";
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process.StartInfo.Arguments = string.Format("-p \"c:\\Users\\Me\\Desktop\\mypdffile.pdf\" \"gdn02ptr006\"");
            process.Start();
            process.WaitForExit();
        }
        private void SavePDF(ReportViewer viewer, string savePath)

        {
            //await RetournerBytes();
             byte[] Bytes = viewer.LocalReport.Render(format: "PDF", deviceInfo: "<DeviceInfo>" +
                                                                        "  <OutputFormat>PDF</OutputFormat>" +
                                                                        "  <PageWidth>8.5in</PageWidth>" +
                                                                        "  <PageHeight>11.0in</PageHeight>" +
                                                                        "  <MarginTop>0in</MarginTop>" +
                                                                        "  <MarginLeft>0in</MarginLeft>" +
                                                                        "  <MarginRight>0in</MarginRight>" +
                                                                        "  <MarginBottom>0in</MarginBottom>" +
                                                                        "  <EmbedFonts>None</EmbedFonts>" +
                                                                        "</DeviceInfo>");

            using (FileStream stream = new FileStream(savePath, FileMode.Create))
            {
                stream.Write(Bytes, 0, Bytes.Length);
            }

        }
        */
        public FormPreviewReport(List<SommaireRole> _listSomRole, string report, string name, string subTitle)
        {
            InitializeComponent();

            // On ajuste le titre du formulaire
            this.Text = name;

            // On identifie la "DataTable"
            listSomRole = _listSomRole;

            // On configure les paramètres du rapport
            reportName = report;
            reportSubTitle = subTitle;

            // On charge les évènements du formulaire
            Load += new System.EventHandler(FormPreview_Load2);
        }

        private void FormPreview_Load2(object sender, EventArgs e)
        {
            // On définit les propriétés du rapport
            ReportDataSource rds = new ReportDataSource();
            ReportParameter[] param = new ReportParameter[4];

            // Paramètres communs à tous les rapports
            param[0] = new ReportParameter("Compagnie", Application.CompanyName);
            param[1] = new ReportParameter("Titre", Text);
            param[2] = new ReportParameter("SousTitre", reportSubTitle);
            param[3] = new ReportParameter("Application", Properties.Resources.ApplicationName + " (" + Connection.ConnectApplication.GetCurrentUser() + ")");

            // On configure le "ReportDataSource"
            rds.Name = "ReportSource";
            rds.Value = listSomRole;

            // On identifie le répertoire des rapports
            string path = Properties.Settings.Default.ReportFolder;

            // On configure le "ReportViewer"
            reportViewer.Reset();
            reportViewer.LocalReport.ReportPath = Path.Combine(path, reportName);

            if (rds.Name != null)
                reportViewer.LocalReport.DataSources.Add(rds);

            reportViewer.LocalReport.SetParameters(param);
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);

            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 75;



            reportViewer.RefreshReport();
        }

        public FormPreviewReport(DataTable dt, string report, string name, string subTitle)
        {
            InitializeComponent();

            // On ajuste le titre du formulaire
            this.Text = name;

            // On identifie la "DataTable"
            dataTable = dt;

            // On configure les paramètres du rapport
            reportName = report;
            reportSubTitle = subTitle;

            // On charge les évènements du formulaire
            Load += new System.EventHandler(FormPreview_Load);
        }

        private void FormPreview_Load(object sender, EventArgs e)
        {
            // On définit les propriétés du rapport
            ReportDataSource rds = new ReportDataSource();
            ReportParameter[] param = new ReportParameter[4];

            // Paramètres communs à tous les rapports
            param[0] = new ReportParameter("Compagnie", Application.CompanyName);
            param[1] = new ReportParameter("Titre", Text);
            param[2] = new ReportParameter("SousTitre", reportSubTitle);
            param[3] = new ReportParameter("Application", Properties.Resources.ApplicationName + " (" + Connection.ConnectApplication.GetCurrentUser() + ")");

            // On configure le "ReportDataSource"
            rds.Name = "ReportSource";
            rds.Value = dataTable;

            // On identifie le répertoire des rapports
            string path = Properties.Settings.Default.ReportFolder;

            // On configure le "ReportViewer"
            reportViewer.Reset();
            reportViewer.LocalReport.ReportPath = Path.Combine(path, reportName);

            if (rds.Name != null)
                reportViewer.LocalReport.DataSources.Add(rds);

            reportViewer.LocalReport.SetParameters(param);
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);

            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 75;

            
            
            reportViewer.RefreshReport();
        }

        void DetailSubReportCertificatsGroupes_SubreportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            DataTable dtSubReportCertificatsGroupes = null;
            //DataTable dtGroupe = null;
            //DataTable dtNote = null;
            //DataRow[] rows = null;
            DataView dataView = null;

           // int count = 0;
            string No_Parent = e.Parameters["pNo_Parent"].Values[0].ToString();

            if (subReportCertificatsGroupes != null)
            {
                dataView = subReportCertificatsGroupes.DefaultView;
                dataView.RowFilter = "No_Parent = '" + No_Parent + "'";

                dtSubReportCertificatsGroupes = (dataView.Count > 0 ? subReportCertificatsGroupes.AsEnumerable()
                            .Where(r => r.Field<string>("No_Parent") == No_Parent)
                            .OrderBy(x => x.Field<string>("No_Parent"))
                            .CopyToDataTable() : null);
                ReportDataSource rds = new ReportDataSource("ReportSourceDetails", dtSubReportCertificatsGroupes);
                e.DataSources.Add(rds);
                rdsCertificatGroupe = rds;
            }

            //if (subReportGroupe != null)
            //{
            //    dataView = subReportGroupe.DefaultView;
            //    dataView.RowFilter = "No_Parent = '" + No_dossier + "'";

            //    dtGroupe = (dataView.Count > 0 ? subReportGroupe.AsEnumerable()
            //                .Where(r => r.Field<string>("No_Parent") == No_dossier)
            //                .OrderBy(x => x.Field<string>("No_Dossier"))
            //                .CopyToDataTable() : null);

            //    if (dtGroupe != null)
            //    {
            //        ReportDataSource rds1 = new ReportDataSource("ReportSourceGroupe", dtGroupe);
            //        e.DataSources.Add(rds1);
            //    }
            //}

            //if (subReportNote != null)
            //{
            //    dataView = subReportNote.DefaultView;
            //    dataView.RowFilter = "No_Dossier = '" + No_dossier + "'";


            //    dtNote = (dataView.Count > 0 ? subReportNote.AsEnumerable()
            //            .Where(r => r.Field<string>("No_dossier") == No_dossier)
            //            .OrderByDescending(x => x.Field<int>("Id_Note"))
            //            .CopyToDataTable() : null);

            //    ReportDataSource rds2 = new ReportDataSource("ReportSourceNote", dtNote);
            //    e.DataSources.Add(rds2);
            //}
        }

        //private void Extraire_Courriel_EtatDeCompte()
        //{
        //    pBar1.Value = 0;
        //    StringBuilder sujet;
        //    AdressePostale adresse;
        //    string nomPieceJointe;
        //    ReleveCompte releveNotaire;
        //    string[] extractedText;
        //    string EtatDeComptePdfGlobal = gfcSource.txtFichier.Text;
        //    Dictionary<int, AdressePostale> listAdresse;
        //    List<Int32> listNoIntExt = null;

        //    //WaitWindow.Set("Extraction des releves de compte par notaire!", WaitWindow.Action.NoWaitStayUp);
        //    Dictionary<string, TypeUnite> dicTypeUnite = remoteView.RetournerRvTypeUnite();
        //    extractedText = transformPdfToText.TransformerPdfToText(EtatDeComptePdfGlobal);
        //    Dictionary<int, ReleveCompte> listReleve = analyseText.RetournerListEtatDeCompte(extractedText);
        //    //WaitWindow.Clear();

        //    //WaitWindow.Set("Extraction des données des notaires de TFP", WaitWindow.Action.NoWaitStayUp);
        //    listNoIntExt = listReleve.Keys.OrderBy(x => x).ToList();
        //    int absent = listNoIntExt.Where(x => x == 2888017).FirstOrDefault();

        //    listAdresse = remoteView.RetournerListeAdresses(listNoIntExt);
        //    listDataNotaire = remoteView.RetournerListeInterv_From_ListeNo(listNoIntExt);
        //    //WaitWindow.Clear();
        //    //WaitWindow.Set("Liaison des releves de compte au notaires!", WaitWindow.Action.NoWaitStayUp);
        //    //Ouvrir le fichier pdf global des relevés
        //    PdfDocument globalDoc = PdfReader.Open(EtatDeComptePdfGlobal, PdfDocumentOpenMode.Import);
        //    pBar1.Maximum = listDataNotaire.Count;
        //    foreach (KeyValuePair<int, Notaire> dataNotaire in listDataNotaire)
        //    {
        //        if (listAdresse.TryGetValue(dataNotaire.Key, out adresse))
        //        {
        //            dataNotaire.Value.AdressePostaleLineaire = adressage.BuildAdress(" ", ref adresse, dicTypeUnite);
        //            dataNotaire.Value.NomMun_CodePost = adresse.NomMun_CodePost;
        //        }
        //        if (listReleve.TryGetValue(dataNotaire.Key, out releveNotaire))
        //        {
        //            dataNotaire.Value.Releve = releveNotaire;
        //            if (cboTypeExtraction.SelectedIndex == (int)SourceExtractionDonneeNotaire.EtatDeCompte)
        //                sujet = new StringBuilder("CGTSIM : Service à la clientelle - ");
        //            else sujet = new StringBuilder(cboService.Text.Trim());
        //            dataNotaire.Value.Courriel.Sujet = sujet.Append(dataNotaire.Key.ToString())
        //                                                .Append(" - État de compte ")
        //                                                .Append(releveNotaire.dateReleve)
        //                                                .ToString();
        //            nomPieceJointe = extractionSource.ExtractPagesEtatDeCompteParNotaire(dataNotaire.Value, globalDoc, dirSavePathExtractionDataEtatCompte.ToString());
        //            dataNotaire.Value.Courriel.pieceJointe = nomPieceJointe;
        //        }
        //        pBar1.Value++;
        //        pBar1.Refresh();
        //    }
        //    //WaitWindow.Clear();
        //    //Serializer le resultat
        //    //WaitWindow.Set("Sauvegarde des donnees", WaitWindow.Action.NoWaitStayUp);
        //    //StringBuilder dirSavecheminExtractionEtatCompte = new StringBuilder(notaireDataFilePath).Append("\\").Append("EtatsCompte");
        //    serialize.EnregistrerInfosIntervExt(dirSavePathExtractionDataEtatCompte.ToString(), listDataNotaire);
        //    //WaitWindow.Clear();
        //}


        //private void FormCourrielNotaire_OnImporterAdresseCourrielFromEtatCompte(object sender, EventArgs e)
        //{
        //    StringBuilder message;
        //    fichierSourceExtraction = gfcSource.txtFichier.Text;
        //    try
        //    {
        //        fileService.SupprimerLesDonneesGeneres(dirSavePathExtractionDataEtatCompte);
        //        Extraire_Courriel_EtatDeCompte();
        //        int nbcourrielExtrait = listDataNotaire.Count();
        //        message = new StringBuilder().Append(DateTime.Now).Append(": Extraction des etats de comptes").Append("\r").Append("Nombre de releves extraits: ").Append(nbcourrielExtrait.ToString()).Append("\r");
        //        txtLog.Text = txtLog.Text + message.ToString();
        //        journalisation.AffecterJournal(ref journal, txtLog.Text, (int)SourceExtractionDonneeNotaire.EtatDeCompte, gfcSource.txtFichier.Text, gfcExclusion.txtFichier.Text, gfcMessage.txtFichier.Text, gfcValidationPJ.txtFichier.Text, (int)ProchainTraitement.GererExclusion);
        //        journalisation.Enregistrer(journal);
        //        Rafraichir();
        //    }
        //    catch (System.Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "Extraction", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
    }
}
