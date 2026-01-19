using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace CustomDateTimePicker
{
	/// <summary>
	/// Classe personnalisée pour l'affichage du calendrier
	/// </summary>
	public class PopupWindow : System.Windows.Forms.ToolStripDropDown
    {
        private System.Windows.Forms.Control _content;
        private System.Windows.Forms.ToolStripControlHost _host;

        /// <summary>
        /// Constructeur de la classe
        /// </summary>
        /// <param name="content"></param>
		public PopupWindow(System.Windows.Forms.Control content)
        {
            this.AutoSize = true;
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;

            this._content = content;
            this._host = new System.Windows.Forms.ToolStripControlHost(content);

            this.Padding = Padding.Empty;
            this.Margin = Padding.Empty;

            this.Size = content.Size;
            content.Location = new Point(0, 0);

            this.Items.Add(this._host);
        }

		/// <summary>
		/// Ajuste les dimensions de la fenêtre selon le contenu
		/// </summary>
		public void ResizeToFit()
        {
            this.Size = _content.Size;
        }

    }
}
