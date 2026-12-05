// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PDFSharper.Diagnostics;
using PDFSharper.Drawing;
using PDFSharper.Fonts;
using PDFSharper.Pdf;
using PDFSharper.Pdf.Internal;
using PDFSharper.Quality;
using PDFSharper.Snippets.Drawing;
using PDFSharper.Snippets.Font;

#pragma warning disable 1591
namespace PDFSharper.Features.Font
{
    public class Encodings : Feature
    {
        public void AnsiEncodingTable()
        {
            PDFSharperCore.ResetAll();

            var doc = new PdfDocument();
            doc.PageLayout = PdfPageLayout.OneColumn;
            var page = doc.AddPage();
            page.Orientation = PageOrientation.Portrait;
            var gfx = XGraphics.FromPdfPage(page, XGraphicsUnit.Presentation);

            var snippet = new FontAnsiEncoding();
            snippet.RenderSnippet(gfx);

            var filename = PdfFileUtility.GetTempPdfFileName(snippet.PathName);

            SaveAndShowDocument(doc, filename);
        }
    }
}
