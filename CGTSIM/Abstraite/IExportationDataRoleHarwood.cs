using CGTSIM.Entite;
//using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
namespace CGTSIM.Abstraite
{
    public interface IExportationDataRoleHarwood
    {
        System.Data.DataTable ConstruireDataTable(Dictionary<string, DepotRole> depotRoleDic, ref System.Data.DataTable dataTable);
        void ExporterDataGridViewToXls(DataGridView grdBrowse);
    }
}
