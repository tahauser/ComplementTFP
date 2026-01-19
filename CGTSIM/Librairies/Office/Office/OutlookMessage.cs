using System;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Office.Interop.Outlook;

namespace OfficeTools
{
	public class OutlookMessage
	{
		private bool shutdown = false;
        public enum Importance { High, Low, Normal };

		_Application OutlookApp;

		public OutlookMessage()
		{
			Process[] process = Process.GetProcessesByName("outlook");

			// On vérifie si OUTLOOK est déjà démarré
			if (process.Length == 0)
			{
				Process.Start("outlook.exe");
				shutdown = true;
			}

			OutlookApp = new Microsoft.Office.Interop.Outlook.Application();
		}

		public void Close()
		{
			// On arrête OUTLOOK si on l'a démarré avec le constructeur
			if (shutdown)
			{
				// On attend 5 secondes avant de quitter
				Thread.Sleep(5000);
				OutlookApp.Quit();

				Marshal.FinalReleaseComObject(OutlookApp);
			}
			
			OutlookApp = null;

			MessageBox.Show("Envoi terminé.", System.Windows.Forms.Application.ProductName + " - Outlook", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		public void SendMessage(string emetteur, string destinataire, string sujet, string corps)
		{
            SendMessage(emetteur, destinataire, sujet, corps, Importance.High);
		}

        public void SendMessage(string emetteur, string destinataire, string sujet, string corps, Importance importance)
		{
            _MailItem Courriel = OutlookApp.CreateItem(0);

            Courriel.ReplyRecipients.Add(emetteur);
			Courriel.BodyFormat = OlBodyFormat.olFormatHTML;

            Courriel.Recipients.Add(destinataire);
			Courriel.Subject = sujet;
			Courriel.Body = corps;

            if (importance == Importance.High)
                Courriel.Importance = OlImportance.olImportanceHigh;
            else if (importance == Importance.Low)
                Courriel.Importance = OlImportance.olImportanceLow;
            else
                Courriel.Importance = OlImportance.olImportanceNormal;

            Courriel.Send();

			Courriel = null;
		}

	}
}
