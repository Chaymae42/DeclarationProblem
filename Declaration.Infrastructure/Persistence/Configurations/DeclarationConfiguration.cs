// src/Infrastructure/Declaration.Infrastructure/Persistence/Configurations/DeclarationConfiguration.cs
using Declaration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;


namespace Declaration.Infrastructure.Persistence.Configurations;

public class DeclarationConfiguration : IEntityTypeConfiguration<DeclarationEntity>
{

    public void Configure(EntityTypeBuilder<DeclarationEntity> builder)
    {


        builder.ToTable("Declaration");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.IsDisabled).HasDefaultValue(false);
        builder.Property(x => x.TeamLeader).HasMaxLength(150);
        builder.Property(x => x.ProblemName).HasMaxLength(150);
        
        // Configuration pour les champs datetime avec valeur par défaut SQL Server
        builder.Property(x => x.DeclarationDate)
            .HasDefaultValueSql("GETUTCDATE()"); // Utiliser l'heure UTC de SQL Server



        // --- TimeOnly mapping on SQL 'time' ---
        var timeOnlyConverter = new ValueConverter<TimeOnly, TimeSpan>(
            t => t.ToTimeSpan(),
            ts => TimeOnly.FromTimeSpan(ts)
        );
        builder.Property(x => x.StartDowntime)
           .HasConversion(timeOnlyConverter)
           .HasColumnType("time")        // SQL Server: 'time'; PostgreSQL: 'time'
           .IsRequired(false)        // Nullable car TimeOnly?
           .HasDefaultValueSql("GETUTCDATE()"); // Valeur par défaut UTC




        builder.HasOne(x => x.Person)
            .WithMany(p => p.Declarations)
            .HasForeignKey(x => x.PersonId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(x => x.Line)
            .WithMany() // ou .WithMany(l => l.Declarations) si tu as la collection
            .HasForeignKey(x => x.LineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Problem)                   //  relation vers Problem
            .WithMany()                            // ou .WithMany(p => p.Declarations) si tu as la collection
            .HasForeignKey(x => x.ProblemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
