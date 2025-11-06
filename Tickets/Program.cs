using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

const string TicketsFolder = @"/Users/viktoriia.miretska/Projects/Tickets/TicketsData/";

try
{
    var ticketsAggregator = new TicketsAggregator(TicketsFolder);
    ticketsAggregator.Run();
}
catch (Exception ex)
{
    System.Console.WriteLine("bla Exception " + ex.Message);
}

public class TicketsAggregator
{
    private readonly string _ticketsFolder;

    public TicketsAggregator(string ticketsFolder)
    {
        _ticketsFolder = ticketsFolder;
    }

    public void Run()
    {
        foreach (var filePath in Directory.GetFiles(_ticketsFolder, "*.pdf"))
        {
            using (PdfDocument document = PdfDocument.Open(filePath))
            {

                Page page = document.GetPage(1);
                string text = page.Text;
            }
        }
    }
}
