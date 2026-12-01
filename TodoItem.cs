using System.Security.Cryptography.X509Certificates;

namespace TodoWebApi
{
    public class TodoItem
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public bool IsComplete { get; set; }
    }
}
