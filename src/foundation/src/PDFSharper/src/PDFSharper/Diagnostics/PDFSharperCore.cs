// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PDFSharper.Fonts;
using PDFSharper.Internal;
using PDFSharper.Logging;

namespace PDFSharper.Diagnostics
{
    /// <summary>
    /// A helper class for central configuration.
    /// </summary>
    public static class PDFSharperCore
    {
        /// <summary>
        /// Resets PDFSharper to a state equivalent to the state after
        /// the assemblies are loaded.
        /// </summary>
        public static void ResetAll()
        {
            Capabilities.ResetAll();
            GlobalFontSettings.ResetAll();
            PDFSharperLogHost.ResetLogging();
            Globals.Global.RecreateGlobals();

            if (FontFactory.HasFontSources)
                throw new InvalidOperationException("Internal error.");
        }

        /// <summary>
        /// Resets the font management equivalent to the state after
        /// the assemblies are loaded.
        /// </summary>
        public static void ResetFontManagement()
        {
            GlobalFontSettings.ResetAll(true);
            Globals.Global.IncrementVersion();
        }
    }
}
