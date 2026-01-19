using System;
using System.IO;


// AUTO-GENERATED STUBS - compile only (do not rely on runtime behavior)
namespace CGTSIM
{
}

// <AUTO-STUB:HTMLREPORT_API>
namespace CGTSIM
{
    public class HtmlReport : IDisposable
    {
        public enum TextAlignment { Left, Center, Right }

        public int ColumnCount { get; set; }
        public string HtmlTitle { get; set; }
        public string OutputFile { get; set; }

        public void WriteHtmlHeader() { }
        public void WriteHtmlCellHeader(string text = null) { }
        public void WriteHtmlCellData(string text = null, TextAlignment align = TextAlignment.Left) { }

        public void HtmlDocToFile() { }
        public void HtmlOpenFile() { }

        public void Dispose() { }
    }
}
// </AUTO-STUB:HTMLREPORT_API>



