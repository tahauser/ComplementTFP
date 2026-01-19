using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CGTSIM
{
    public partial class FormEditText : Form
    {
        public string Texte { get; set; }

        public FormEditText(string titre, string initial)
        {
            InitializeComponent();

            Text = titre;
            txtEdit.Text = initial;
        }

        private void txtEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.A)
            {
                if (sender != null)
                    ((TextBox)sender).SelectAll();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Texte = txtEdit.Text;

            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
