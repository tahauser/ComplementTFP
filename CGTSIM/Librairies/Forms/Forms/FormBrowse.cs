using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.IO;
using System.Windows.Forms;
using OfficeTools;

namespace CGTSIM
{
    public partial class FormBrowse : FormDialog
    {
        DataTable _dt;
        private string _filePath, _fileName;
        private int _displayColumn = int.MaxValue;

        /// <summary>
        /// Définit la "DataTable" à afficher
        /// </summary>
        [Description("Définit la table à afficher.")]
        [Category("Custom")]
        public DataTable DisplayTable
        {
            get { return _dt; }
            set
            {
                _dt = value;
                RefreshGrid(_dt);
            }
        }

        /// <summary>
        /// Indique le nombre de colonne à afficher
        /// </summary>
        [Description("Indique le nombre de colonne à afficher.")]
        [Category("Custom")]
        [DefaultValue(int.MaxValue)]
        public int DisplayColumn
        {
            get { return _displayColumn; }
            set
            {
                _displayColumn = value;
                RefreshColumn(_dt);
            }

        }

        /// <summary>
        /// Indique le chemin par défaut
        /// </summary>
        [Description("Indique le chemin par défaut.")]
        [Category("Custom")]
        public string FilePath
        {
            get { return _filePath; }
            set { _filePath = value; }
        }

        /// <summary>
        /// Indique le nom du fichier par défaut
        /// </summary>
        [Description("Indique le nom du fichier par défaut.")]
        [Category("Custom")]
        [DefaultValue(true)]
        public string FileName
        {
            get { return _fileName; }
            set { _fileName = value; }
        }

        /// <summary>
        /// Indique si le bouton de sauvegarde en texte est visible
        /// </summary>
        [Description("Indique si le bouton de sauvegarde en texte est visible.")]
        [Category("Custom")]
        [DefaultValue(true)]
        public bool ShowSaveButton
        {
            set { btnSave.Visible = value; }
        }

        /// <summary>
        /// Indique si le bouton d'exportation en Excel est visible
        /// </summary>
        [Description("Indique si le bouton d'exportation en Excel est visible.")]
        [Category("Custom")]
        [DefaultValue(true)]
        public bool ShowExcelButton
        {
            set { btnExcel.Visible = value; }
        }

        /// <summary>
        /// Indique si le bouton d'impression est visible
        /// </summary>
        [Description("Indique si le bouton d'impression est visible")]
        [Category("Custom")]
        [DefaultValue(false)]
        public bool ShowPrintButton
        {
            set { btnPrint.Visible = value; }
        }
        
        public FormBrowse()
        {
            InitializeComponent();
        }

        public FormBrowse(string title, DataTable dt)
        {
            InitializeComponent();

            Text = title;
            DisplayTable = dt;
            RefreshGrid(dt);

            for (int x = 0; x < dt.Columns.Count; x++)
            {
                if (grdBrowse.Columns[x].ValueType == typeof(Decimal) || grdBrowse.Columns[x].ValueType == typeof(int))
                    grdBrowse.Columns[x].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void RefreshGrid(DataTable dt)
        {
            grdBrowse.DataSource = dt;
            grdBrowse.Refresh();

            lblCount.Text = string.Format("{0:N0} ligne{1}", dt.Rows.Count, dt.Rows.Count > 1 ? "s" : "");
        }

        private void RefreshColumn(DataTable dt)
        {
            for (int x = 0; x < dt.Columns.Count; x++)
            {
                if (x > DisplayColumn - 1)
                    grdBrowse.Columns[x].Visible = false;
            }
        }

        private void button_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (DisplayTable == null)
            {
                MessageBox.Show("La propriété 'DisplayTable' doit être définie.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (FilePath == null)
            {
                MessageBox.Show("La propriété 'FilePath' doit être définie.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            string textFile = string.Empty;

            if (FileName != null)
                textFile = Path.GetFileNameWithoutExtension(FileName);

            SaveFileDialog saveFile = new SaveFileDialog();

            saveFile.FileName = textFile;
            saveFile.Filter = "Fichier texte (*.txt)|*.txt";
            saveFile.InitialDirectory = FilePath;
            saveFile.AddExtension = true;
            saveFile.OverwritePrompt = true;
            saveFile.RestoreDirectory = true;

            if (saveFile.ShowDialog() == DialogResult.Cancel)
                return;

            try
            {
                using (StreamWriter writer = new StreamWriter(saveFile.FileName))
                {
                    for (int row = 0; row < DisplayTable.Rows.Count; row++)
                    {
                        for (int col = 0; col < DisplayTable.Columns.Count; col++)
                        {
                            if (col < DisplayColumn)
                                writer.Write(DisplayTable.Rows[row].ItemArray[col]);
                        }

                        writer.WriteLine();
                    }

                    writer.Close();
                    writer.Dispose();
                }

                MessageBox.Show("Exportation terminée.", System.Windows.Forms.Application.ProductName + " - Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nL'opération est annulée.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (DisplayTable == null)
            {
                MessageBox.Show("La propriété 'DisplayTable' doit être définie.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (FilePath == null)
            {
                MessageBox.Show("La propriété 'FilePath' doit être définie.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            CopyToExcel WorkSheet;
            string excelFile = string.Empty;
            
            if (FileName != null)
                excelFile = Path.GetFileNameWithoutExtension(FileName);

            try
            {
                if (DisplayColumn < int.MaxValue)
                    WorkSheet = new CopyToExcel(DisplayTable, DisplayColumn, FilePath, excelFile);
                else
                    WorkSheet = new CopyToExcel(DisplayTable, FilePath, excelFile);
            }

            catch
            {
                MessageBox.Show("Un problème a été signalé par le serveur SQL.\r\nL'opération est annulée.", Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

    }
}
