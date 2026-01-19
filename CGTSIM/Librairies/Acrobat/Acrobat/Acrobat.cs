using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Acrobat;

namespace AcrobatTools
{
    /// <summary>
    /// Outils de manipulation de documents PDF construits à partir du SDK.
    /// </summary>
    public class Acrobat
    {
        AcroApp acroApp;

        /// <summary>
        /// Constructeur de la classe.
        /// </summary>
        public Acrobat()
        {
            // On ouvre l'application Acrobat
            acroApp = new AcroAppClass();
            acroApp.Hide();
        }

        /// <summary>
        /// Libère toutes les ressources utilisées.
        /// </summary>
        public void Dispose()
        {
            // On ferme l'application
            if (acroApp != null)
            {
                acroApp.CloseAllDocs();
                acroApp.MenuItemExecute("Quit");
            }
        }

        /// <summary>
        /// Extraction des pages spécifiées.
        /// </summary>
        /// <param name="sourceFile">Nom du fichier source.</param>
        /// <param name="fromPage">Numéro de la première page à extraire.</param>
        /// <param name="toPage">Numéro de la dernière page à extraire.</param>
        /// <param name="targetFile">Nom du fichier final.</param>
        public void ExtractPages(string sourceFile, int fromPage, int toPage, string targetFile)
        {
            // On ouvre le document
            AcroAVDoc avDoc = new AcroAVDocClass();
            avDoc.Open(sourceFile, "");

            // On récupère l'interface à partir de l'objet 'PDDoc'
            AcroPDDoc pdDoc = (AcroPDDoc)avDoc.GetPDDoc();
            Object jsObj = pdDoc.GetJSObject();
            Type type = jsObj.GetType();

            // On extrait les pages
            object[] extractPagesParam = { fromPage, toPage };
            Object newDoc = type.InvokeMember("extractPages", BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance, null, jsObj, extractPagesParam);

            // On sauvegarde le nouveau document
            object[] saveAsParam = { targetFile };
            type.InvokeMember("saveAs", BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance, null, newDoc, saveAsParam);

            // On ferme le document
            pdDoc.Close();
            avDoc.Close(0);
        }

        /// <summary>
        /// Fusion des fichiers contenus dans la liste.
        /// </summary>
        /// <param name="fileList">Liste des fichiers à fusionner.</param>
        /// <param name="newFile">Nom du fichier final.</param>
        /// <param name="deleteFile">Efface les fichiers contenus dans la liste après la fusion.</param>
        public void MergeFiles(List<string> fileList, string newFile, bool deleteFile)
        {
            // On ouvre le document de base
            AcroAVDoc avFirst = new AcroAVDocClass();
            avFirst.Open(fileList[0], "");

            AcroPDDoc pdFirst = (AcroPDDoc)avFirst.GetPDDoc();

            foreach (string file in fileList)
            {
                if (fileList.IndexOf(file) == 0)
                    continue;

                // On ouvre le document à fusionner
                AcroAVDoc avMerge = new AcroAVDocClass();
                avMerge.Open(file, "");

                AcroPDDoc pdMerge = (AcroPDDoc)avMerge.GetPDDoc();

                // On ajoute le document à fusionner à la fin du document de base
                pdFirst.InsertPages(pdFirst.GetNumPages() - 1, pdMerge, 0, pdMerge.GetNumPages(), 1);

                // On ferme le document à fusionner
                pdMerge.Close();
                avMerge.Close(0);

                // On efface le fichier temporaire à fusionner
                if (deleteFile)
                    File.Delete(file);
            }

            // On sauvegarde le nouveau fichier
            pdFirst.Save(1, newFile);

            // On ferme le document de base
            pdFirst.Close();
            avFirst.Close(0);

            // On efface le fichier temporaire de base
            if (deleteFile)
                File.Delete(fileList[0]);
        }

        /// <summary>
        /// Ajout d'un filigrane.
        /// </summary>
        /// <param name="pdfFile">Nom du fichier source.</param>
        /// <param name="markFile">Nom du fichier PDF contenant le filigrane.</param>
        public void AddWatermark(string pdfFile, string markFile)
        {
            AddWatermark(pdfFile, markFile, null);
        }

        /// <summary>
        /// Ajout d'un filigrane et d'un logo.
        /// </summary>
        /// <param name="pdfFile">Nom du fichier source.</param>
        /// <param name="markFile">Nom du fichier PDF contenant le filigrane.</param>
        /// <param name="logoFile">Nom du fichier PDF contenant le logo.</param>
        public void AddWatermark(string pdfFile, string markFile, string logoFile)
        {
            // On ouvre le document
            AcroAVDoc avDoc = new AcroAVDocClass();
            avDoc.Open(pdfFile, "");

            // On récupère l'interface à partir de l'objet 'PDDoc'
            AcroPDDoc pdDoc = (AcroPDDoc)avDoc.GetPDDoc();
            Object jsObj = pdDoc.GetJSObject();
            Type type = jsObj.GetType();

            // On ajoute le logo
            if (logoFile != null)
            {
                object[] addFileWatermarkParam1 = { logoFile, 0, 0, pdDoc.GetNumPages() };
                type.InvokeMember("addWatermarkFromFile", BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance, null, jsObj, addFileWatermarkParam1);
            }

            // On ajoute le filigrane (50% de transparence)
            object[] addFileWatermarkParam2 = { markFile, 0, 0, pdDoc.GetNumPages(), true, true, true, 0, 0, 0, 0, false, 1, false, 0, 0.5 };
            type.InvokeMember("addWatermarkFromFile", BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance, null, jsObj, addFileWatermarkParam2);

            // On sauvegarde le nouveau fichier
            pdDoc.Save(1, pdfFile);

            // On ferme le document
            pdDoc.Close();
            avDoc.Close(0);
        }

    }
}
