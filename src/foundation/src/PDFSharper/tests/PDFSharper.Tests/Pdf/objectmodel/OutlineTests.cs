// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.IO;
using FluentAssertions;
using PDFSharper.Pdf;
using Xunit;

namespace PDFSharper.Tests.Pdf
{
    [Collection("PDFSharper")]
    public class OutlineTests
    {
        [Fact]
        public void Save_links_siblings_on_each_level()
        {
            var document = new PdfDocument();
            var page = document.AddPage();
            for (int idx = 0; idx < 3; idx++)
            {
                var outline = document.Outlines.Add($"{idx}", page);
                for (int idx2 = 0; idx2 <= idx; idx2++)
                    outline.Outlines.Add($"{idx}.{idx2}", page);
            }

            document.Save(new MemoryStream(), false);

            CheckSiblings(document.Outlines);
            foreach (var outline in document.Outlines)
                CheckSiblings(outline.Outlines);
        }

        static void CheckSiblings(PdfOutlineCollection outlines)
        {
            for (int idx = 0; idx < outlines.Count; idx++)
            {
                outlines[idx].Elements.GetReference("/Prev").Should().BeSameAs(idx > 0 ? outlines[idx - 1].Reference : null);
                outlines[idx].Elements.GetReference("/Next").Should().BeSameAs(idx < outlines.Count - 1 ? outlines[idx + 1].Reference : null);
            }
        }
    }
}
