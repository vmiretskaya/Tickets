using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace Tickets.FileAccess
{
    public class DocumentsFromPdfReader : IDocumentReader
    {
        public IEnumerable<string> Read(string directory)
        {
            foreach (var filePath in Directory.GetFiles(directory, "*.pdf"))
            {
                using PdfDocument document = PdfDocument.Open(filePath);

                Page page = document.GetPage(1);
                yield return page.Text;
            }
        }
    }
}
