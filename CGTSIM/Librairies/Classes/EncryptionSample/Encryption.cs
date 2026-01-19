using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using CipherEncrypting;

namespace EncryptionSample
{
	public partial class Encryption : Form
	{
		public Encryption()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (radioButton1.Checked)
				textBox3.Text = StringCipher.Encrypt(textBox1.Text, textBox2.Text);
			else
				textBox3.Text = StringCipher.Decrypt(textBox1.Text, textBox2.Text);
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Clipboard.Clear();
			Clipboard.SetText(textBox3.Text);
		}
	}
}
