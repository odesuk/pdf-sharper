// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System;

namespace PDFSharper
{
    /// <summary>
    /// Base class of all exceptions in the PDFSharper frame work.
    /// </summary>
    public class PDFSharperException : Exception
    {
        // The class is not yet used

        /// <summary>
        /// Initializes a new instance of the <see cref="PDFSharperException"/> class.
        /// </summary>
        public PDFSharperException()
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PDFSharperException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        public PDFSharperException(string message)
            : base(message)
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PDFSharperException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        /// <param name="innerException">The inner exception.</param>
        public PDFSharperException(string message, Exception innerException) :
            base(message, innerException)
        { }
    }
}
