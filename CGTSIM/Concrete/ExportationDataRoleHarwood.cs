using CGTSIM.Abstraite;
using CGTSIM.Entite;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using System.Data;

namespace CGTSIM.Concrete
{
    public class ExportationDataRoleHarwood : IExportationDataRoleHarwood
    {
        public ExportationDataRoleHarwood(string _nomXls)
        {
            nomXls = _nomXls;
        }
        //private System.Data.DataTable dataTable;
        private string nomXls;

        public void ExporterDataGridViewToXls(DataGridView grdBrowse)
        {
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;

            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
            xlWorkSheet.Cells.NumberFormat = "@";
            int i = 0;
            int j = 0;

            for (i = 1; i < grdBrowse.Columns.Count + 1; i++)
            {
                xlWorkSheet.Cells[1, i] = grdBrowse.Columns[i - 1].HeaderText;
            }
            for (i = 0; i < grdBrowse.Rows.Count - 1; i++)
            {
                for (j = 0; j < grdBrowse.Columns.Count; j++)
                {
                    xlWorkSheet.Cells[i + 2, j + 1] = grdBrowse.Rows[i].Cells[j].Value.ToString();
                }
            }



            xlWorkBook.SaveAs(nomXls + ".xls", Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
            xlWorkBook.Close(true, misValue, misValue);
            xlApp.Quit();
            Marshal.ReleaseComObject(xlWorkSheet);
            Marshal.ReleaseComObject(xlWorkBook);
            Marshal.ReleaseComObject(xlApp);
        }

        public System.Data.DataTable ConstruireDataTable(Dictionary<string, DepotRole> depotRoleDic, ref System.Data.DataTable dataTable)
        {

            dataTable = new System.Data.DataTable();
            dataTable.Columns.Add("Matricule");
            dataTable.Columns.Add("Adresse");
            dataTable.Columns.Add("Proprietaire");
            foreach (var obj in depotRoleDic)
            {
                var row = dataTable.NewRow();
                row["Matricule"] = obj.Value.Matricule;
                row["Adresse"] = obj.Value.Adresse;
                row["Proprietaire"] = obj.Value.Proprio;
                dataTable.Rows.Add(row);


            }
            return dataTable;
        }

    }
}
