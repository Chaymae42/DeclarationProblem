// src/Infrastructure/Declaration.Infrastructure/Configurations/TraceabilityHeaderConfiguration.cs
using Declaration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Declaration.Infrastructure.Configurations;

public class TraceabilityHeaderConfiguration : IEntityTypeConfiguration<TraceabilityHeader>
{
    public void Configure(EntityTypeBuilder<TraceabilityHeader> builder)
    {
        builder.ToTable("TraceabilityHeader");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TerminalsVerification)
            .HasMaxLength(3);

        builder.HasOne(x => x.Declaration)
            .WithMany()
            .HasForeignKey(x => x.DeclarationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Person)
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Details)
            .WithOne(d => d.TraceabilityHeader)
            .HasForeignKey(d => d.TraceabilityHeaderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
