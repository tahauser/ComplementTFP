using System;
using System.IO;
using System.Data;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using ProgressBar;

namespace OfficeTools
{
	public class CopyToExcel
	{
        bool error = false;

		public CopyToExcel(System.Data.DataTable excelTable, string filePath, string fileName)
		{
            ExportData(excelTable, int.MaxValue, filePath, fileName);
        }

   		public CopyToExcel(System.Data.DataTable excelTable, int columnExported, string filePath, string fileName)
        {
            ExportData(excelTable, columnExported, filePath, fileName);
        }

        private void ExportData(System.Data.DataTable excelTable, int columnExported, string filePath, string fileName)
        {
            SaveFileDialog saveFile = new SaveFileDialog();

			saveFile.FileName = fileName;
			saveFile.Filter = "Classeur Excel (*.xlsx)|*.xlsx|Fichier CSV (*.csv)|*.csv";
			saveFile.InitialDirectory = filePath;
			saveFile.AddExtension = true;
			saveFile.OverwritePrompt = true;
			saveFile.RestoreDirectory = true;

			if (saveFile.ShowDialog() == DialogResult.Cancel)
				return;

			// On change le curseur
			Cursor.Current = Cursors.WaitCursor;

			// On affiche le progressbar
			FormProgressBar FormProgress = new FormProgressBar("Exportation Excel", true, excelTable.Rows.Count);

			if (saveFile.FileName.IndexOf(".xlsx") != -1)
			{
                _Application excelApp = new Microsoft.Office.Interop.Excel.Application();

                excelApp.Workbooks.Add();
                excelApp.DisplayAlerts = false;

                _Worksheet workSheet = excelApp.ActiveSheet;

                try
                {
			    	// On imprime les entêtes
				    for (int x = 0; x < excelTable.Columns.Count; x++)
                        if (x < columnExported)
    					    workSheet.Cells[1, x + 1] = excelTable.Columns[x].ColumnName;

    				// On imprime le contenu
	    			for (int x = 0; x < excelTable.Rows.Count; x++)
		    		{
                        if (FormProgress.Cancelled)
                            break;

			    		FormProgress.UpdateProgressBar();

				    	for (int y = 0; y < excelTable.Columns.Count; y++)
                        {
                            if (y < columnExported)
                            {
                                if (excelTable.Columns[y].DataType.FullName == "String.DateTime" || excelTable.Columns[y].DataType.FullName == "System.String")
                                    workSheet.Cells[x + 2, y + 1] = "'" + excelTable.Rows[x][y];
                                else
                                    workSheet.Cells[x + 2, y + 1] = excelTable.Rows[x][y];
                            }
                        }
            		}

                    if (!FormProgress.Cancelled)
                        workSheet.SaveAs(saveFile.FileName);

                    excelApp.Quit();
                }
                catch
                {
                    error = true;
                }

				Marshal.FinalReleaseComObject(workSheet);
				Marshal.FinalReleaseComObject(excelApp);

				workSheet = null;
				excelApp = null;
			}

			else
			{
                try
                {
                    StreamWriter sw = new StreamWriter(saveFile.FileName, false, Encoding.Default);

                    // On imprime les entêtes
                    for (int x = 0; x < excelTable.Columns.Count; x++)
                        sw.Write(excelTable.Columns[x].ColumnName + ";");

                    sw.Write(sw.NewLine);

                    // On imprime le contenu
                    foreach (DataRow dr in excelTable.Rows)
                    {
                        FormProgress.UpdateProgressBar();
                        for (int x = 0; x < excelTable.Columns.Count; x++)
                            sw.Write(dr[x].ToString() + ";");

                        sw.Write(sw.NewLine);
                    }
                    sw.Close();
                }
                catch
                {
                    error = true;
                }
            }

			// On réinitialise le curseur
			Cursor.Current = Cursors.Default;

            // On cache le progressbar
            FormProgress.Visible = false;

            if (error)
                MessageBox.Show("Impossible d'écrire dans le fichier spécifié.\r\nExportation annulée.", System.Windows.Forms.Application.ProductName + " - Excel", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            else if (FormProgress.Cancelled)
                MessageBox.Show("Traitement arrêté par l'utilisateur.\r\nExportation annulée.", System.Windows.Forms.Application.ProductName + " - Excel", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            else
                MessageBox.Show("Exportation terminée.", System.Windows.Forms.Application.ProductName + " - Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // On ferme le progressbar
            FormProgress.Close();
        }

    }
}
