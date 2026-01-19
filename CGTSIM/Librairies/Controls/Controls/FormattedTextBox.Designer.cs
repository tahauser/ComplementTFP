namespace CustomControl
{
	partial class FormattedTextBox
	{
		/// <summary>
		/// Variable nécessaire au concepteur.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Nettoyage des ressources utilisées.
		/// </summary>
		/// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Code généré par le Concepteur de composants

		/// <summary>
		/// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
		/// le contenu de cette méthode avec l'éditeur de code.
		/// </summary>
		private void InitializeComponent()
		{
            this.SuspendLayout();
            // 
            // FormattedTextBox
            // 
            this.AllowPromptAsInput = false;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Culture = new System.Globalization.CultureInfo("en-CA");
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.HidePromptOnLeave = true;
            this.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.Click += new System.EventHandler(this.FormattedTextBox_Click);
            this.Enter += new System.EventHandler(this.FormattedTextBox_Enter);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormattedTextBox_KeyDown);
            this.ResumeLayout(false);

		}

		#endregion


	}
}
