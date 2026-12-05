// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.IO;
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

namespace PDFSharper.Tests.PDF
{
    [Collection("PDFSharper")]
    public class AnnotationTests
    {
        [Fact(Skip = "Disabled until /Annots bug is fixed")]
        public void Exception_with_duplicate_annotations()
        {
            var document1 = new PdfDocument();
            var page1 = document1.AddPage();
            page1.AddDocumentLink(new(new XRect(new XSize(1, 1))), 1);
            var stream1 = new MemoryStream();
            document1.Save(stream1, false);
            stream1.Position = 0;

            var document2 = new PdfDocument();
            var page2 = document2.AddPage();
            page2.AddDocumentLink(new(new XRect(new XSize(1, 1))), 1);
            var stream2 = new MemoryStream();
            document2.Save(stream2, false);
            stream2.Position = 0;

            var documentInput1 = PdfReader.Open(stream1, PdfDocumentOpenMode.Import);
            var documentInput2 = PdfReader.Open(stream2, PdfDocumentOpenMode.Import);

            var documentMerged = new PdfDocument();
            var resultPagesOffset = documentMerged.PageCount;
            documentMerged.Pages.InsertRange(resultPagesOffset, documentInput1);
            resultPagesOffset = documentMerged.PageCount;
            documentMerged.Pages.InsertRange(resultPagesOffset, documentInput2);
            documentMerged.Pages.Count.Should().Be(2);
        }
    }
}
