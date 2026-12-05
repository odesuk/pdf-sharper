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

namespace PDFSharper.Tests.Drawing
{
    [Collection("PDFSharper")]
    public class XFormTests
    {
        [Fact]
        public void Read_PDF_file()
        {
            var pdf1 = IOUtility.GetAssetsPath("archives/grammar-by-example/GBE/ReferencePDFs/WPF 1.31/Table-Layout.pdf")!;
            var pdf2 = IOUtility.GetAssetsPath("archives/grammar-by-example/GBE/ReferencePDFs/GDI 1.31/Table-Layout.pdf")!;

            var doc1 = XPdfForm.FromFile(pdf1);
            var num1 = doc1.PageCount;

            var doc2 = XPdfForm.FromFile(pdf2);
            var num2 = doc2.PageCount;

            num1.Should().Be(num2);
        }
    }
}
