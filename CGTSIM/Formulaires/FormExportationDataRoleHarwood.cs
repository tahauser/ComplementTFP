using CustomLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;
using CGTSIM.Entite;
using CGTSIM.Concrete;

namespace CGTSIM
{
    public partial class FormExportationDataRoleHarwood : FormBrowse
    {
        private DataTable dataTable;
        private string nomXls;
        private ExportationDataRoleHarwood exportationDataRoleHarwood;

        public FormExportationDataRoleHarwood(Dictionary<string, DepotRole> depotRoleDic, 
                                              string pathDirectory, 
                                              ExportationDataRoleHarwood _exportationDataRoleHarwood)
        {
            InitializeComponent();
            this.ShowExcelButton = this.ShowSaveButton = true;
            this.btnSave.Visible = this.btnExcel.Visible = true;
            
            exportationDataRoleHarwood = _exportationDataRoleHarwood;
            DisplayTable = exportationDataRoleHarwood.ConstruireDataTable(depotRoleDic, ref dataTable);
            FilePath = pathDirectory;// Properties.Settings.Default.TempDir;
            FileName = "DEPOTROLE";
            nomXls = FilePath + "\\" + "DEPOTROLE";
            // On charge les évènements du formulaire
            Load += new System.EventHandler(FormExportationDataRoleHarwood_Load);

        }

        private void FormExportationDataRoleHarwood_Load(object sender, EventArgs e)
        {
            // On lie la table au "DataGridView"
            grdBrowse.DataSource = dataTable;
            grdBrowse.AutoGenerateColumns = false;

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            WaitWindow.Set("Exportation des données sous format .xls");
            exportationDataRoleHarwood.ExporterDataGridViewToXls(grdBrowse);
            WaitWindow.Clear();
            MessageBox.Show(string.Format("Le fichier Excel a été crée dans \\MesDocuments sous \nle nom de: {0} ", nomXls + ".xls"));

        }

        
    }
}
