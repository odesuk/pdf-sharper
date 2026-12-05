// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

namespace PDFSharper.Internal
{
    /// <summary>
    /// URLs used in PDFSharper are maintained only here.
    /// </summary>
    public class UrlLiterals  // #CHECK_BEFORE_RELEASE
    {
#if DEBUG
        const string DocsPDFSharperUrl = "http://localhost:8094/";
#else
        const string DocsPDFSharperUrl = "https://github.com/odesuk/pdf-sharper";
#endif

        /// <summary>
        /// URL for missing assets error message.
        /// "https://github.com/odesuk/pdf-sharper#building-from-source"
        /// </summary>
        public const string LinkToAssetsDoc = DocsPDFSharperUrl + "#building-from-source";

        /// <summary>
        /// URL for missing font resolver.
        /// "https://github.com/odesuk/pdf-sharper"
        /// </summary>
        public const string LinkToFontResolving = DocsPDFSharperUrl;

    }
}
