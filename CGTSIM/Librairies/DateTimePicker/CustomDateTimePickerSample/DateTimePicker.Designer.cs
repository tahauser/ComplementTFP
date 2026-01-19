namespace CustomDatePickerSample
{
	partial class DateTimePicker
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
			this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
			this.dateTimePicker1 = new CustomDateTimePicker.DateTimePicker();
			this.SuspendLayout();
			// 
			// dateTimePicker2
			// 
			this.dateTimePicker2.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dateTimePicker2.Location = new System.Drawing.Point(20, 50);
			this.dateTimePicker2.Name = "dateTimePicker2";
			this.dateTimePicker2.Size = new System.Drawing.Size(140, 20);
			this.dateTimePicker2.TabIndex = 1;
			// 
			// dateTimePicker1
			// 
			this.dateTimePicker1.DisplaySeconds = true;
			this.dateTimePicker1.Location = new System.Drawing.Point(20, 20);
			this.dateTimePicker1.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
			this.dateTimePicker1.MinDate = new System.DateTime(((long)(0)));
			this.dateTimePicker1.Name = "dateTimePicker1";
			this.dateTimePicker1.Size = new System.Drawing.Size(130, 20);
			this.dateTimePicker1.TabIndex = 0;
			this.dateTimePicker1.Value = new System.DateTime(2015, 11, 2, 0, 0, 0, 0);
			// 
			// DateTimePicker
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(299, 127);
			this.Controls.Add(this.dateTimePicker1);
			this.Controls.Add(this.dateTimePicker2);
			this.Name = "DateTimePicker";
			this.Text = "DateTimePicker Sample";
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.DateTimePicker dateTimePicker2;
		private CustomDateTimePicker.DateTimePicker dateTimePicker1;
	}
}