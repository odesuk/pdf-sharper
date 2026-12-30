// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.IO;
using FluentAssertions;
using PDFSharper.Drawing;
using PDFSharper.FontResolver;
using PDFSharper.Fonts;
using PDFSharper.Pdf;
using PDFSharper.Pdf.Annotations;
using PDFSharper.UniversalAccessibility;
using Xunit;

namespace PDFSharper.Tests.Pdf
{
    [Collection("PDFSharper")]
    public class NumberTreeTests : IDisposable
    {
        public NumberTreeTests()
        {
            GlobalFontSettings.ResetFontManagement();
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();
        }

        public void Dispose()
        {
            GlobalFontSettings.ResetFontManagement();
        }

        [Fact]
        public void IndexOfKey_finds_consecutive_and_other_keys()
        {
            var node = new PdfNumberTreeNode(true);
            node.IndexOfKey(0).Should().Be(-1);

            // Key 5 and 3 are not at the index expected for consecutive keys.
            foreach (var key in new[] { 0, 1, 5, 3 })
                node.AddNumber(key, new PdfArray());

            node.IndexOfKey(0).Should().Be(0);
            node.IndexOfKey(1).Should().Be(2);
            node.IndexOfKey(5).Should().Be(4);
            node.IndexOfKey(3).Should().Be(6);
            node.IndexOfKey(2).Should().Be(-1);
            node.IndexOfKey(-1).Should().Be(-1);
            node.IndexOfKey(Int32.MaxValue).Should().Be(-1);
        }

        [Fact]
        public void Parent_tree_contains_marked_contents_of_each_page()
        {
            var document = new PdfDocument();
            var uaManager = UAManager.ForDocument(document);
            var builder = uaManager.StructureBuilder;
            var font = new XFont("Arial", 10);
            for (int idx = 0; idx < 3; idx++)
            {
                var page = document.AddPage();
                using var gfx = XGraphics.FromPdfPage(page);
                builder.BeginElement(PdfGroupingElementTag.Section);
                for (int idx2 = 0; idx2 <= idx; idx2++)
                {
                    builder.BeginElement(PdfBlockLevelElementTag.Paragraph);
                    gfx.DrawString("Text", font, XBrushes.Black, 10, 20 + 20 * idx2);
                    builder.End();
                }
                var link = PdfLinkAnnotation.CreateWebLink(new PdfRectangle(new XRect(10, 10, 50, 50)), "https://example.com");
                builder.BeginElement(link, "Link");
                builder.End();
                builder.End();
            }
            document.Save(new MemoryStream(), false);

            var parentTree = (PdfNumberTreeNode)uaManager.StructureTreeRoot.Elements.GetDictionary("/ParentTree")!;
            var nums = parentTree.Elements.GetArray(PdfNumberTreeNode.Keys.Nums)!;

            // Each page has an entry for its marked contents followed by an entry for its annotation.
            nums.Elements.Count.Should().Be(12);
            for (int idx = 0; idx < 6; idx++)
                nums.Elements.GetInteger(2 * idx).Should().Be(idx);
            for (int idx = 0; idx < 3; idx++)
            {
                document.Pages[idx].Elements.GetInteger("/StructParents").Should().Be(2 * idx);
                nums.Elements.GetArray(4 * idx + 1)!.Elements.Count.Should().Be(idx + 1);
            }
        }
    }
}
