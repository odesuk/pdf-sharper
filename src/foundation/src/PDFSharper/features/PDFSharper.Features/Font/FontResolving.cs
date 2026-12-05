// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PDFSharper.Diagnostics;
using PDFSharper.Fonts;
using PDFSharper.Quality;
using PDFSharper.Snippets.Font;

#pragma warning disable 1591
namespace PDFSharper.Features
{
    public class FontResolvers : Feature
    {
        public void TestSegoeWpFontResolver()
        {
            PDFSharperCore.ResetFontManagement();

            RenderSnippetAsPdf(new SegoeWpFontResolverSnippet());
        }

        public void TestExoticFontResolver()
        {
            PDFSharperCore.ResetFontManagement();

            RenderSnippetAsPdf(new ExoticFontResolverSnippet());
        }
    }
}
