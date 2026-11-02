using AISupportWebApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AISupportWebApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Ticket> Tickets { get; set; } = null!;
        public DbSet<Status> Statuses { get; set; } = null!;

        public DbSet<AppUser> AppUsers { get; set; } = null!;
        public DbSet<KnowledgeBase> KnowledgeBases { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ensure mappings match your attributes (optional but explicit)
            modelBuilder.Entity<Category>().ToTable("tblcategory");
            modelBuilder.Entity<Ticket>().ToTable("tbltickets");
            modelBuilder.Entity<Status>().ToTable("tblstatus");
            modelBuilder.Entity<KnowledgeBase>().ToTable("tblknowledgebase");
            modelBuilder.Entity<KnowledgeBase>(b =>
            {
                b.HasKey(k => k.KnowledgeBaseID);
                b.Property(k => k.Title).HasMaxLength(200).IsRequired();
                b.Property(k => k.Summary).HasMaxLength(1000);
                b.Property(k => k.Tags).HasMaxLength(250);
                b.Property(k => k.CreatedBy).HasMaxLength(450);
                // optional: add an index for CreatedDate or IsPublished for faster queries
                b.HasIndex(k => k.CreatedDate);
                b.HasIndex(k => k.IsPublished);
            });

            // Optional: set server-side default for CreatedDate when using SQL Server.
            // Remove or change this if using a different provider.
            modelBuilder.Entity<Ticket>()
                .Property(t => t.CreatedDate)
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
