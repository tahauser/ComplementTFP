using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace CustomErrorProvider
{
	public class EnhancedErrorProvider : ErrorProvider
	{
		private int _ErrorCount;

		/// <summary>
		/// Permet d'obtenir le nombre d'erreur affiché
		/// </summary>
		public int ErrorCount
		{
			get { return _ErrorCount; }
		}

		new public void Clear()
		{
			// On réinitialise le compteur
			_ErrorCount = 0;

			// On appelle la méthode de base
			base.Clear();
		}

		new public void SetError(Control ctrl, string message)
		{
			// On ajuste le compteur en s'assurant de ne pas recompter les mêmes erreurs
			if (message == "")
			{
				if (GetError(ctrl) != "")
					_ErrorCount--;
			}
			else
			{
				if (GetError(ctrl) == "")
					_ErrorCount++;
			}

			// On appelle la méthode de base
			base.SetError(ctrl, message);
		}

		private void InitializeComponent()
		{
			((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
			// 
			// EnhancedErrorProvider
			// 
			this.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			((System.ComponentModel.ISupportInitialize)(this)).EndInit();
		}

	}
}
