// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.Text;
using FluentAssertions;
using PDFSharper.Pdf;
using Xunit;

namespace PDFSharper.Tests.Pdf
{
    [Collection("PDFSharper")]
    public class ContentsTests
    {
        [Theory]
        [InlineData("")]
        [InlineData("\nq", "q")]
        [InlineData("\nq\n\n1 0 0 1 0 0 cm\n\nQ", "q", "", "1 0 0 1 0 0 cm\n", "Q")]
        public void CreateSingleContent_puts_line_feed_before_each_stream(string expected, params string[] streams)
        {
            var page = new PdfDocument().AddPage();
            foreach (var stream in streams)
                page.Contents.AppendContent().CreateStream(Encoding.ASCII.GetBytes(stream));

            var content = page.Contents.CreateSingleContent();

            Encoding.ASCII.GetString(content.Stream!.Value).Should().Be(expected);
        }
    }
}
