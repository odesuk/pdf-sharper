// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using FluentAssertions;
using PDFSharper.Diagnostics;
using PDFSharper.Drawing;
using PDFSharper.Fonts;
using PDFSharper.Pdf;
using PDFSharper.Quality;
using PDFSharper.Snippets.Font;
using PDFSharper.TestHelper;
using Xunit;

namespace PDFSharper.Tests.Globals
{
    [Collection("PDFSharper")]
    public class GlobalsTests
    {
        [Fact]
        public void ResetAll_Test()
        {
            PDFSharperCore.ResetAll();
            try
            {
                GlobalFontSettings.FontResolver = new FailsafeFontResolver();

                var doc1 = new PdfDocument();
                var page1 = doc1.AddPage();
                var gfx1 = XGraphics.FromPdfPage(page1);
                var font1 = new XFont("Arial", 10);
                gfx1.DrawString("Hallo", font1, XBrushes.Black, new XPoint(100, 100));

                PDFSharperCore.ResetAll();

                var doc2 = new PdfDocument();
                var page2 = doc1.AddPage();
                var gfx2 = XGraphics.FromPdfPage(page2);
                //var font2 = new XFont("Arial", 10);

                Action draw = () => gfx2.DrawString("Hello", font1, XBrushes.Black, new XPoint(100, 100));

                draw.Should().Throw<InvalidOperationException>("abcd");
            }
            finally
            {
                PDFSharperCore.ResetAll();
            }
        }
    }
}
