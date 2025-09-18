// src/Infrastructure/Declaration.Infrastructure/Persistence/ApplicationDbContext.cs
using Declaration.Domain.Entities;

using Microsoft.EntityFrameworkCore;


namespace Declaration.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<Person> Persons { get; set; }
    public DbSet<Line> Lines { get; set; }
    public DbSet<DefectType> DefectTypes { get; set; }
    public DbSet<Problem> Problems { get; set; }
    public DbSet<DeclarationEntity> Declarations { get; set; }
    public DbSet<MaintenanceAction> MaintenanceActions { get; set; }
    public DbSet<TraceabilityHeader> TraceabilityHeaders { get; set; }
    public DbSet<TraceabilityDetail> TraceabilityDetails { get; set; }
    public DbSet<Station> Stations { get; set; }
    public DbSet<Projet> Projets { get; set; }


    public DbSet<Notification> Notifications { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Charger toutes les configurations de l’assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);


        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<DeclarationEntity>()
                    .Property(d => d.Status)
                    .HasDefaultValue(0);
    }
}