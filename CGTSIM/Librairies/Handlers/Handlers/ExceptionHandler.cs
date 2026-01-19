using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Handlers
{
	public class GrabException
	{
		public static void ShowExceptionMessage(Exception ex, string tempDir)
		{
			int position = ex.StackTrace.IndexOf(":ligne ");

			string errProg = ex.StackTrace.Substring(0, position);
			string errLine = ex.StackTrace.Substring(position + 1);

			errProg = errProg.Substring(errProg.LastIndexOf("dans ") + 5);
			errLine = errLine.Substring(0, errLine.IndexOf("\r\n"));

			string errorMessage = "Message d'erreur :\n" + ex.Message + "\n\nType d'erreur :\n" + ex.GetType() + "\n\nModule et ligne :\n" + errProg + "\n" + errLine;

			// On affiche le message d'erreur à l'écran
			MessageBox.Show(errorMessage, "Exception détectée", MessageBoxButtons.OK, MessageBoxIcon.Stop);

			try
			{
				// On conserve une copie du message d'erreur dans le répertoire temporaire de l'application
				StreamWriter fichier = new StreamWriter(tempDir + "\\Erreur" + DateTime.Now.ToString("yyyyMMddhhmm") + ".log");

				fichier.WriteLine(ex.Message);
				fichier.WriteLine(ex.GetType());
				fichier.WriteLine(ex.StackTrace);

				fichier.Close();
			}

			catch
			{
				// On ne fait rien
			}

		}
	}
}
