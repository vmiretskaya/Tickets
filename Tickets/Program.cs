using Tickets.TicketsAggregator;

const string TicketsFolder = @"/Users/viktoriia.miretska/Projects/Tickets/TicketsData";

try
{
    var ticketsAggregator = new TicketsAggregator(TicketsFolder);
    ticketsAggregator.Run();
}
catch (Exception ex)
{
    System.Console.WriteLine("Exception " + ex.Message);
}
