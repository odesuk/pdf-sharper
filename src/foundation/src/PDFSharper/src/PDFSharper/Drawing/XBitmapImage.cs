// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#if GDI
using PDFSharper.Internal;
#endif
#if WPF
using PDFSharper.Internal;
#endif
#if UWP
using Windows.UI.Xaml.Media.Imaging;
using PDFSharper.Internal;
#endif

namespace PDFSharper.Drawing
{
    /// <summary>
    /// Defines a pixel-based bitmap image.
    /// </summary>
    public sealed class XBitmapImage : XBitmapSource
    {
        // TODO: Move code from XImage to this class.

        /// <summary>
        /// Initializes a new instance of the <see cref="XBitmapImage"/> class.
        /// </summary>
        internal XBitmapImage(int width, int height)
        {
#if GDI
            try
            {
                PdfLock.EnterGdiPlus();
                // Create a default 24-bit ARGB bitmap.
                _gdiImage = new Bitmap(width, height);
            }
            finally { PdfLock.ExitGdiPlus(); }
#endif
#if WPF
            DiagnosticsHelper.ThrowNotImplementedException("CreateBitmap");
#endif
#if UWP
            DiagnosticsHelper.ThrowNotImplementedException("CreateBitmap");
#endif
#if CORE || GDI && !WPF // Prevent unreachable code error
            Initialize();
#endif
        }

        /// <summary>
        /// Creates a default 24-bit ARGB bitmap with the specified pixel size.
        /// </summary>
        public static XBitmapSource CreateBitmap(int width, int height)
        {
            // Create a default 24-bit ARGB bitmap.
            return new XBitmapImage(width, height);
        }
    }
}
