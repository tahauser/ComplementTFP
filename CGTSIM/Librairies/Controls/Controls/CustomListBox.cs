using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace CustomControl
{
	public partial class CustomListBox : ListBox
    {
        public CustomListBox()
        {
            BackColor = SystemColors.Control;
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            FormattingEnabled = false;
            SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;

            KeyDown += new System.Windows.Forms.KeyEventHandler(CustomListBox_KeyDown);
        }

        private void CustomListBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.A)
            {
                SelectionMode currentMode = ((ListBox)sender).SelectionMode;

                if (currentMode == SelectionMode.MultiSimple || currentMode == SelectionMode.MultiExtended)
                {
                    // On doit changer le "SelectionMode" en mode "MultiSimple" pour que ça fonctionne
                    ((ListBox)sender).SelectionMode = SelectionMode.MultiSimple;

                    for (int x = 0; x < ((ListBox)sender).Items.Count; x++)
                        ((ListBox)sender).SetSelected(x, true);

                    // On replace le "SelectionMode" à sa valeur originale
                    ((ListBox)sender).SelectionMode = currentMode;

                    // On repositionne le curseur sur le premier élément
                    ((ListBox)sender).TopIndex = 0;

                    e.Handled = true;
                }
            }
        }
    }
}
