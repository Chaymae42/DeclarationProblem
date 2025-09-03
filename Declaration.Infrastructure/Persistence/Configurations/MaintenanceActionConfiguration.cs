// src/Infrastructure/Declaration.Infrastructure/Persistence/Configurations/MaintenanceActionConfiguration.cs
using Declaration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Declaration.Infrastructure.Persistence.Configurations;

public class MaintenanceActionConfiguration : IEntityTypeConfiguration<MaintenanceAction>
{
    public void Configure(EntityTypeBuilder<MaintenanceAction> builder)
    {
        builder.ToTable("MaintenanceAction");
        builder.HasKey(x => x.Id);

        // FKs
        builder.HasOne(x => x.Declaration)
            .WithMany(d => d.Actions)
            .HasForeignKey(x => x.DeclarationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.DefectType)
            .WithMany()
            .HasForeignKey(x => x.DefectTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        // TimeOnly converters
        var timeNullable = new ValueConverter<TimeOnly?, TimeSpan?>(
           t => t.HasValue ? t.Value.ToTimeSpan() : (TimeSpan?)null,
           ts => ts.HasValue ? TimeOnly.FromTimeSpan(ts.Value) : (TimeOnly?)null
       );
        builder.Property(x => x.RepairTime)
                   .HasConversion(timeNullable)
                   .HasColumnType("time")
                   .HasDefaultValueSql("GETUTCDATE()"); // Valeur par défaut UTC

        builder.Property(x => x.EndTime)
            .HasConversion(timeNullable)
            .HasColumnType("time")
            .HasDefaultValueSql("GETUTCDATE()"); // Valeur par défaut UTC

        // Configuration pour TotalMinutes
        builder.Property(x => x.TotalMinutes)
            .HasColumnType("float")
            .IsRequired(false);

        // longueurs
        builder.Property(x => x.TmpNumber).HasMaxLength(50);
        builder.Property(x => x.TmpCode).HasMaxLength(50);
        builder.Property(x => x.ProblemType).HasMaxLength(100);
        builder.Property(x => x.Cavities).HasMaxLength(100);
        builder.Property(x => x.SonProblemChanged).HasMaxLength(100);
        builder.Property(x => x.Comments).HasMaxLength(500);
    }
}
