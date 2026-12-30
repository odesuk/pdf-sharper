// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.IO;
using FluentAssertions;
using PDFSharper.Drawing;
using PDFSharper.Pdf;
using PDFSharper.Pdf.Advanced;
using PDFSharper.Pdf.IO;
using Xunit;

namespace PDFSharper.Tests.Pdf
{
    [Collection("PDFSharper")]
    public class ImportTests
    {
        [Fact]
        public void Import_pages_with_links_to_other_pages()
        {
            const int count = 6;
            // Only the last pages have links, i.e. the first pages are already substituted when their external
            // counterparts are reached via a link for the first time.
            using var source = CreateSource(count, idx => idx >= 3 ? [idx - 3, (idx + 1) % count] : []);
            var document = new PdfDocument();

            for (int idx = 0; idx < count; idx++)
                document.AddPage(source.Pages[idx]);

            // Each page must be complete and must refer to objects of the new document only.
            CheckReferences(document);
            for (int idx = 0; idx < count; idx++)
            {
                document.Pages[idx].Width.Point.Should().Be(100 + idx);
                document.Pages[idx].Annotations.Count.Should().Be(idx >= 3 ? 2 : 0);
            }

            // Links back to pages that were already imported point to these pages.
            GetDestination(document, 3, 0).Should().BeSameAs(document.Pages[0].Reference);
            GetDestination(document, 4, 0).Should().BeSameAs(document.Pages[1].Reference);
            GetDestination(document, 5, 0).Should().BeSameAs(document.Pages[2].Reference);

            // The first link imports the remaining external document, including the pages that are not substituted yet.
            var pageCopy = (PdfDictionary)GetDestination(document, 3, 1).Value;
            pageCopy.Reference.Should().NotBeSameAs(document.Pages[4].Reference);
            pageCopy.Elements.GetArray("/Annots")!.Elements.Count.Should().Be(2);
            var pagesCopy = pageCopy.Elements.GetDictionary("/Parent")!;
            pagesCopy.Elements.GetArray("/Kids")!.Elements.Count.Should().Be(count);

            // The page tree is first reached via the external counterpart of page 0, although page 0 is already substituted.
            // This determines the order of the objects in the saved file.
            pagesCopy.ObjectNumber.Should().BeLessThan(pageCopy.ObjectNumber);
        }

        [Fact]
        public void Import_finds_objects_added_to_external_document_between_imports()
        {
            using var source = CreateSource(3, idx => [(idx + 1) % 3]);
            var document = new PdfDocument();
            document.AddPage(source.Pages[0]);

            // Page 2 was already cloned because of the links, but its annotations array was not yet used for a new page.
            var annotation = new PdfDictionary(source);
            source.Internals.AddObject(annotation);
            annotation.Elements["/Marker"] = new PdfInteger(42);
            source.Pages[2].Elements["/Annots"] = new PdfArray(source, annotation.Reference!);
            var objectCount = document.Internals.GetAllObjects().Length;
            document.AddPage(source.Pages[1]);

            // All objects reachable from page 1 are visited again, including the new annotation.
            document.Internals.GetAllObjects().Skip(objectCount).OfType<PdfDictionary>()
                .Should().Contain(x => x.Elements.GetInteger("/Marker") == 42);

            document.AddPage(source.Pages[2]);
            document.Pages[2].Elements.GetArray("/Annots")!.Elements.GetDictionary(0)!.Elements.GetInteger("/Marker").Should().Be(42);
            CheckReferences(document);
        }

        static PdfReference GetDestination(PdfDocument document, int page, int link)
            => (PdfReference)document.Pages[page].Elements.GetArray("/Annots")!.Elements.GetDictionary(link)!
                .Elements.GetArray("/Dest")!.Elements[0];

        static void CheckReferences(PdfDocument document)
        {
            foreach (var reference in document.Internals.GetClosure(document.Internals.Catalog).Select(x => x.Reference))
                document.Internals.GetObject(reference!.ObjectID).Should().BeSameAs(reference.Value);
        }

        static PdfDocument CreateSource(int count, Func<int, int[]> getLinks)
        {
            var document = new PdfDocument();
            for (int idx = 0; idx < count; idx++)
                document.AddPage().Width = XUnit.FromPoint(100 + idx);
            for (int idx = 0; idx < count; idx++)
            {
                foreach (var destination in getLinks(idx))
                    document.Pages[idx].AddDocumentLink(new PdfRectangle(new XRect(0, 0, 10, 10)), destination + 1);
            }
            var stream = new MemoryStream();
            document.Save(stream, false);
            return PdfReader.Open(stream, PdfDocumentOpenMode.Import);
        }
    }
}
