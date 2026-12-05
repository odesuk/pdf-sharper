// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PDFSharper.Drawing;

namespace PDFSharper.Pdf.Advanced
{
    interface IContentStream
    {
        PdfResources Resources { get; }

        string GetFontName(XGlyphTypeface glyphTypeface, FontType fontType, out PdfFont pdfFont);

        string GetFontName(string idName, byte[] fontData, out PdfFont pdfFont);

        string GetImageName(XImage image);

        string GetFormName(XForm form);
    }
}
