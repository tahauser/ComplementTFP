using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.IO;
using System.Web.UI;
using System.Windows.Forms;

namespace HtmlTools
{
    public class HtmlReport
    {
        private const string imageFile = @"file:///\\hautbois\public\Logos_etiquettes_configurations\Identite_corporative/CGTSIM_logo_couleur.jpg";

        private string _HtmlTitle, _OutputFile;
        private int _ColumnCount = 0;
        bool NoColumn = false;

        public enum TextAlignment { Center, Left, Right };

        // On identifie le navigateur
        WebBrowser web = new WebBrowser();

        /// <summary>
        /// Nom interne du document HTML.
        /// </summary>
        [Description("Titre du document HTML")]
        [Category("Custom")]
        [DefaultValue(null)]
        public string HtmlTitle
        {
            get
            {
                return _HtmlTitle;
            }
            set
            {
                _HtmlTitle = value;
            }
        }

        /// <summary>
        /// Nom du fichier HTML pour enregistrer document.
        /// </summary>
        [Description("Nom du fichier HTML")]
        [Category("Custom")]
        [DefaultValue(null)]
        public string OutputFile
        {
            get
            {
                return _OutputFile;
            }
            set
            {
                _OutputFile = value;
            }
        }

        /// <summary>
        /// Nombre de colonne de la section table.
        /// </summary>
        [Description("Nombre de colonne de la section table")]
        [Category("Custom")]
        [DefaultValue(2)]
        public int ColumnCount
        {
            get
            {
                return _ColumnCount;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException();

                _ColumnCount = value;
            }
        }

        StringWriter stringWriter = new StringWriter();
        HtmlTextWriter writer;

        private int compteur = 0;

        /// <summary>
        /// Constructeur de la classe.
        /// </summary>
        public HtmlReport()
        {
            writer = new HtmlTextWriter(stringWriter);
        }

        /// <summary>
        /// Crée l'entête du document HTML.
        /// </summary>
        /// <param name="reportTitle">Titre qui s'affiche en entête du rapport.</param>
        /// <param name="htmlTitle">Nom interne du document HTML.</param>
        public void WriteHtmlHeader(string reportTitle, string subTitle)
        {
            writer.WriteLine("<!DOCTYPE html>");
            writer.RenderBeginTag(HtmlTextWriterTag.Html);
                
            writer.RenderBeginTag(HtmlTextWriterTag.Head);
            writer.AddAttribute(HtmlTextWriterAttribute.Content, "text/html; charset=UTF-8");
            writer.RenderBeginTag(HtmlTextWriterTag.Meta);
            writer.WriteLine();
            writer.RenderBeginTag(HtmlTextWriterTag.Style);
            writer.WriteLine("table {border-collapse:collapse;width:25%;}");
            writer.WriteLine("th {font-family: Arial;font-size: 12pt;color:#FFFFFF;background-color:#333333;border:1px solid Black;padding:5px;}");
            writer.WriteLine("td {font-family: Arial;background-color: #F2F2F2;border:1px solid black;padding: 5px;width:5%;}");
            writer.WriteLine(".left {text-align:Left}");
            writer.WriteLine(".right {text-align:Right}");
            writer.Write(".center {text-align:Center}");
            writer.RenderEndTag();      // Style
            writer.WriteLine();

            if (HtmlTitle != null)
            {
                writer.RenderBeginTag(HtmlTextWriterTag.Title);
                writer.Write(HtmlTitle);
                writer.RenderEndTag();   // Title
            }

            writer.RenderEndTag();      // Head
            writer.WriteLine();

            writer.RenderBeginTag(HtmlTextWriterTag.Body);
            writer.AddAttribute(HtmlTextWriterAttribute.Src, imageFile);
            writer.AddAttribute(HtmlTextWriterAttribute.Width, "30%");
            writer.AddAttribute(HtmlTextWriterAttribute.Height, "30%");
            writer.RenderBeginTag(HtmlTextWriterTag.Img);
            writer.RenderEndTag();      // Img
            writer.WriteLine();

            writer.WriteLine("<hr />");

            writer.RenderBeginTag(HtmlTextWriterTag.P);
            writer.AddStyleAttribute(HtmlTextWriterStyle.FontFamily, "Arial");
            writer.AddStyleAttribute(HtmlTextWriterStyle.FontSize, "18pt");
            writer.RenderBeginTag(HtmlTextWriterTag.Span);
            writer.Write(reportTitle ?? "Titre non spécifié");
            writer.RenderEndTag();      // Span
            writer.WriteBreak();
            writer.WriteBreak();
            writer.AddStyleAttribute(HtmlTextWriterStyle.FontFamily, "Arial");
            writer.AddStyleAttribute(HtmlTextWriterStyle.FontSize, "14pt");
            writer.RenderBeginTag(HtmlTextWriterTag.Span);
            writer.Write(subTitle);
            writer.RenderEndTag();      // Span
            writer.RenderEndTag();      // P
            writer.WriteLine();

            if (ColumnCount > 0)
                writer.RenderBeginTag(HtmlTextWriterTag.Table);
        }

        /// <summary>
        /// Crée une cellule d'entête du tableau.
        /// </summary>
        /// <param name="texte">Texte identifiant la colonne.</param>
        public void WriteHtmlCellHeader(string texte)
        {
            if (!MissingColumnCount())
            {
                if (compteur == 0)
                    writer.RenderBeginTag(HtmlTextWriterTag.Tr);

                writer.RenderBeginTag(HtmlTextWriterTag.Th);
                writer.Write(texte);
                writer.RenderEndTag();      // Th

                compteur++;

                if (compteur == ColumnCount)
                {
                    writer.RenderEndTag();  // Tr
                    compteur = 0;
                }
            }
        }

        /// <summary>
        /// Crée une cellule de donnée du tableau.
        /// </summary>
        /// <param name="texte">Texte identifiant la colonne.</param>
        /// <param name="alignment">Permet de choisir l'alignement du texte dans la cellule.</param>
        /// <param name="gras">Indique si le texte doit être affiché en caractère gras.</param>
        public void WriteHtmlCellData(string texte, TextAlignment alignment, bool gras)
        {
            if (!MissingColumnCount())
            {
                if (compteur == 0)
                    writer.RenderBeginTag(HtmlTextWriterTag.Tr);

                if (alignment == TextAlignment.Right)
                    writer.AddAttribute(HtmlTextWriterAttribute.Class, "right");
                else if (alignment == TextAlignment.Left)
                    writer.AddAttribute(HtmlTextWriterAttribute.Class, "left");
                else
                    writer.AddAttribute(HtmlTextWriterAttribute.Class, "center");

                writer.RenderBeginTag(HtmlTextWriterTag.Td);

                if (gras)
                    writer.RenderBeginTag(HtmlTextWriterTag.Strong);

                writer.Write(texte);

                if (gras)
                    writer.RenderEndTag();  // Strong

                writer.RenderEndTag();      // Td

                compteur++;

                if (compteur == ColumnCount)
                {
                    writer.RenderEndTag();  // Tr
                    compteur = 0;
                }
            }
        }

        /// <summary>
        /// Crée une cellule de donnée du tableau alignée à gauche.
        /// </summary>
        /// <param name="texte">Texte identifiant la colonne.</param>
        public void WriteHtmlCellData(string texte)
        {
            if (!MissingColumnCount())
            {
                if (compteur == 0)
                    writer.RenderBeginTag(HtmlTextWriterTag.Tr);

                writer.RenderBeginTag(HtmlTextWriterTag.Td);
                writer.Write(texte);
                writer.RenderEndTag();      // Td

                compteur++;

                if (compteur == ColumnCount)
                {
                    writer.RenderEndTag();  // Tr
                    compteur = 0;
                }
            }
        }

        
        /// <summary>
        /// Créee une nouvelle section dans le même rapport HTML
        /// </summary>
        public void HtmlNewSection(string title)
        {
            if (ColumnCount > 0)
                writer.RenderEndTag();  // Table

            writer.RenderBeginTag(HtmlTextWriterTag.P);
            writer.AddStyleAttribute(HtmlTextWriterStyle.FontFamily, "Arial");
            writer.AddStyleAttribute(HtmlTextWriterStyle.FontSize, "14pt");
            writer.RenderBeginTag(HtmlTextWriterTag.Span);
            writer.Write(title);
            writer.RenderEndTag();      // Span
            writer.RenderEndTag();      // P
            writer.WriteLine();

            if (ColumnCount > 0)
                writer.RenderBeginTag(HtmlTextWriterTag.Table);
        }

        /// <summary>
        /// Enregistrement le document HTML courant sur disque à l'emplacement spécifié dans la propriété "OutputFile".\r\nSi "OutputFile" est vide, le système vous demande de spécifier un nom de fichier.
        /// </summary>
        public void HtmlDocToFile()
        {
            string htmlFile = OutputFile;

            if (htmlFile == null)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();

                openFileDialog.Filter = "Fichier HTML (*.html;*.htm)|*.html;*.htm|All files (*.*)|*.*";
                openFileDialog.RestoreDirectory = true;
                openFileDialog.CheckFileExists = false;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                    htmlFile = openFileDialog.FileName;
            }

            if (ColumnCount > 0)
                writer.RenderEndTag();  // Table

            writer.RenderEndTag();      // Body
            writer.RenderEndTag();      // Html

            File.WriteAllText(htmlFile, stringWriter.ToString());

            writer.Dispose();
        }

        // On ouvre le fichier HTML avec le navigateur par défaut
        public void HtmlOpenFile(string htmlFile)
        {
            if (!File.Exists(htmlFile))
            {
                MessageBox.Show("Le fichier de journal est introuvable.", Application.ProductName + " - Exclusion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                web.Navigate(htmlFile, true);
            }
            catch
            {
                MessageBox.Show("Le navigateur est occupé, réessayer dans quelques secondes.", Application.ProductName + " - Exclusion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        // On dispose du wrapper IE
        public void Dispose()
        {
            web.Dispose();
        }

        // On vérifie si le nombre de colonnes est spécfié
        private bool MissingColumnCount()
        {
            if (ColumnCount == 0)
            {
                if (!NoColumn)
                    writer.Write("Nombre de colonne non spécifié.");

                NoColumn = true;
                return true;
            }
            else
                return false;
        }

    }
}
