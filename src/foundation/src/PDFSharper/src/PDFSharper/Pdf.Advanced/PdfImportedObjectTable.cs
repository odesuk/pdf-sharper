// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

namespace PDFSharper.Pdf.Advanced
{
    /// <summary>
    /// Represents the imported objects of an external document. Used to cache objects that are
    /// already imported when a PdfFormXObject is added to a page.
    /// </summary>
    sealed class PdfImportedObjectTable
    {
        /// <summary>
        /// Initializes a new instance of this class with the document the objects are imported from.
        /// </summary>
        public PdfImportedObjectTable(PdfDocument owner, PdfDocument externalDocument)
        {
            if (externalDocument == null)
                throw new ArgumentNullException(nameof(externalDocument));
            Owner = owner ?? throw new ArgumentNullException(nameof(owner));
            _externalDocumentHandle = externalDocument.Handle;
            _pageCount = externalDocument.PageCount;
        }

        readonly int _pageCount;

        // Created on first use because most tables are only used to import objects, but not XObjects.
        PdfFormXObject[] XObjects => _xObjects ??= new PdfFormXObject[_pageCount];
        PdfFormXObject[]? _xObjects;

        /// <summary>
        /// Gets the document this table belongs to.
        /// </summary>
        public PdfDocument Owner { get; }

        /// <summary>
        /// Gets the external document, or null if the external document is garbage collected.
        /// </summary>
        public PdfDocument? ExternalDocument => _externalDocumentHandle.IsAlive ? _externalDocumentHandle.Target : null;

        readonly PdfDocument.DocumentHandle _externalDocumentHandle;

        public PdfFormXObject GetXObject(int pageNumber)
        {
            return XObjects[pageNumber - 1];
        }

        public void SetXObject(int pageNumber, PdfFormXObject xObject)
        {
            XObjects[pageNumber - 1] = xObject;
        }

        /// <summary>
        /// Indicates whether the specified object is already imported.
        /// </summary>
        public bool Contains(PdfObjectID externalID)
        {
            return _externalIDs.ContainsKey(externalID.ToString());
        }

        /// <summary>
        /// Adds a cloned object to this table.
        /// </summary>
        /// <param name="externalID">The object identifier in the foreign object.</param>
        /// <param name="iref">The cross-reference to the clone of the foreign object, which belongs to
        /// this document. In general, the clone has a different object identifier.</param>
        public void Add(PdfObjectID externalID, PdfReference iref)
        {
            _externalIDs[externalID.ToString()] = iref;
        }

        /// <summary>
        /// Gets the cloned object that corresponds to the specified external identifier.
        /// </summary>
        public PdfReference this[PdfObjectID externalID] => _externalIDs[externalID.ToString()];

        /// <summary>
        /// Gets the identifiers of those external objects whose transitive closure is completely imported.
        /// An object that is only in this table does not count: PdfPages.Insert adds the substitute of an imported page,
        /// but not all objects the external page refers to are imported at that time.
        /// The set starts over if new objects were added to the external document, because imported objects may refer to them.
        /// It contains identifiers, not references, because this table must not keep the external document alive.
        /// </summary>
        public HashSet<PdfObjectID> GetCompletelyImported(PdfDocument externalDocument)
        {
            int maxObjectNumber = externalDocument.IrefTable.MaxObjectNumber;
            if (maxObjectNumber != _maxExternalObjectNumber)
            {
                _completelyImported.Clear();
                _maxExternalObjectNumber = maxObjectNumber;
            }
            return _completelyImported;
        }

        readonly HashSet<PdfObjectID> _completelyImported = [];
        int _maxExternalObjectNumber;

        /// <summary>
        /// Maps external object identifiers to cross-reference entries of the importing document
        /// {PdfObjectID -> PdfReference}.
        /// </summary>
        readonly Dictionary<string, PdfReference> _externalIDs = [];
    }
}
