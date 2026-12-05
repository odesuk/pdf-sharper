// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using FluentAssertions;
using PDFSharper.Diagnostics;
using PDFSharper.Drawing;
using PDFSharper.Fonts;
using PDFSharper.Pdf;
using PDFSharper.Pdf.IO;
using PDFSharper.Quality;
using PDFSharper.Snippets.Font;
using PDFSharper.TestHelper;
using Xunit;

namespace PDFSharper.Tests.IO
{
    [Collection("PDFSharper")]
    public class WriterTests
    {
        [Fact]
        public void Write_import_file()
        {
            var testFile = IOUtility.GetAssetsPath("archives/samples-1.5/PDFs/SomeLayout.pdf")!;

            var filename = PdfFileUtility.GetTempPdfFileName("ImportTest");

            var doc = PdfReader.Open(testFile, PdfDocumentOpenMode.Import);

            Action save = () => doc.Save(filename);
            save.Should().Throw<InvalidOperationException>();
        }
    }
}
