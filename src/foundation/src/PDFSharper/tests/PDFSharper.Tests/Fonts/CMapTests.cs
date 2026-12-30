// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using FluentAssertions;
using PDFSharper.Drawing;
using PDFSharper.FontResolver;
using PDFSharper.Fonts;
using PDFSharper.Fonts.OpenType;
using Xunit;

namespace PDFSharper.Tests.Fonts
{
    [Collection("PDFSharper")]
    public class CMapTests : IDisposable
    {
        public CMapTests()
        {
            GlobalFontSettings.ResetFontManagement();
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();
        }

        public void Dispose()
        {
            GlobalFontSettings.ResetFontManagement();
        }

        [Theory]
        [InlineData("Arial")]
        [InlineData(UnitTestFontResolver.EmojiFont)]
        public void Search_finds_same_entries_as_linear_scan(string familyName)
        {
            var cmap = new XFont(familyName, 10).GlyphTypeface.FontFace.cmap;

            CheckSegments(cmap.cmap4);

            // The Arial file on a build agent can lack a format 12 table; the emoji font always has one.
            if (cmap.cmap12 == null)
            {
                familyName.Should().NotBe(UnitTestFontResolver.EmojiFont);
                return;
            }
            for (int codePoint = 0; codePoint < 0x20000; codePoint++)
            {
                var expected = Array.FindIndex(cmap.cmap12.groups, x => codePoint <= x.endCharCode);
                if (expected < 0)
                    expected = cmap.cmap12.groups.Length;
                if (cmap.cmap12.FindGroup(codePoint) != expected)
                    throw new InvalidOperationException($"Wrong group for code point 0x{codePoint:X}.");
            }
        }

        [Fact]
        public void Search_handles_unsorted_segments()
        {
            var fontFace = new XFont("Arial", 10).GlyphTypeface.FontFace;
            var data = (byte[])fontFace.FontSource.Bytes.Clone();
            var endCount = fontFace.cmap.cmap4.endCount;

            // Swap the first two segment end codes in the font file. The table can occur more than once.
            var bytes = endCount.SelectMany(x => new[] { (byte)(x >> 8), (byte)x }).ToArray();
            int position;
            while ((position = data.AsSpan().IndexOf(bytes)) >= 0)
            {
                (data[position], data[position + 2]) = (data[position + 2], data[position]);
                (data[position + 1], data[position + 3]) = (data[position + 3], data[position + 1]);
            }

            var cmap4 = new OpenTypeFontFace(XFontSource.CreateCompiledFont(data)).cmap.cmap4;
            cmap4.endCount[0].Should().Be(endCount[1]).And.BeGreaterThan(cmap4.endCount[1]);
            CheckSegments(cmap4);
        }

        static void CheckSegments(CMap4 cmap4)
        {
            for (int ch = 0; ch <= Char.MaxValue; ch++)
            {
                var expected = Array.FindIndex(cmap4.endCount, x => ch <= x);
                if (expected < 0)
                    expected = cmap4.endCount.Length;
                if (cmap4.FindSegment((char)ch) != expected)
                    throw new InvalidOperationException($"Wrong segment for character 0x{ch:X4}.");
            }
        }
    }
}
