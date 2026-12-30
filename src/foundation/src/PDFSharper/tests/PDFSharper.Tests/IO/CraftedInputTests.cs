// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using FluentAssertions;
using PDFSharper.Pdf;
using PDFSharper.Pdf.Advanced;
using PDFSharper.Pdf.IO;
using Xunit;

namespace PDFSharper.Tests.IO
{
    /// <summary>
    /// Crafted PDF files must not overflow the stack or hang PdfReader.Open and the first access of the pages.
    /// </summary>
    [Collection("PDFSharper")]
    public class CraftedInputTests
    {
        const string Catalog = "<</Type/Catalog/Pages 2 0 R>>";
        const string PageTree = "<</Type/Pages/Kids[3 0 R]/Count 1>>";
        const string Page = "<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]>>";

        [Fact]
        public void Long_reference_chain_opens()
        {
            // A regression overflows the stack and kills the test host.
            const int length = 20000;
            var objects = Enumerable.Range(4, length)
                .Select(id => id + 1 < 4 + length ? $"<</N {id + 1} 0 R>>" : "<<>>");

            var document = Open(CreatePdf("<</Type/Catalog/Pages 2 0 R/N 4 0 R>>", objects.ToArray()));

            int count = 0;
            for (var item = document.Internals.Catalog.Elements.GetDictionary("/N"); item != null; item = item.Elements.GetDictionary("/N"))
                count++;
            count.Should().Be(length);
        }

        [Theory]
        [InlineData("[", "[]", "]")]
        [InlineData("<</A ", "<<>>", ">>")]
        public void Nesting_is_limited_to_256_levels(string open, string innermost, string close)
        {
            string Nested(int depth) => Repeat(open, depth - 1) + innermost + Repeat(close, depth - 1);

            // Two objects at the limit: the depth is counted down again after each of them.
            var atLimit = () => Open(CreatePdf(Catalog, Nested(256), Nested(256)));
            var overLimit = () => Open(CreatePdf(Catalog, Nested(257)));

            atLimit.Should().NotThrow();
            overLimit.Should().Throw<PdfReaderException>().WithMessage("*nested deeper*");
        }

        [Fact]
        public void R_where_an_integer_is_expected_throws()
        {
            // A regression overflows the stack and kills the test host.
            var pdf = Encoding.ASCII.GetBytes("%PDF-1.5\nxref\n0 " + Repeat("R ", 100000) + "\nstartxref\n9\n%%EOF\n");

            var action = () => Open(pdf);

            action.Should().Throw<PdfReaderException>();
        }

        [Fact]
        public void Indirect_stream_lengths_open()
        {
            // 20 streams one after another, more than the depth limit.
            var objects = Enumerable.Range(0, 20)
                .SelectMany(idx => new[] { $"<</Length {5 + 2 * idx} 0 R>>\nstream\nxyz\nendstream", "3" });

            var action = () => Open(CreatePdf(Catalog, objects.ToArray()));

            action.Should().NotThrow();
        }

        [Fact]
        public void Chain_of_indirect_stream_lengths_throws()
        {
            // The length of each stream is the next stream.
            var objects = Enumerable.Range(4, 40)
                .Select(id => $"<</Length {(id < 43 ? $"{id + 1} 0 R" : "1")}>>\nstream\nx\nendstream");

            var action = () => Open(CreatePdf(Catalog, objects.ToArray()));

            action.Should().Throw<PdfReaderException>().Which.GetBaseException().Message.Should().Contain("nested deeper");
        }

        [Theory]
        [InlineData("<</Type/Pages/Kids[2 0 R]/Count 1>>", Page)]
        [InlineData("<</Type/Pages/Kids[3 0 R]/Count 1>>", "<</Type/Pages/Parent 2 0 R/Kids[2 0 R]/Count 1>>")]
        public void Cycle_in_page_tree_throws(string node2, string node3)
        {
            // A regression overflows the stack and kills the test host.
            var pdf = CreatePdf(new[] { Catalog, node2, node3 });

            var modify = () => PdfReader.Open(new MemoryStream(pdf), PdfDocumentOpenMode.Modify);
            modify.Should().Throw<PdfReaderException>();

            var document = Open(pdf);
            var pages = () => document.Pages;
            pages.Should().Throw<PdfReaderException>();
            // Must fail again and not return a half-built page tree.
            pages.Should().Throw<PdfReaderException>();
        }

        [Fact]
        public void Deep_page_tree_opens()
        {
            // A regression overflows the stack and kills the test host.
            const int depth = 5000;
            var objects = new List<string> { Catalog };
            for (int level = 0; level < depth; level++)
            {
                // Objects of a level: node, leaf before the next node, leaf behind it.
                int node = 2 + 3 * level;
                var next = level + 1 < depth ? $"{node + 3} 0 R " : "";
                objects.Add($"<</Type/Pages/Kids[{node + 1} 0 R {next}{node + 2} 0 R]/Count {2 * (depth - level)}>>");
                objects.Add($"<</Type/Page/Parent {node} 0 R>>");
                objects.Add($"<</Type/Page/Parent {node} 0 R>>");
            }

            var document = Open(CreatePdf(objects.ToArray()));

            var expected = Enumerable.Range(0, depth).Select(level => 3 + 3 * level)
                .Concat(Enumerable.Range(0, depth).Reverse().Select(level => 4 + 3 * level));
            PageNumbers(document).Should().Equal(expected);
        }

        [Fact]
        public void Page_tree_keeps_order_inherited_values_and_duplicate_pages()
        {
            var document = Open(CreatePdf(new[]
            {
                Catalog,
                "<</Type/Pages/Rotate 90/Kids[3 0 R 4 0 R 3 0 R]/Count 4>>",
                "<</Type/Page/Parent 2 0 R>>",
                "<</Type/Pages/Parent 2 0 R/Rotate 180/Kids[5 0 R 6 0 R]/Count 2>>",
                "<</Type/Page/Parent 4 0 R>>",
                "<</Type/Page/Parent 4 0 R>>"
            }));

            PageNumbers(document).Should().Equal(3, 5, 6, 3);
            Enumerable.Range(0, 4).Select(idx => document.Pages[idx].Elements.GetInteger("/Rotate"))
                .Should().Equal(90, 180, 180, 90);
        }

        [Fact]
        public void TransitiveClosure_has_no_static_state()
        {
            // A static depth counter let parallel opens drift it until the closure never ended.
            typeof(PdfCrossReferenceTable)
                .GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(field => !field.IsLiteral && !field.IsInitOnly)
                .Should().BeEmpty();
        }

        [Fact]
        public void Trailer_with_Prev_pointing_to_itself_opens()
        {
            var pdf = CreatePdf(new[] { Catalog, PageTree, Page }, prev: startXRef => startXRef);

            OpenWithTimeout(pdf).Should().BeNull();
        }

        [Fact]
        public void Trailers_with_Prev_pointing_to_each_other_open()
        {
            var pdf = Encoding.ASCII.GetString(CreatePdf(new[] { Catalog, PageTree, Page }));
            var first = pdf.IndexOf("xref\n", StringComparison.Ordinal);
            var section = pdf.Substring(first, pdf.IndexOf("startxref", StringComparison.Ordinal) - first);
            string Section(int prev) => section.Replace("/Root", $"/Prev {prev:D10}/Root");
            var second = first + Section(0).Length;
            var looped = pdf.Substring(0, first) + Section(second) + Section(first) + $"startxref\n{second}\n%%EOF\n";

            OpenWithTimeout(Encoding.ASCII.GetBytes(looped)).Should().BeNull();
        }

        [Theory]
        [InlineData("<41")]
        [InlineData("<4")]
        public void Unterminated_hex_string_throws(string hexString)
        {
            var pdf = CreatePdf(new[] { Catalog, PageTree, Page }, trailerEnd: "/X " + hexString);

            OpenWithTimeout(pdf).Should().BeAssignableTo<PdfReaderException>();
        }

        static string Repeat(string text, int count) => String.Concat(Enumerable.Repeat(text, count));

        static PdfDocument Open(byte[] pdf) => PdfReader.Open(new MemoryStream(pdf), PdfDocumentOpenMode.Import);

        static IEnumerable<int> PageNumbers(PdfDocument document)
            => Enumerable.Range(0, document.Pages.Count).Select(idx => document.Pages[idx].Reference!.ObjectNumber);

        /// <summary>
        /// Opens the file on another thread, so that a regression fails the test instead of hanging it.
        /// </summary>
        static Exception? OpenWithTimeout(byte[] pdf)
        {
            Exception? exception = null;
            var thread = new Thread(() =>
            {
                try
                {
                    Open(pdf);
                }
                catch (Exception ex)
                {
                    exception = ex;
                }
            }) { IsBackground = true };
            thread.Start();
            thread.Join(TimeSpan.FromSeconds(5)).Should().BeTrue("opening must not loop forever");
            return exception;
        }

        /// <summary>
        /// Creates a one-page PDF file with additional objects starting at object 4.
        /// </summary>
        static byte[] CreatePdf(string catalog, params string[] additionalObjects)
            => CreatePdf(new[] { catalog, PageTree, Page }.Concat(additionalObjects).ToArray(), null, "");

        /// <summary>
        /// Creates a PDF file with a cross-reference table. The objects are numbered from 1, the first one is the catalog.
        /// </summary>
        static byte[] CreatePdf(string[] objects, Func<int, int>? prev = null, string? trailerEnd = null)
        {
            var pdf = new StringBuilder("%PDF-1.5\n");
            var offsets = new List<int>();
            for (int idx = 0; idx < objects.Length; idx++)
            {
                offsets.Add(pdf.Length);
                pdf.Append($"{idx + 1} 0 obj\n{objects[idx]}\nendobj\n");
            }

            var startXRef = pdf.Length;
            pdf.Append($"xref\n0 {objects.Length + 1}\n0000000000 65535 f \n");
            foreach (var offset in offsets)
                pdf.Append($"{offset:D10} 00000 n \n");
            var prevEntry = prev == null ? "" : $"/Prev {prev(startXRef)}";
            var end = String.IsNullOrEmpty(trailerEnd) ? ">>" : trailerEnd;
            pdf.Append($"trailer\n<</Size {objects.Length + 1}{prevEntry}/Root 1 0 R{end}\nstartxref\n{startXRef}\n%%EOF\n");
            return Encoding.ASCII.GetBytes(pdf.ToString());
        }
    }
}
