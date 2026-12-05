// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.Text;
using PDFSharper.Fonts;
using PDFSharper.Fonts.OpenType;
using PDFSharper.Pdf.Filters;

namespace PDFSharper.Pdf.Advanced
{
    /// <summary>
    /// Represents the base class of a PDF font.
    /// </summary>
    public sealed class PdfFontProgram : PdfDictionary
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PdfFontProgram"/> class.
        /// </summary>
        internal PdfFontProgram(PdfDocument document)
            : base(document)
        { }

        internal void CreateFontFileAndAddToDescriptor(PdfFontDescriptor pdfFontDescriptor, CMapInfo cmapInfo, bool cidFont)
        {
            var x = pdfFontDescriptor.Elements[PdfFontDescriptor.Keys.FontFile2];
                
            OpenTypeFontFace subSet = pdfFontDescriptor.Descriptor.FontFace.CreateFontSubset(cmapInfo.GlyphIndices, cidFont);
            byte[] fontData = subSet.FontSource.Bytes;

            Owner.Internals.AddObject(this);
            pdfFontDescriptor.Elements[PdfFontDescriptor.Keys.FontFile2] = Reference;
            
            Elements["/Length1"] = new PdfInteger(fontData.Length);
            if (!Owner.Options.NoCompression)
            {
                fontData = Filtering.FlateDecode.Encode(fontData, _document.Options.FlateEncodeMode);
                Elements["/Filter"] = new PdfName("/FlateDecode");
            }
            Elements["/Length"] = new PdfInteger(fontData.Length);
            CreateStream(fontData);
        }
    }
}
