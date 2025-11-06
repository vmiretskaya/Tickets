using Tickets.TicketsAggregator;
using Tickets.FileAccess;
const string TicketsFolder = @"/Users/viktoriia.miretska/Projects/Tickets/TicketsData";

try
{
    var ticketsAggregator = new TicketsAggregator(TicketsFolder,
        new FileWriter(),
        new DocumentsFromPdfReader());
    ticketsAggregator.Run();
}
catch (Exception ex)
{
    System.Console.WriteLine("Exception " + ex.Message);
}
