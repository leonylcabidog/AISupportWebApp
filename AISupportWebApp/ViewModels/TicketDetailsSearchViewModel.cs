using AISupportWebApp.Models;
using Azure.Search.Documents;
using Azure.Search.Documents.Models;

namespace AISupportWebApp.ViewModels
{
    public class TicketDetailsSearchViewModel
    {
        public TicketDetailsViewModel TicketDetails { get; set; } = null!;
        public SearchResults<KnowledgeBaseIndex>? SearchResults { get; set; }
        public string? Query { get; set; }
    }
}
