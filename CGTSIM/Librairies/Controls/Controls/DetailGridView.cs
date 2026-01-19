using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CGTSIM
{
	public partial class DetailGridView : DataGridView
	{
        public enum NewLine { Top, Bottom };

        private string uniqueControlName;
        private NewLine _NewLine = NewLine.Bottom;

        /// <summary>
        /// Indique si la nouvelle ligne est ajoutée au début ou à la fin de la grille
        /// </summary>
        [Description("Indique si la nouvelle ligne est ajoutée au début ou à la fin de la grille.")]
        [Category("Custom")]
        [DefaultValue(NewLine.Bottom)]
        public NewLine AddNewLine
        {
            get { return _NewLine; }
            set { _NewLine = value; }
        }

        public DetailGridView()
		{
			InitializeComponent();

            // On ajoute les gestionnaires d'évènements par défaut
            DataError += new DataGridViewDataErrorEventHandler(DetailGridView_DataError);
            EditingControlShowing += new DataGridViewEditingControlShowingEventHandler(DetailGridView_EditingControlShowing);
            SelectionChanged += new EventHandler(DetailGridView_SelectionChanged);
		}

        private void DetailGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Context == DataGridViewDataErrorContexts.Commit)
                MessageBox.Show("Commit error", Application.ProductName + " - Exception", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            else if (e.Context == DataGridViewDataErrorContexts.CurrentCellChange)
                MessageBox.Show("Cell change", Application.ProductName + " - Exception", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            else if (e.Context == DataGridViewDataErrorContexts.Parsing)
                MessageBox.Show("Parsing error", Application.ProductName + " - Exception", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            else if (e.Context == DataGridViewDataErrorContexts.LeaveControl)
                MessageBox.Show("Leave control error", Application.ProductName + " - Exception", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            else
                MessageBox.Show("Error happened " + e.Context.ToString(), Application.ProductName + " - Exception", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            if (e.Exception is ConstraintException)
            {
                DataGridView view = (DataGridView)sender;
                view.Rows[e.RowIndex].ErrorText = "an error";
                view.Rows[e.RowIndex].Cells[e.ColumnIndex].ErrorText = "an error";

                e.ThrowException = false;
            }
        }

        private void DetailGridView_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            ComboBox cmb = e.Control as ComboBox;

            if (CurrentCell != null && CurrentCell.EditType != null)
                if (CurrentCell.EditType.BaseType.Name == "ComboBox")
                    if (cmb != null)
                        cmb.SelectedIndex = -1;
        }

        private void DetailGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (CurrentCell != null && CurrentCell.EditType != null)
                if (CurrentCell.EditType.BaseType.Name == "ComboBox")
                    if (string.IsNullOrWhiteSpace(CurrentCell.Value.ToString()))
                        CurrentCell.Value = null;
        }

        private void SetColumnOrder()
		{
            if (this.FindForm() == null)
                return;

            // On identifie le contrôle de façon unique
            uniqueControlName = this.FindForm().Name + "_" + this.Name;

            // Si la touche "Shift" est enfoncé au démarrage on utilise les valeurs par défaut
            if ((ModifierKeys & Keys.Shift) != 0)
                return;

            // On vérifie si le "DataGridView" existe dans le dictionnaire
            if (!DataGridViewSetting.Default.ColumnOrder.ContainsKey(uniqueControlName))
                return;

            List<ColumnOrderItem> columnOrder = DataGridViewSetting.Default.ColumnOrder[uniqueControlName];

            // On ajuste la largeur et l'ordre des colonnes
            if (columnOrder != null)
            {
                var sorted = columnOrder.OrderBy(i => i.DisplayIndex);
                foreach (var item in sorted)
                {
                    if (item.ColumnIndex > this.Columns.Count - 1)
                        break;

                    this.Columns[item.ColumnIndex].DisplayIndex = item.DisplayIndex;
                    this.Columns[item.ColumnIndex].Width = item.Width;
                }
            }
		}
		
		private void SaveColumnOrder()
		{
            if (uniqueControlName == null)
                return;

            // On enregistre les propriétés d'ajustement des colonnes
            if (this.AllowUserToOrderColumns || this.AllowUserToResizeColumns)
			{
				List<ColumnOrderItem> columnOrder = new List<ColumnOrderItem>();
				DataGridViewColumnCollection columns = this.Columns;
				
                for (int i = 0; i < columns.Count; i++)
				{
					columnOrder.Add(new ColumnOrderItem
					{
						ColumnIndex = i,
						DisplayIndex = columns[i].DisplayIndex,
						Width = columns[i].Width
					});
				}

                DataGridViewSetting.Default.ColumnOrder[uniqueControlName] = columnOrder;
				DataGridViewSetting.Default.Save();
			}
		}
		
		protected override void OnCreateControl()
		{
			base.OnCreateControl();
			SetColumnOrder();
		}
		
		protected override void Dispose(bool disposing)
		{
			SaveColumnOrder();
			base.Dispose(disposing);
		}
	}

    internal sealed class DataGridViewSetting : ApplicationSettingsBase
    {
        private static DataGridViewSetting _defaultInstace = (DataGridViewSetting)ApplicationSettingsBase.Synchronized(new DataGridViewSetting());
                
        public static DataGridViewSetting Default
        {
            get { return _defaultInstace; }
        }

        // Afin d'identifier chacun des contrôles, on utilise le nom du contrôle comme clef
        [UserScopedSetting]
        [SettingsSerializeAs(SettingsSerializeAs.Binary)]
        [DefaultSettingValue("")]
        public Dictionary<string, List<ColumnOrderItem>> ColumnOrder
        {
            get { return this["ColumnOrder"] as Dictionary<string, List<ColumnOrderItem>>; }
            set { this["ColumnOrder"] = value; }
        }
    }
    
    [Serializable]
    public sealed class ColumnOrderItem
    {
        public int DisplayIndex { get; set; }
        public int Width { get; set; }
        public int ColumnIndex { get; set; }
    }
}
