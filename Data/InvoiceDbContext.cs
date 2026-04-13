using Microsoft.EntityFrameworkCore;
using InvoiceAppApi.Models;

namespace InvoiceAppApi.Data;

public class InvoiceDbContext : DbContext
{
    public InvoiceDbContext(DbContextOptions<InvoiceDbContext> options) : base(options)
    {
    }

    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceItem> InvoiceItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Invoice entity
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ClientName).IsRequired();
            entity.Property(e => e.ClientCompany).IsRequired();
            entity.Property(e => e.InvoiceNumber).IsRequired();
            entity.Property(e => e.Status).HasDefaultValue("Pending");
            entity.HasMany(e => e.Items)
                .WithOne(i => i.Invoice)
                .HasForeignKey(i => i.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure InvoiceItem entity
        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).IsRequired();
            entity.HasOne(e => e.Invoice)
                .WithMany(i => i.Items)
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed sample data
        modelBuilder.Entity<Invoice>().HasData(
            new Invoice
            {
                Id = 1,
                ClientName = "John Smith",
                ClientCompany = "Smith & Associates",
                InvoiceNumber = "INV-001",
                Date = new DateTime(2026, 3, 15),
                DueDate = new DateTime(2026, 4, 15),
                Status = "Sent",
                Total = 2400m
            },
            new Invoice
            {
                Id = 2,
                ClientName = "Jane Doe",
                ClientCompany = "Doe Legal Services",
                InvoiceNumber = "INV-002",
                Date = new DateTime(2026, 3, 20),
                DueDate = new DateTime(2026, 4, 20),
                Status = "Pending",
                Total = 3600m
            },
            new Invoice
            {
                Id = 3,
                ClientName = "Robert Johnson",
                ClientCompany = "Johnson Corp",
                InvoiceNumber = "INV-003",
                Date = new DateTime(2026, 2, 28),
                DueDate = new DateTime(2026, 3, 28),
                Status = "Paid",
                Total = 1800m
            },
            new Invoice
            {
                Id = 4,
                ClientName = "Maria Garcia",
                ClientCompany = "Garcia Consulting",
                InvoiceNumber = "INV-004",
                Date = new DateTime(2026, 1, 10),
                DueDate = new DateTime(2026, 2, 10),
                Status = "Overdue",
                Total = 2100m
            },
            new Invoice
            {
                Id = 5,
                ClientName = "Michael Chen",
                ClientCompany = "Chen Industries",
                InvoiceNumber = "INV-005",
                Date = new DateTime(2026, 4, 1),
                DueDate = new DateTime(2026, 5, 1),
                Status = "Sent",
                Total = 4200m
            }
        );

        // Seed sample invoice items
        modelBuilder.Entity<InvoiceItem>().HasData(
            // Invoice 1 items
            new InvoiceItem { Id = 1, InvoiceId = 1, Date = new DateTime(2026, 3, 10), Description = "Legal consultation", Hours = 4, Rate = 300m, Amount = 1200m },
            new InvoiceItem { Id = 2, InvoiceId = 1, Date = new DateTime(2026, 3, 12), Description = "Contract review", Hours = 4, Rate = 300m, Amount = 1200m },

            // Invoice 2 items
            new InvoiceItem { Id = 3, InvoiceId = 2, Date = new DateTime(2026, 3, 15), Description = "Initial consultation", Hours = 3, Rate = 350m, Amount = 1050m },
            new InvoiceItem { Id = 4, InvoiceId = 2, Date = new DateTime(2026, 3, 18), Description = "Documentation preparation", Hours = 4, Rate = 350m, Amount = 1400m },
            new InvoiceItem { Id = 5, InvoiceId = 2, Date = new DateTime(2026, 3, 20), Description = "Client meeting", Hours = 2, Rate = 350m, Amount = 700m },

            // Invoice 3 items
            new InvoiceItem { Id = 6, InvoiceId = 3, Date = new DateTime(2026, 2, 25), Description = "Legal research", Hours = 6, Rate = 300m, Amount = 1800m },

            // Invoice 4 items
            new InvoiceItem { Id = 7, InvoiceId = 4, Date = new DateTime(2026, 1, 5), Description = "Case analysis", Hours = 7, Rate = 300m, Amount = 2100m },

            // Invoice 5 items
            new InvoiceItem { Id = 8, InvoiceId = 5, Date = new DateTime(2026, 3, 25), Description = "Corporate compliance", Hours = 5, Rate = 400m, Amount = 2000m },
            new InvoiceItem { Id = 9, InvoiceId = 5, Date = new DateTime(2026, 3, 28), Description = "Legal advisory", Hours = 5, Rate = 400m, Amount = 2000m }
        );
    }
}
