using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AISupportWebApp.Models
{
    [Table("tbltickets")]
    public class Ticket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TicketID { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [ForeignKey(nameof(Category))]
        public int CategoryID { get; set; }
        public Category? Category { get; set; }

        [ForeignKey(nameof(Status))]
        public int StatusID { get; set; }
        public Status? Status { get; set; }


        [MaxLength(450)]
        public string? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        [MaxLength(450)]
        public string? ResolvedBy { get; set; }

        public DateTime? ResolvedDate { get; set; }

        [MaxLength(450)]
        public string? AssignedTo { get; set; }
    }
}
