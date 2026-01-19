using System;
using System.Windows.Forms;

namespace CustomLibrary
{
	partial class FormWait : Form
	{
        public string WaitMessage
        {
            set
            {
                MessageLabel.Text = value;
                Display();
            }
        }

        Form activeForm;
        
        public FormWait(string message)
		{
			InitializeComponent();

			// On cherche le formulaire principal
			foreach (Form form in Application.OpenForms)
				if (form.IsMdiContainer)
				{
					activeForm = form;
					break;
				}

            // Associe un délégué à l'évènement "Tick" de la minuterie
            timer.Tick += new EventHandler(TimerTickEvent);

            // Initialise le texte du "Label"
			MessageLabel.Text = message;

            // On redimensionne la fenêtre
            Display();
		}

        private void Display()
        {
            // Redimensionne la fenêtre par rapport aux dimensions du "Label"
            this.Height = MessageLabel.Height + 25;
            this.Width = MessageLabel.Width + 20;

            // Positionne la fenêtre en haut et à droite du formulaire principal ou de l'écran
            if (activeForm != null)
            {
                this.Left = activeForm.Right - this.Width - 50;
                this.Top = activeForm.Top + 50;
            }
            else
            {
                this.Left = Screen.PrimaryScreen.WorkingArea.Right - this.Width - 50;
                this.Top = Screen.PrimaryScreen.WorkingArea.Top + 50;
            }
        }

        private void TimerTickEvent(object sender, EventArgs e)
		{
			// Ferme le formulaire quand l'évènement est déclenché
			this.Close();
		}

		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);

			// Ferme le formulaire lorsqu'on appuie sur une touche (modal seulement)
			this.Close();
		}

		protected override void OnMouseClick(MouseEventArgs e)
		{
			base.OnMouseClick(e);

			// Ferme le formulaire lorsqu'on clique sur un bouton de la souris (modal seulement)
			this.Close();
		}

		protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
		{
			base.OnPaint(e);

			// Dessine une bordure en 3 dimensions
			ControlPaint.DrawBorder3D(e.Graphics, this.ClientRectangle, Border3DStyle.Raised);
		}

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);

			// Active le formulaire appelant (non-modal seulement)
			if (this.Modal == false && activeForm != null)
				activeForm.Select();
		}
		
	}
}
