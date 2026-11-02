using AISupportWebApp.Models;

namespace AISupportWebApp.ViewModels
{
    public class TicketDetailsViewModel
    {
        public Ticket Ticket { get; set; } = null!;
        public AppUser? AssignedToUser { get; set; }
        public AppUser? CreatedByUser { get; set; }
        public AppUser? ResolvedByUser { get; set; }
    }
}
