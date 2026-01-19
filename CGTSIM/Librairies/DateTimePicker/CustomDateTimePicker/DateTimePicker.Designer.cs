namespace CustomDateTimePicker
{
	partial class DateTimePicker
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
			this.txtDate = new System.Windows.Forms.MaskedTextBox();
			this.btnCalendar = new System.Windows.Forms.Button();
			this.toolTip = new System.Windows.Forms.ToolTip(this.components);
			this.SuspendLayout();
			// 
			// txtDate
			// 
			this.txtDate.HidePromptOnLeave = true;
			this.txtDate.Location = new System.Drawing.Point(0, 0);
			this.txtDate.Name = "txtDate";
			this.txtDate.Size = new System.Drawing.Size(115, 20);
			this.txtDate.TabIndex = 0;
			this.txtDate.Click += new System.EventHandler(this.txtDate_Click);
			// 
			// btnCalendar
			// 
			this.btnCalendar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.btnCalendar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnCalendar.Image = global::CustomDateTimePicker.Properties.Resources.calendar;
			this.btnCalendar.Location = new System.Drawing.Point(115, 0);
			this.btnCalendar.Name = "btnCalendar";
			this.btnCalendar.Size = new System.Drawing.Size(20, 20);
			this.btnCalendar.TabIndex = 1;
			this.btnCalendar.TabStop = false;
			this.btnCalendar.UseVisualStyleBackColor = true;
			// 
			// DateTimePicker
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.btnCalendar);
			this.Controls.Add(this.txtDate);
			this.Name = "DateTimePicker";
			this.Size = new System.Drawing.Size(135, 20);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

        /// <summary>
        /// Bouton permettant d'afficher le calendrier
        /// </summary>
        protected System.Windows.Forms.Button btnCalendar;

        private System.Windows.Forms.MaskedTextBox txtDate;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
