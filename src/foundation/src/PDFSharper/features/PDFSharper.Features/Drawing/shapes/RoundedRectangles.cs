// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PDFSharper.Drawing;
using PDFSharper.Pdf;
using PDFSharper.Quality;
using PDFSharper.Snippets.Drawing;

#pragma warning disable 1591
namespace PDFSharper.Features.Drawing
{
    public class RoundedRectangles : Feature
    {
        public static void Test1()
        {
            var doc = new PdfDocument();
            var page = doc.AddPage();
            var gfx = XGraphics.FromPdfPage(page, XGraphicsUnit.Presentation);

            var shapeTypes = new ShapeTypes();
            shapeTypes.RenderSnippet(gfx);

            //SaveAndShowDocument(doc,"Test.pdf");
            var filename = PdfFileUtility.GetTempPdfFileName("RoundedRectangles");
            doc.Save(filename);
        }
    }
}
