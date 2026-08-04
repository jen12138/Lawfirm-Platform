using System.Security.Claims;
using LawFirm.Domain.Entities;
using LawFirm.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LawFirm.Infrastructure.Persistence;

public sealed class LawFirmDbContext : DbContext
{

    public LawFirmDbContext(DbContextOptions<LawFirmDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ClientContact> ClientContacts => Set<ClientContact>();
    public DbSet<Matter> Matters => Set<Matter>();
    public DbSet<LegalTask> LegalTasks => Set<LegalTask>();
    public DbSet<Deadline> Deadlines => Set<Deadline>();
    public DbSet<LegalDocument> LegalDocuments => Set<LegalDocument>();

    private static readonly DateTimeOffset SeedDate = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Clients");
            entity.HasKey(c => c.Id);

            entity.Property(c => c.ClientCode).HasMaxLength(30).IsRequired();
            entity.HasIndex(c => c.ClientCode).IsUnique();

            entity.Property(c => c.ClientType).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(c => c.Status).HasConversion<string>().HasMaxLength(30).IsRequired();

            entity.Property(c => c.FirstName).HasMaxLength(100);
            entity.Property(c => c.LastName).HasMaxLength(100);
            entity.Property(c => c.PreferredName).HasMaxLength(100);
            entity.Property(c => c.OrganizationName).HasMaxLength(200);
            entity.Property(c => c.TradingName).HasMaxLength(200);
            entity.Property(c => c.CompanyNumber).HasMaxLength(50);

            entity.Property(c => c.Email).HasMaxLength(256);
            entity.Property(c => c.Phone).HasMaxLength(50);

            entity.Property(c => c.AddressLine1).HasMaxLength(200);
            entity.Property(c => c.AddressLine2).HasMaxLength(200);
            entity.Property(c => c.City).HasMaxLength(100);
            entity.Property(c => c.State).HasMaxLength(100);
            entity.Property(c => c.Postcode).HasMaxLength(20);
            entity.Property(c => c.Country).HasMaxLength(100);

            entity.Property(c => c.InternalNotesSummary).HasMaxLength(1000);

            entity.Property(c => c.CreatedBy).HasMaxLength(100).IsRequired();
            entity.Property(c => c.UpdatedBy).HasMaxLength(100);

            entity.HasIndex(c => c.Status);
            entity.HasIndex(c => c.IsArchived);

            entity.HasMany(c => c.Contacts)
                .WithOne()
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Navigation(c => c.Contacts)
                .HasField("_contacts")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            entity.HasData(
                new
                {
                    Id = 1, ClientCode = "CLI-2026-000001",
                    ClientType = ClientType.Organization, Status = ClientStatus.ActiveClient,
                    OrganizationName = "Acme Holdings Pty Ltd", TradingName = "Acme",
                    CompanyNumber = "12 345 678 901", Email = "legal@acme.example",
                    Phone = "+61 2 5550 1000", City = "Sydney", State = "NSW", Country = "Australia",
                    IsArchived = false, CreatedAt = SeedDate, CreatedBy = "system"
                },
                new
                {
                    Id = 2, ClientCode = "CLI-2026-000002",
                    ClientType = ClientType.Individual, Status = ClientStatus.ActiveClient,
                    FirstName = "John", LastName = "Smith", Email = "john.smith@example.com",
                    Phone = "+61 400 111 222", City = "Melbourne", State = "VIC", Country = "Australia",
                    IsArchived = false, CreatedAt = SeedDate, CreatedBy = "system"
                },
                new
                {
                    Id = 3, ClientCode = "CLI-2026-000003",
                    ClientType = ClientType.Individual, Status = ClientStatus.NewIntake,
                    FirstName = "Maria", LastName = "Nguyen", Email = "maria.nguyen@example.com",
                    IsArchived = false, CreatedAt = SeedDate, CreatedBy = "system"
                });
        });

        modelBuilder.Entity<ClientContact>(entity =>
        {
            entity.ToTable("ClientContacts");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
            entity.Property(x => x.RelationshipType).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(256);
            entity.Property(x => x.Phone).HasMaxLength(50);
            entity.Property(x => x.Company).HasMaxLength(200);
            entity.Property(x => x.Notes).HasMaxLength(1000);

            entity.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
            entity.Property(x => x.UpdatedBy).HasMaxLength(100);

            entity.HasIndex(x => x.ClientId);

            entity.HasData(new
            {
                Id = 1, ClientId = 2,
                Name = "Jane Director", RelationshipType = "Director",
                Email = "jane@acme.example", Phone = "+61 400 000 001", Company = "Acme Holdings",
                IsActive = true, CreatedAt = SeedDate, CreatedBy = "system"
            });
        });

        modelBuilder.Entity<Matter>(entity =>
        {
            entity.ToTable("Matters");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.MatterCode).HasMaxLength(30).IsRequired();
            entity.HasIndex(x => x.MatterCode).IsUnique();
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.MatterType).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(x => x.ResponsibleLawyer).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(2000);
            entity.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
            entity.Property(x => x.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(x => x.ClientId);
            entity.HasIndex(x => x.Status);
            entity.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new
                {
                    Id = 1, MatterCode = "MAT-2026-000001", ClientId = 1,
                    Title = "Commercial lease review", MatterType = MatterType.Commercial,
                    Status = MatterStatus.Open, ResponsibleLawyer = "Sarah Woodland",
                    OpenedOn = new DateOnly(2026, 1, 8), Description = "Review and negotiate lease renewal terms.",
                    CreatedAt = SeedDate, CreatedBy = "system"
                },
                new
                {
                    Id = 2, MatterCode = "MAT-2026-000002", ClientId = 2,
                    Title = "Property purchase conveyancing", MatterType = MatterType.Property,
                    Status = MatterStatus.OnHold, ResponsibleLawyer = "Daniel Lee",
                    OpenedOn = new DateOnly(2026, 1, 14), Description = "Residential purchase file awaiting finance approval.",
                    CreatedAt = SeedDate, CreatedBy = "system"
                });
        });

        modelBuilder.Entity<LegalTask>(entity =>
        {
            entity.ToTable("LegalTasks");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(2000);
            entity.Property(x => x.AssignedTo).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Priority).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
            entity.Property(x => x.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(x => x.MatterId);
            entity.HasIndex(x => x.Status);
            entity.HasOne<Matter>().WithMany().HasForeignKey(x => x.MatterId).OnDelete(DeleteBehavior.Cascade);

            entity.HasData(
                new
                {
                    Id = 1, MatterId = 1, Title = "Review lease draft",
                    Description = "Check rent review, make-good, and option clauses.",
                    AssignedTo = "Sarah Woodland", Priority = LegalTaskPriority.High,
                    Status = LegalTaskStatus.InProgress, DueDate = new DateOnly(2026, 8, 9),
                    CreatedAt = SeedDate, CreatedBy = "system"
                },
                new
                {
                    Id = 2, MatterId = 2, Title = "Request contract amendments",
                    Description = "Send special conditions to vendor solicitor.",
                    AssignedTo = "Daniel Lee", Priority = LegalTaskPriority.Normal,
                    Status = LegalTaskStatus.Todo, DueDate = new DateOnly(2026, 8, 12),
                    CreatedAt = SeedDate, CreatedBy = "system"
                });
        });

        modelBuilder.Entity<Deadline>(entity =>
        {
            entity.ToTable("Deadlines");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(x => x.Jurisdiction).HasMaxLength(120);
            entity.Property(x => x.Notes).HasMaxLength(2000);
            entity.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
            entity.Property(x => x.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(x => x.MatterId);
            entity.HasIndex(x => x.DueDate);
            entity.HasOne<Matter>().WithMany().HasForeignKey(x => x.MatterId).OnDelete(DeleteBehavior.Cascade);

            entity.HasData(
                new
                {
                    Id = 1, MatterId = 1, Title = "Client comments due",
                    Status = DeadlineStatus.DueSoon, DueDate = new DateOnly(2026, 8, 7),
                    Jurisdiction = "NSW", IsCritical = true, Notes = "Confirm instructions before negotiation call.",
                    CreatedAt = SeedDate, CreatedBy = "system"
                },
                new
                {
                    Id = 2, MatterId = 2, Title = "Cooling-off period review",
                    Status = DeadlineStatus.Upcoming, DueDate = new DateOnly(2026, 8, 16),
                    Jurisdiction = "VIC", IsCritical = true, Notes = "Check finance condition and settlement timeline.",
                    CreatedAt = SeedDate, CreatedBy = "system"
                });
        });

        modelBuilder.Entity<LegalDocument>(entity =>
        {
            entity.ToTable("LegalDocuments");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.DocumentType).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(x => x.StorageReference).HasMaxLength(500);
            entity.Property(x => x.Notes).HasMaxLength(2000);
            entity.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
            entity.Property(x => x.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(x => x.MatterId);
            entity.HasIndex(x => x.Status);
            entity.HasOne<Matter>().WithMany().HasForeignKey(x => x.MatterId).OnDelete(DeleteBehavior.Cascade);

            entity.HasData(
                new
                {
                    Id = 1, MatterId = 1, Title = "Lease review memo",
                    DocumentType = "Advice memo", Status = DocumentStatus.Review,
                    StorageReference = "demo/lease-review-memo.pdf", Notes = "Draft advice for partner review.",
                    CreatedAt = SeedDate, CreatedBy = "system"
                },
                new
                {
                    Id = 2, MatterId = 2, Title = "Contract of sale",
                    DocumentType = "Contract", Status = DocumentStatus.Final,
                    StorageReference = "demo/contract-of-sale.pdf", Notes = "Executed copy received from agent.",
                    CreatedAt = SeedDate, CreatedBy = "system"
                });
        });

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void StampAuditFields()
    {
        var now = DateTimeOffset.UtcNow;
        const string user = "system";

        foreach (var entry in ChangeTracker.Entries<Client>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.CreatedBy = user;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedBy = user;
            }
        }

        foreach (var entry in ChangeTracker.Entries<ClientContact>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.CreatedBy = user;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedBy = user;
            }
        }

        foreach (var entry in ChangeTracker.Entries<Matter>())
            Stamp(entry, now, user);

        foreach (var entry in ChangeTracker.Entries<LegalTask>())
            Stamp(entry, now, user);

        foreach (var entry in ChangeTracker.Entries<Deadline>())
            Stamp(entry, now, user);

        foreach (var entry in ChangeTracker.Entries<LegalDocument>())
            Stamp(entry, now, user);
    }

    private static void Stamp<T>(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<T> entry, DateTimeOffset now, string user)
        where T : class
    {
        if (entry.State == EntityState.Added)
        {
            entry.Property("CreatedAt").CurrentValue = now;
            entry.Property("CreatedBy").CurrentValue = user;
        }
        else if (entry.State == EntityState.Modified)
        {
            entry.Property("UpdatedAt").CurrentValue = now;
            entry.Property("UpdatedBy").CurrentValue = user;
        }
    }

}
