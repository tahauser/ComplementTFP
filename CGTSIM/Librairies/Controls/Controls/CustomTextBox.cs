using System;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace CustomControl
{
	public partial class CustomTextBox : TextBox
	{
		// Indique si le contrôle est déjà sélectionné
		private bool controlSelected;

		public CustomTextBox()
		{
			InitializeComponent();

			this.BackColor = System.Drawing.SystemColors.Control;
		}

		protected override void OnMouseClick(MouseEventArgs e)
		{
			// On sélectionne tout le contrôle la première fois qu'on clique dessus
			if (!controlSelected)
			{
				controlSelected = true;
				this.SelectAll();
			}

			base.OnMouseClick(e);
		}

		protected override void OnEnter(EventArgs e)
		{
			// On réinitialise la valeur du contrôle courant
			controlSelected = false;

			base.OnEnter(e);
		}

	}
}
