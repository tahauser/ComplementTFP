namespace CGTSIM
{
    partial class FormExportationDataRoleHarwood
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
            this.btnExport = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(689, 655);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(664, 655);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(634, 655);
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(332, 655);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(272, 655);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(556, 655);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(75, 23);
            this.btnExport.TabIndex = 6;
            this.btnExport.Text = "xls";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Visible = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // FormExportationDataRoleHarwood
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(738, 697);
            this.Controls.Add(this.btnExport);
            this.Name = "FormExportationDataRoleHarwood";
            this.Text = "FormExportationDataRoleHarwood";
            this.Load += new System.EventHandler(this.FormExportationDataRoleHarwood_Load);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnExcel, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.btnPrint, 0);
            this.Controls.SetChildIndex(this.btnExport, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnExport;
    }
}