// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using FluentAssertions;
using PDFSharper.Pdf;
using Xunit;

namespace PDFSharper.Tests.Pdf
{
    [Collection("PDFSharper")]
    public class NameTreeTests
    {
        [Fact]
        public void AddName_keeps_names_in_ordinal_order()
        {
            var node = new PdfNameTreeNode(true);
            string[] keys = ["m", "b", "z", "B", "", "\u00E4", "a", "mm", "Z", "c"];

            foreach (var key in keys)
                node.AddName(key, new PdfString(key));

            GetNames(node).Select(x => x.Key).Should().Equal(keys.OrderBy(x => x, StringComparer.Ordinal));
            GetNames(node).Should().OnlyContain(x => x.Key == x.Value);
        }

        [Fact]
        public void AddName_inserts_duplicate_key_before_existing_ones()
        {
            var node = new PdfNameTreeNode(true);
            node.AddName("a", new PdfString("a"));
            node.AddName("b", new PdfString("first"));
            node.AddName("c", new PdfString("c"));
            node.AddName("b", new PdfString("second"));
            node.AddName("b", new PdfString("third"));

            GetNames(node).Select(x => x.Value).Should().Equal("a", "third", "second", "first", "c");
        }

        static List<(string Key, string Value)> GetNames(PdfNameTreeNode node)
        {
            var names = node.Elements.GetArray(PdfNameTreeNode.Keys.Names)!;
            return Enumerable.Range(0, node.NamesCount)
                .Select(x => (names.Elements.GetString(2 * x), names.Elements.GetString(2 * x + 1)))
                .ToList();
        }
    }
}
