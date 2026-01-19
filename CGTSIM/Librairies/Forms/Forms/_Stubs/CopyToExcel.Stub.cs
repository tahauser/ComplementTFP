namespace OfficeTools
{
    // Minimal build-stub for legacy Excel export helper.
    // Uses very permissive signatures to match most call sites.
    public class CopyToExcel
    {
        public CopyToExcel() { }
        public CopyToExcel(params object[] args) { }

        public void Run(params object[] args) { }
        public void Export(params object[] args) { }
        public void Copy(params object[] args) { }

        public static void RunStatic(params object[] args) { }
        public static void ExportStatic(params object[] args) { }
        public static void CopyStatic(params object[] args) { }
    }
}
