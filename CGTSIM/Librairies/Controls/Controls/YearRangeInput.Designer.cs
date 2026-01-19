namespace CustomControl
{
	partial class YearRangeInput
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
			this.components = new System.ComponentModel.Container();
			this.StartingYear = new System.Windows.Forms.MaskedTextBox();
			this.EndingYear = new System.Windows.Forms.Label();
			this.toolTip = new System.Windows.Forms.ToolTip(this.components);
			this.SuspendLayout();
			// 
			// StartingYear
			// 
			this.StartingYear.BackColor = System.Drawing.SystemColors.Control;
			this.StartingYear.Culture = new System.Globalization.CultureInfo("en-CA");
			this.StartingYear.ForeColor = System.Drawing.SystemColors.ControlText;
			this.StartingYear.HidePromptOnLeave = true;
			this.StartingYear.Location = new System.Drawing.Point(0, 0);
			this.StartingYear.Mask = "0000";
			this.StartingYear.Name = "StartingYear";
			this.StartingYear.Size = new System.Drawing.Size(35, 20);
			this.StartingYear.TabIndex = 0;
			this.StartingYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.StartingYear.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
			this.StartingYear.TextChanged += new System.EventHandler(this.StartingYear_TextChanged);
			this.StartingYear.Enter += new System.EventHandler(this.StartingYear_Enter);
			this.StartingYear.KeyDown += new System.Windows.Forms.KeyEventHandler(this.StartingYear_KeyDown);
			// 
			// EndingYear
			// 
			this.EndingYear.AutoSize = true;
			this.EndingYear.Location = new System.Drawing.Point(35, 3);
			this.EndingYear.Name = "EndingYear";
			this.EndingYear.Size = new System.Drawing.Size(37, 13);
			this.EndingYear.TabIndex = 1;
			this.EndingYear.Text = "- 0000";
			// 
			// YearRangeInput
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.StartingYear);
			this.Controls.Add(this.EndingYear);
			this.Name = "YearRangeInput";
			this.Size = new System.Drawing.Size(70, 20);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label EndingYear;
		private System.Windows.Forms.ToolTip toolTip;
		public System.Windows.Forms.MaskedTextBox StartingYear;
	}
}
