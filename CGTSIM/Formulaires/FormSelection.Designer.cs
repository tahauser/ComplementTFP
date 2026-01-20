namespace CGTSIM
{
    partial class FormSelection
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
            this.rdbSecteur2 = new System.Windows.Forms.RadioButton();
            this.rdbSecteur1 = new System.Windows.Forms.RadioButton();
            this.dtpDate = new CustomDateTimePicker.DateTimePicker();
            this.lblMajoration = new System.Windows.Forms.Label();
            this.lblReference = new System.Windows.Forms.Label();
            this.ntbMajoration = new CustomControl.NumericTextBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblGroupe = new System.Windows.Forms.Label();
            this.ntbGroupe = new CustomControl.NumericTextBox();
            this.lblEcheance = new System.Windows.Forms.Label();
            this.dtpEcheance = new CustomDateTimePicker.DateTimePicker();
            this.lblSolde = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ntbSolde = new CustomControl.NumericTextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblAnnee = new System.Windows.Forms.Label();
            this.ntbAnnee = new CustomControl.NumericTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cboModule = new System.Windows.Forms.ComboBox();
            this.groupBox5a = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.groupBox0 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox1a = new System.Windows.Forms.GroupBox();
            this.lblFin = new System.Windows.Forms.Label();
            this.dtpFin = new CustomDateTimePicker.DateTimePicker();
            this.lblDebut = new System.Windows.Forms.Label();
            this.dtpDebut = new CustomDateTimePicker.DateTimePicker();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.lblImposition = new System.Windows.Forms.Label();
            this.dtpImposition = new CustomDateTimePicker.DateTimePicker();
            this.lblLotDeb = new System.Windows.Forms.Label();
            this.ntbAmount = new CustomControl.NumericTextBox();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.ftbCategorie = new CustomControl.FormattedTextBox();
            this.lblCategorie = new System.Windows.Forms.Label();
            this.lblSource = new System.Windows.Forms.Label();
            this.gfcSource = new CustomControl.GetFileControl();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblLotFin = new System.Windows.Forms.Label();
            this.ntbLot = new CustomControl.NumericTextBox();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox5a.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox0.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox1a.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(140, 684);
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(220, 684);
            // 
            // rdbSecteur2
            // 
            this.rdbSecteur2.AutoSize = true;
            this.rdbSecteur2.Location = new System.Drawing.Point(15, 40);
            this.rdbSecteur2.Name = "rdbSecteur2";
            this.rdbSecteur2.Size = new System.Drawing.Size(68, 17);
            this.rdbSecteur2.TabIndex = 1;
            this.rdbSecteur2.Text = "Harwood";
            this.rdbSecteur2.UseVisualStyleBackColor = true;
            // 
            // rdbSecteur1
            // 
            this.rdbSecteur1.AutoSize = true;
            this.rdbSecteur1.Checked = true;
            this.rdbSecteur1.Location = new System.Drawing.Point(15, 20);
            this.rdbSecteur1.Name = "rdbSecteur1";
            this.rdbSecteur1.Size = new System.Drawing.Size(66, 17);
            this.rdbSecteur1.TabIndex = 0;
            this.rdbSecteur1.TabStop = true;
            this.rdbSecteur1.Text = "Montréal";
            this.rdbSecteur1.UseVisualStyleBackColor = true;
            // 
            // dtpDate
            // 
            this.dtpDate.BackColor = System.Drawing.SystemColors.Control;
            this.dtpDate.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpDate.Location = new System.Drawing.Point(15, 35);
            this.dtpDate.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpDate.MinDate = new System.DateTime(((long)(0)));
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(85, 20);
            this.dtpDate.TabIndex = 1;
            this.dtpDate.Value = new System.DateTime(((long)(0)));
            // 
            // lblMajoration
            // 
            this.lblMajoration.AutoSize = true;
            this.lblMajoration.Location = new System.Drawing.Point(135, 20);
            this.lblMajoration.Name = "lblMajoration";
            this.lblMajoration.Size = new System.Drawing.Size(56, 13);
            this.lblMajoration.TabIndex = 2;
            this.lblMajoration.Text = "Majoration";
            // 
            // lblReference
            // 
            this.lblReference.AutoSize = true;
            this.lblReference.Location = new System.Drawing.Point(15, 20);
            this.lblReference.Name = "lblReference";
            this.lblReference.Size = new System.Drawing.Size(30, 13);
            this.lblReference.TabIndex = 0;
            this.lblReference.Text = "Date";
            // 
            // ntbMajoration
            // 
            this.ntbMajoration.BackColor = System.Drawing.SystemColors.Control;
            this.ntbMajoration.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbMajoration.Location = new System.Drawing.Point(135, 35);
            this.ntbMajoration.Mask = "0.0000";
            this.ntbMajoration.MaxLength = 6;
            this.ntbMajoration.MinValue = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.ntbMajoration.Name = "ntbMajoration";
            this.ntbMajoration.Size = new System.Drawing.Size(50, 20);
            this.ntbMajoration.TabIndex = 3;
            this.ntbMajoration.Text = "1,0000";
            this.ntbMajoration.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.ntbMajoration.UseGroupSeparator = false;
            this.ntbMajoration.Value = new decimal(new int[] {
            10000,
            0,
            0,
            262144});
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(70, 38);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(77, 13);
            this.lblMessage.TabIndex = 3;
            this.lblMessage.Text = "(inclusivement)";
            // 
            // lblGroupe
            // 
            this.lblGroupe.AutoSize = true;
            this.lblGroupe.Location = new System.Drawing.Point(15, 20);
            this.lblGroupe.Name = "lblGroupe";
            this.lblGroupe.Size = new System.Drawing.Size(42, 13);
            this.lblGroupe.TabIndex = 0;
            this.lblGroupe.Text = "Groupe";
            // 
            // ntbGroupe
            // 
            this.ntbGroupe.BackColor = System.Drawing.SystemColors.Control;
            this.ntbGroupe.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbGroupe.Location = new System.Drawing.Point(15, 35);
            this.ntbGroupe.Mask = "####0";
            this.ntbGroupe.MaxLength = 6;
            this.ntbGroupe.MinValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbGroupe.Name = "ntbGroupe";
            this.ntbGroupe.Size = new System.Drawing.Size(50, 20);
            this.ntbGroupe.TabIndex = 1;
            this.ntbGroupe.Text = "0";
            this.ntbGroupe.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.ntbGroupe.UseGroupSeparator = false;
            this.ntbGroupe.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblEcheance
            // 
            this.lblEcheance.AutoSize = true;
            this.lblEcheance.Location = new System.Drawing.Point(95, 20);
            this.lblEcheance.Name = "lblEcheance";
            this.lblEcheance.Size = new System.Drawing.Size(56, 13);
            this.lblEcheance.TabIndex = 2;
            this.lblEcheance.Text = "Écheance";
            // 
            // dtpEcheance
            // 
            this.dtpEcheance.BackColor = System.Drawing.SystemColors.Control;
            this.dtpEcheance.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpEcheance.Location = new System.Drawing.Point(95, 35);
            this.dtpEcheance.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpEcheance.MinDate = new System.DateTime(((long)(0)));
            this.dtpEcheance.Name = "dtpEcheance";
            this.dtpEcheance.Size = new System.Drawing.Size(85, 20);
            this.dtpEcheance.TabIndex = 3;
            this.dtpEcheance.Value = new System.DateTime(((long)(0)));
            // 
            // lblSolde
            // 
            this.lblSolde.AutoSize = true;
            this.lblSolde.Location = new System.Drawing.Point(15, 20);
            this.lblSolde.Name = "lblSolde";
            this.lblSolde.Size = new System.Drawing.Size(34, 13);
            this.lblSolde.TabIndex = 0;
            this.lblSolde.Text = "Solde";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblEcheance);
            this.groupBox2.Controls.Add(this.dtpEcheance);
            this.groupBox2.Controls.Add(this.lblSolde);
            this.groupBox2.Controls.Add(this.ntbSolde);
            this.groupBox2.Location = new System.Drawing.Point(5, 160);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(420, 75);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Solde supérieur à";
            this.groupBox2.Visible = false;
            // 
            // ntbSolde
            // 
            this.ntbSolde.BackColor = System.Drawing.SystemColors.Control;
            this.ntbSolde.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbSolde.Location = new System.Drawing.Point(15, 35);
            this.ntbSolde.MaxLength = 6;
            this.ntbSolde.MinValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbSolde.Name = "ntbSolde";
            this.ntbSolde.Size = new System.Drawing.Size(50, 20);
            this.ntbSolde.TabIndex = 1;
            this.ntbSolde.Text = "0,00";
            this.ntbSolde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.ntbSolde.UseGroupSeparator = false;
            this.ntbSolde.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(70, 38);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(65, 13);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "9999/99/99";
            // 
            // lblAnnee
            // 
            this.lblAnnee.AutoSize = true;
            this.lblAnnee.Location = new System.Drawing.Point(15, 20);
            this.lblAnnee.Name = "lblAnnee";
            this.lblAnnee.Size = new System.Drawing.Size(38, 13);
            this.lblAnnee.TabIndex = 0;
            this.lblAnnee.Text = "Année";
            // 
            // ntbAnnee
            // 
            this.ntbAnnee.BackColor = System.Drawing.SystemColors.Control;
            this.ntbAnnee.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbAnnee.Location = new System.Drawing.Point(15, 35);
            this.ntbAnnee.Mask = "0000";
            this.ntbAnnee.MaxLength = 4;
            this.ntbAnnee.MinValue = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            this.ntbAnnee.Name = "ntbAnnee";
            this.ntbAnnee.Size = new System.Drawing.Size(50, 20);
            this.ntbAnnee.TabIndex = 1;
            this.ntbAnnee.Text = "0";
            this.ntbAnnee.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.ntbAnnee.UseGroupSeparator = false;
            this.ntbAnnee.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbAnnee.Validated += new System.EventHandler(this.ntbAnnee_Validated);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblDate);
            this.groupBox1.Controls.Add(this.lblAnnee);
            this.groupBox1.Controls.Add(this.ntbAnnee);
            this.groupBox1.Location = new System.Drawing.Point(5, 75);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(150, 75);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Date de facturation";
            this.groupBox1.Visible = false;
            // 
            // cboModule
            // 
            this.cboModule.BackColor = System.Drawing.SystemColors.Control;
            this.cboModule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModule.Location = new System.Drawing.Point(10, 25);
            this.cboModule.Name = "cboModule";
            this.cboModule.Size = new System.Drawing.Size(392, 21);
            this.cboModule.TabIndex = 0;
            this.cboModule.SelectionChangeCommitted += new System.EventHandler(this.cboModule_SelectionChangeCommitted);
            // 
            // groupBox5a
            // 
            this.groupBox5a.Controls.Add(this.rdbSecteur2);
            this.groupBox5a.Controls.Add(this.rdbSecteur1);
            this.groupBox5a.Location = new System.Drawing.Point(245, 415);
            this.groupBox5a.Name = "groupBox5a";
            this.groupBox5a.Size = new System.Drawing.Size(180, 75);
            this.groupBox5a.TabIndex = 9;
            this.groupBox5a.TabStop = false;
            this.groupBox5a.Text = "Secteur";
            this.groupBox5a.Visible = false;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.dtpDate);
            this.groupBox5.Controls.Add(this.lblMajoration);
            this.groupBox5.Controls.Add(this.lblReference);
            this.groupBox5.Controls.Add(this.ntbMajoration);
            this.groupBox5.Location = new System.Drawing.Point(5, 415);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(230, 75);
            this.groupBox5.TabIndex = 8;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Date de référence";
            this.groupBox5.Visible = false;
            // 
            // groupBox0
            // 
            this.groupBox0.Controls.Add(this.cboModule);
            this.groupBox0.Location = new System.Drawing.Point(5, 5);
            this.groupBox0.Name = "groupBox0";
            this.groupBox0.Size = new System.Drawing.Size(420, 65);
            this.groupBox0.TabIndex = 2;
            this.groupBox0.TabStop = false;
            this.groupBox0.Text = "Module";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblMessage);
            this.groupBox3.Controls.Add(this.lblGroupe);
            this.groupBox3.Controls.Add(this.ntbGroupe);
            this.groupBox3.Location = new System.Drawing.Point(5, 245);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(420, 75);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Groupe à exclure";
            this.groupBox3.Visible = false;
            // 
            // groupBox1a
            // 
            this.groupBox1a.Controls.Add(this.lblFin);
            this.groupBox1a.Controls.Add(this.dtpFin);
            this.groupBox1a.Controls.Add(this.lblDebut);
            this.groupBox1a.Controls.Add(this.dtpDebut);
            this.groupBox1a.Location = new System.Drawing.Point(165, 75);
            this.groupBox1a.Name = "groupBox1a";
            this.groupBox1a.Size = new System.Drawing.Size(260, 75);
            this.groupBox1a.TabIndex = 4;
            this.groupBox1a.TabStop = false;
            this.groupBox1a.Text = "Comptabilisation";
            this.groupBox1a.Visible = false;
            // 
            // lblFin
            // 
            this.lblFin.AutoSize = true;
            this.lblFin.Location = new System.Drawing.Point(127, 20);
            this.lblFin.Name = "lblFin";
            this.lblFin.Size = new System.Drawing.Size(59, 13);
            this.lblFin.TabIndex = 2;
            this.lblFin.Text = "Date de fin";
            // 
            // dtpFin
            // 
            this.dtpFin.BackColor = System.Drawing.SystemColors.Control;
            this.dtpFin.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpFin.Location = new System.Drawing.Point(130, 35);
            this.dtpFin.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpFin.MinDate = new System.DateTime(((long)(0)));
            this.dtpFin.Name = "dtpFin";
            this.dtpFin.Size = new System.Drawing.Size(85, 20);
            this.dtpFin.TabIndex = 3;
            this.dtpFin.Value = new System.DateTime(((long)(0)));
            // 
            // lblDebut
            // 
            this.lblDebut.AutoSize = true;
            this.lblDebut.Location = new System.Drawing.Point(15, 20);
            this.lblDebut.Name = "lblDebut";
            this.lblDebut.Size = new System.Drawing.Size(75, 13);
            this.lblDebut.TabIndex = 0;
            this.lblDebut.Text = "Date de début";
            // 
            // dtpDebut
            // 
            this.dtpDebut.BackColor = System.Drawing.SystemColors.Control;
            this.dtpDebut.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpDebut.Location = new System.Drawing.Point(15, 35);
            this.dtpDebut.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpDebut.MinDate = new System.DateTime(((long)(0)));
            this.dtpDebut.Name = "dtpDebut";
            this.dtpDebut.Size = new System.Drawing.Size(85, 20);
            this.dtpDebut.TabIndex = 1;
            this.dtpDebut.Value = new System.DateTime(((long)(0)));
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.lblLotFin);
            this.groupBox6.Controls.Add(this.ntbLot);
            this.groupBox6.Controls.Add(this.lblImposition);
            this.groupBox6.Controls.Add(this.dtpImposition);
            this.groupBox6.Controls.Add(this.lblLotDeb);
            this.groupBox6.Controls.Add(this.ntbAmount);
            this.groupBox6.Location = new System.Drawing.Point(5, 500);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(420, 75);
            this.groupBox6.TabIndex = 10;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Lot de facturation";
            this.groupBox6.Visible = false;
            // 
            // lblImposition
            // 
            this.lblImposition.AutoSize = true;
            this.lblImposition.Location = new System.Drawing.Point(100, 20);
            this.lblImposition.Name = "lblImposition";
            this.lblImposition.Size = new System.Drawing.Size(78, 13);
            this.lblImposition.TabIndex = 2;
            this.lblImposition.Text = "Fin d\'imposition";
            // 
            // dtpImposition
            // 
            this.dtpImposition.BackColor = System.Drawing.SystemColors.Control;
            this.dtpImposition.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpImposition.Location = new System.Drawing.Point(100, 35);
            this.dtpImposition.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpImposition.MinDate = new System.DateTime(((long)(0)));
            this.dtpImposition.Name = "dtpImposition";
            this.dtpImposition.Size = new System.Drawing.Size(85, 20);
            this.dtpImposition.TabIndex = 3;
            this.dtpImposition.Value = new System.DateTime(((long)(0)));
            // 
            // lblLotDeb
            // 
            this.lblLotDeb.AutoSize = true;
            this.lblLotDeb.Location = new System.Drawing.Point(15, 20);
            this.lblLotDeb.Name = "lblLotDeb";
            this.lblLotDeb.Size = new System.Drawing.Size(25, 13);
            this.lblLotDeb.TabIndex = 0;
            this.lblLotDeb.Text = "Lot ";
            // 
            // ntbAmount
            // 
            this.ntbAmount.BackColor = System.Drawing.SystemColors.Control;
            this.ntbAmount.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbAmount.Location = new System.Drawing.Point(15, 35);
            this.ntbAmount.Mask = "#####0";
            this.ntbAmount.MaxLength = 6;
            this.ntbAmount.MinValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbAmount.Name = "ntbAmount";
            this.ntbAmount.Size = new System.Drawing.Size(50, 20);
            this.ntbAmount.TabIndex = 1;
            this.ntbAmount.Text = "0";
            this.ntbAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.ntbAmount.UseGroupSeparator = false;
            this.ntbAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.ftbCategorie);
            this.groupBox7.Controls.Add(this.lblCategorie);
            this.groupBox7.Location = new System.Drawing.Point(5, 590);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(420, 75);
            this.groupBox7.TabIndex = 11;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Catégorie de bâtiment";
            this.groupBox7.Visible = false;
            // 
            // ftbCategorie
            // 
            this.ftbCategorie.AllowPromptAsInput = false;
            this.ftbCategorie.BackColor = System.Drawing.SystemColors.Control;
            this.ftbCategorie.CharacterCasing = CustomControl.FormattedTextBox.CasingType.Upper;
            this.ftbCategorie.Culture = new System.Globalization.CultureInfo("en-CA");
            this.ftbCategorie.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ftbCategorie.HidePromptOnLeave = true;
            this.ftbCategorie.Location = new System.Drawing.Point(15, 35);
            this.ftbCategorie.Mask = "Aa";
            this.ftbCategorie.Name = "ftbCategorie";
            this.ftbCategorie.Size = new System.Drawing.Size(50, 20);
            this.ftbCategorie.TabIndex = 1;
            this.ftbCategorie.Text = "1A";
            this.ftbCategorie.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            // 
            // lblCategorie
            // 
            this.lblCategorie.AutoSize = true;
            this.lblCategorie.Location = new System.Drawing.Point(15, 20);
            this.lblCategorie.Name = "lblCategorie";
            this.lblCategorie.Size = new System.Drawing.Size(52, 13);
            this.lblCategorie.TabIndex = 0;
            this.lblCategorie.Text = "Catégorie";
            // 
            // lblSource
            // 
            this.lblSource.AutoSize = true;
            this.lblSource.Location = new System.Drawing.Point(15, 20);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(64, 13);
            this.lblSource.TabIndex = 0;
            this.lblSource.Text = "Fichier texte";
            // 
            // gfcSource
            // 
            this.gfcSource.Filter = null;
            this.gfcSource.Location = new System.Drawing.Point(15, 35);
            this.gfcSource.Name = "gfcSource";
            this.gfcSource.Size = new System.Drawing.Size(387, 22);
            this.gfcSource.TabIndex = 1;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.gfcSource);
            this.groupBox4.Controls.Add(this.lblSource);
            this.groupBox4.Location = new System.Drawing.Point(5, 330);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(420, 75);
            this.groupBox4.TabIndex = 7;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Autres propriétés";
            this.groupBox4.Visible = false;
            // 
            // lblLotFin
            // 
            this.lblLotFin.AutoSize = true;
            this.lblLotFin.Location = new System.Drawing.Point(200, 20);
            this.lblLotFin.Name = "lblLotFin";
            this.lblLotFin.Size = new System.Drawing.Size(36, 13);
            this.lblLotFin.TabIndex = 4;
            this.lblLotFin.Text = "Lot fin";
            this.lblLotFin.Visible = false;
            // 
            // ntbLot
            // 
            this.ntbLot.BackColor = System.Drawing.SystemColors.Control;
            this.ntbLot.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbLot.Location = new System.Drawing.Point(200, 35);
            this.ntbLot.Mask = "#####0";
            this.ntbLot.MaxLength = 6;
            this.ntbLot.MinValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbLot.Name = "ntbLot";
            this.ntbLot.Size = new System.Drawing.Size(50, 20);
            this.ntbLot.TabIndex = 5;
            this.ntbLot.Text = "0";
            this.ntbLot.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.ntbLot.UseGroupSeparator = false;
            this.ntbLot.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbLot.Visible = false;
            // 
            // FormSelection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 721);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox1a);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox5a);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox0);
            this.Controls.Add(this.groupBox3);
            this.Name = "FormSelection";
            this.Text = "FormSelection";
            this.Controls.SetChildIndex(this.groupBox3, 0);
            this.Controls.SetChildIndex(this.groupBox0, 0);
            this.Controls.SetChildIndex(this.groupBox4, 0);
            this.Controls.SetChildIndex(this.groupBox5, 0);
            this.Controls.SetChildIndex(this.groupBox5a, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.Controls.SetChildIndex(this.groupBox1a, 0);
            this.Controls.SetChildIndex(this.groupBox6, 0);
            this.Controls.SetChildIndex(this.groupBox7, 0);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox5a.ResumeLayout(false);
            this.groupBox5a.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox0.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox1a.ResumeLayout(false);
            this.groupBox1a.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RadioButton rdbSecteur2;
        private System.Windows.Forms.RadioButton rdbSecteur1;
        private CustomDateTimePicker.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblMajoration;
        private System.Windows.Forms.Label lblReference;
        private CustomControl.NumericTextBox ntbMajoration;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblGroupe;
        private CustomControl.NumericTextBox ntbGroupe;
        private System.Windows.Forms.Label lblEcheance;
        private CustomDateTimePicker.DateTimePicker dtpEcheance;
        private System.Windows.Forms.Label lblSolde;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomControl.NumericTextBox ntbSolde;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblAnnee;
        private CustomControl.NumericTextBox ntbAnnee;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cboModule;
        private System.Windows.Forms.GroupBox groupBox5a;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.GroupBox groupBox0;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox1a;
        private System.Windows.Forms.Label lblFin;
        private CustomDateTimePicker.DateTimePicker dtpFin;
        private System.Windows.Forms.Label lblDebut;
        private CustomDateTimePicker.DateTimePicker dtpDebut;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Label lblLotDeb;
        private CustomControl.NumericTextBox ntbAmount;
        private System.Windows.Forms.Label lblImposition;
        private CustomDateTimePicker.DateTimePicker dtpImposition;
        private System.Windows.Forms.GroupBox groupBox7;
        private CustomControl.FormattedTextBox ftbCategorie;
        private System.Windows.Forms.Label lblCategorie;
        private System.Windows.Forms.Label lblSource;
        private CustomControl.GetFileControl gfcSource;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lblLotFin;
        private CustomControl.NumericTextBox ntbLot;
    }
}