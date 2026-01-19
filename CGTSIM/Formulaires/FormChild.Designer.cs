namespace CGTSIM
{
	partial class FormChild
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormChild));
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabSaisie = new System.Windows.Forms.TabPage();
            this.tabListe = new System.Windows.Forms.TabPage();
            this.grdChild = new System.Windows.Forms.DataGridView();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.enhancedErrorProvider = new CustomErrorProvider.EnhancedErrorProvider();
            this.tabControl.SuspendLayout();
            this.tabListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdChild)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enhancedErrorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl.Controls.Add(this.tabSaisie);
            this.tabControl.Controls.Add(this.tabListe);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(535, 312);
            this.tabControl.TabIndex = 0;
            // 
            // tabSaisie
            // 
            this.tabSaisie.BackColor = System.Drawing.SystemColors.Window;
            this.tabSaisie.Location = new System.Drawing.Point(4, 22);
            this.tabSaisie.Name = "tabSaisie";
            this.tabSaisie.Size = new System.Drawing.Size(527, 286);
            this.tabSaisie.TabIndex = 0;
            this.tabSaisie.Text = "Saisie";
            // 
            // tabListe
            // 
            this.tabListe.Controls.Add(this.grdChild);
            this.tabListe.Location = new System.Drawing.Point(4, 22);
            this.tabListe.Name = "tabListe";
            this.tabListe.Size = new System.Drawing.Size(527, 286);
            this.tabListe.TabIndex = 1;
            this.tabListe.Text = "Liste";
            this.tabListe.UseVisualStyleBackColor = true;
            // 
            // grdChild
            // 
            this.grdChild.AllowUserToAddRows = false;
            this.grdChild.AllowUserToDeleteRows = false;
            this.grdChild.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdChild.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdChild.Location = new System.Drawing.Point(5, 5);
            this.grdChild.Name = "grdChild";
            this.grdChild.ReadOnly = true;
            this.grdChild.RowHeadersWidth = 15;
            this.grdChild.Size = new System.Drawing.Size(515, 275);
            this.grdChild.TabIndex = 0;
            this.grdChild.Click += new System.EventHandler(this.grdChild_Click);
            this.grdChild.DoubleClick += new System.EventHandler(this.grdChild_DoubleClick);
            // 
            // enhancedErrorProvider
            // 
            this.enhancedErrorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.enhancedErrorProvider.ContainerControl = this;
            // 
            // FormChild
            // 
            this.ClientSize = new System.Drawing.Size(534, 312);
            this.Controls.Add(this.tabControl);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "FormChild";
            this.tabControl.ResumeLayout(false);
            this.tabListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdChild)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enhancedErrorProvider)).EndInit();
            this.ResumeLayout(false);

		}

		#endregion

		protected System.Windows.Forms.TabPage tabListe;
		protected System.Windows.Forms.DataGridView grdChild;
		protected System.Windows.Forms.TabControl tabControl;
		protected System.Windows.Forms.TabPage tabSaisie;
		protected System.Windows.Forms.ToolTip toolTip;
		protected CustomErrorProvider.EnhancedErrorProvider enhancedErrorProvider;

	}
}