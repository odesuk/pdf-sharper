// PDFSharper - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.IO;
using System.Text;
using FluentAssertions;
using PDFSharper.Pdf;
using PDFSharper.Pdf.Advanced;
using PDFSharper.Pdf.IO;
using Xunit;

namespace PDFSharper.Tests.IO
{
    [Collection("PDFSharper")]
    public class ObjectStreamTests
    {
        [Fact]
        public void Read_objects_from_several_object_streams()
        {
            var pdf = CreatePdf(
                "<</Type/Catalog/Pages 2 0 R/A 20 0 R/B 21 0 R/C 30 0 R>>",
                (10, null, [(20, "<</V 20>>"), (21, "<</V 21>>")]),
                (11, null, [(30, "<</V 30>>")]));

            var document = PdfReader.Open(new MemoryStream(pdf), PdfDocumentOpenMode.Modify);

            GetValue(document, "/A").Should().Be(20);
            GetValue(document, "/B").Should().Be(21);
            GetValue(document, "/C").Should().Be(30);
        }

        [Fact]
        public void First_loaded_object_stream_wins_for_duplicate_object_ID()
        {
            // The cross-reference stream assigns object 20 to object stream 11, which is therefore loaded first.
            var pdf = CreatePdf(
                "<</Type/Catalog/Pages 2 0 R/A 20 0 R/B 21 0 R>>",
                (10, null, [(20, "<</V 1>>"), (21, "<</V 21>>")]),
                (11, null, [(20, "<</V 2>>")]));

            var document = PdfReader.Open(new MemoryStream(pdf), PdfDocumentOpenMode.Modify);

            GetValue(document, "/A").Should().Be(2);
            GetValue(document, "/B").Should().Be(21);
        }

        [Fact]
        public void Object_stream_with_length_in_later_object_stream_is_retried()
        {
            // The length of object stream 10 is object 30, which resides in object stream 11.
            var pdf = CreatePdf(
                "<</Type/Catalog/Pages 2 0 R/A 20 0 R>>",
                (10, 30, [(20, "<</V 20>>")]),
                (11, null, [(30, "12")]));

            var document = PdfReader.Open(new MemoryStream(pdf), PdfDocumentOpenMode.Modify);

            GetValue(document, "/A").Should().Be(20);
        }

        [Fact]
        public void Missing_compressed_object_throws()
        {
            var pdf = CreatePdf(
                "<</Type/Catalog/Pages 2 0 R/A 20 0 R>>",
                (10, null, [(20, "<</V 20>>")]));
            var document = PdfReader.Open(new MemoryStream(pdf), PdfDocumentOpenMode.Modify);
            var parser = new Parser(document, new PdfReaderOptions(), null);

            // Position -1 indicates a compressed object.
            var action = () => parser.ReadIndirectObject(new PdfReference(new PdfObjectID(999), -1), null);

            action.Should().Throw<PdfReaderException>();
        }

        static int GetValue(PdfDocument document, string key)
            => document.Internals.Catalog.Elements.GetDictionary(key)!.Elements.GetInteger("/V");

        /// <summary>
        /// Creates a one-page PDF file with the specified object streams and a cross-reference stream.
        /// If LengthID is set, the length of the object stream is an indirect reference to that object.
        /// </summary>
        static byte[] CreatePdf(string catalog, params (int ID, int? LengthID, (int ID, string Body)[] Objects)[] objectStreams)
        {
            const int xrefID = 40;
            var pdf = new StringBuilder("%PDF-1.5\n");
            var entries = new (int Type, int Field2, int Field3)[xrefID + 1];

            AddObject(1, catalog);
            AddObject(2, "<</Type/Pages/Kids[3 0 R]/Count 1>>");
            AddObject(3, "<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]>>");
            AddObject(4, "<</Producer(Test)>>");
            foreach (var (id, lengthID, objects) in objectStreams)
            {
                var header = "";
                var body = "";
                for (int idx = 0; idx < objects.Length; idx++)
                {
                    header += $"{objects[idx].ID} {body.Length} ";
                    body += objects[idx].Body + "\n";
                    entries[objects[idx].ID] = (2, id, idx);
                }
                var data = header + body;
                var length = lengthID == null ? data.Length.ToString() : $"{lengthID} 0 R";
                AddObject(id, $"<</Type/ObjStm/N {objects.Length}/First {header.Length}/Length {length}>>\nstream\n{data}\nendstream");
            }

            var startXRef = pdf.Length;
            entries[xrefID] = (1, startXRef, 0);
            var table = new StringBuilder();
            foreach (var (type, field2, field3) in entries)
                table.Append($"{type:X2}{field2:X4}{field3:X2}\n");
            table.Append('>');
            pdf.Append($"{xrefID} 0 obj\n<</Type/XRef/Size {xrefID + 1}/W[1 2 1]/Root 1 0 R/Info 4 0 R/Filter/ASCIIHexDecode/Length {table.Length}>>\n" +
                       $"stream\n{table}\nendstream\nendobj\nstartxref\n{startXRef}\n%%EOF\n");
            return Encoding.ASCII.GetBytes(pdf.ToString());

            void AddObject(int id, string body)
            {
                entries[id] = (1, pdf.Length, 0);
                pdf.Append($"{id} 0 obj\n{body}\nendobj\n");
            }
        }
    }
}
