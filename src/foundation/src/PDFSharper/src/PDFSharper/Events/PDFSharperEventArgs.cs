// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PDFSharper.Pdf;

namespace PDFSharper.Events
{
    /// <summary>
    /// Base class for EventArgs in PDFSharper.
    /// </summary>
    public abstract class PDFSharperEventArgs(PdfObject source) : EventArgs
    {
        /// <summary>
        /// The source of the event.
        /// </summary>
        public PdfObject Source { get; set; } = source;
    }
}
