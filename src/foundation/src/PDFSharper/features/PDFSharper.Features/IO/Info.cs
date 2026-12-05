// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System;
using System.Collections.Generic;
using System.Text;
using PDFSharper.Pdf;
using PDFSharper.Pdf.IO;
using PDFSharper.Quality;

#pragma warning disable 1591
namespace PDFSharper.Features.IO
{
    public class Info
    {
        public static void ReadPdfInfo()
        {
            var path = PathHelper.FindPath("internal\\PDFSharper", "assets\\PDFs\\HelloPDF.pdf");

            PdfFileFormatter.FormatDocument(path);
        }
    }
}
