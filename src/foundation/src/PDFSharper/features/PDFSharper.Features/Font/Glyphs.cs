// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PDFSharper.Quality;
using PDFSharper.Snippets.Font;

#pragma warning disable 1591

namespace PDFSharper.Features.Font
{
    public class Glyphs : Feature
    {
        public void TestSegoeWpFontResolver()
        {
            RenderSnippetAsPdf(new SegoeWpFontResolverSnippet());
        }

        public void TestExoticFontResolver()
        {
            RenderSnippetAsPdf(new ExoticFontResolverSnippet());
        }
    }
}
