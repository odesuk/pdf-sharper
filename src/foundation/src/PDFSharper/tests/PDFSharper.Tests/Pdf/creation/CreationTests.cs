// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.IO;
using FluentAssertions;
using PDFSharper.Pdf;
using PDFSharper.Quality;
using Xunit;

namespace PDFSharper.Tests
{
    [Collection("PDFSharper")]
    public class CreationTests
    {
        [Fact]
        public void Create_for_Stream()
        {
            var filename = PdfFileUtility.GetTempPdfFileName("CreationTest");

            using (var outputStream = new FileStream(filename, FileMode.Create, FileAccess.ReadWrite))
            {
                PdfDocument document = new PdfDocument(outputStream);
                document.AddPage();
                document.Close();
                document.Version.Should().BeGreaterThan(0);
            }
        }
    }
}
