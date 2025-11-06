namespace Tickets.FileAccess
{
    public interface IDocumentReader
    {
        public IEnumerable<string> Read(string directory);
    }
}
