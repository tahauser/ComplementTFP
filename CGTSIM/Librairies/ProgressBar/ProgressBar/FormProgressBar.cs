using System;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ProgressBar
{
	public partial class FormProgressBar : Form
	{
		private bool _Cancelled = false;

		[Description("Indique si l'utilisateur a appuyé sur le bouton 'Annuler'")]
		[Category("Custom")]
		[DefaultValue(false)]
		public bool Cancelled
		{
			get { return _Cancelled; }
			set { _Cancelled = value; }
		}

		int pourcent, compteur = 1;

		public FormProgressBar(string titre, bool allowCancel, int maximum)
		{
			InitializeComponent();

			if (!allowCancel)
			{
				btnCancel.Enabled = false;
				Height = 125;
			}

            progressBar.Maximum = maximum;
            progressBar.Value = 0;
            progressBar.Step = 1;
            
            lblTitre.Text = titre;
			lblStatut.Text = "0/" + maximum.ToString();

			Show();
			Refresh();
		}

        public void ChangeTitle(string titre)
        {
            lblTitre.Text = titre;
            lblTitre.Refresh();
        }

        public void UpdateProgressBar()
		{
			if (btnCancel.Enabled && compteur % 10 == 0)
				Application.DoEvents();

			compteur++;

			progressBar.PerformStep();

			Thread.Sleep(100);

			pourcent = Convert.ToInt32((decimal)progressBar.Value / (decimal)progressBar.Maximum * 100);

            lblStatut.Text = string.Format("{0}/{1} ({2}%)", progressBar.Value, progressBar.Maximum, pourcent);
            lblStatut.Refresh();
        }

		protected override void OnClosing(CancelEventArgs e)
		{
            progressBar.PerformStep();
			Thread.Sleep(100);

            if (pourcent < progressBar.Maximum)
                Cancelled = true;

			base.OnClosing(e);
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			DialogResult dr = MessageBox.Show("Voulez-vous arrêter le traitement?", Application.ProductName + " - Progression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (dr == DialogResult.Yes)
				Cancelled = true;
		}

	}
}
