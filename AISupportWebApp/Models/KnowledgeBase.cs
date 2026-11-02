using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AISupportWebApp.Models
{
    [Table("tblknowledgebase")]
    public class KnowledgeBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KnowledgeBaseID { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        // Short summarized version of the ticket issue (good for indexing / preview)
        [MaxLength(1000)]
        public string? Summary { get; set; }

        // Full resolution / answer text
        public string? Resolution { get; set; }

        // Optional link back to the ticket (nullable)
        [ForeignKey(nameof(SourceTicket))]
        public int? SourceTicketID { get; set; }
        public Ticket? SourceTicket { get; set; }

        // Tags (comma separated) to help with filtering / indexing
        [MaxLength(250)]
        public string? Tags { get; set; }

        [MaxLength(450)]
        public string? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Whether this KB entry is public/approved for search vs. draft
        public bool IsPublished { get; set; } = false;
    }
}
