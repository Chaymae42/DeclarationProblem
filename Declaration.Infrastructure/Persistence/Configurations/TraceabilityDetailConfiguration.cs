// src/Infrastructure/Declaration.Infrastructure/Configurations/TraceabilityDetailConfiguration.cs
using Declaration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Declaration.Infrastructure.Configurations;

public class TraceabilityDetailConfiguration : IEntityTypeConfiguration<TraceabilityDetail>
{
    public void Configure(EntityTypeBuilder<TraceabilityDetail> builder)
    {
        builder.ToTable("TraceabilityDetail");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BundlesBefore).HasMaxLength(100);
        builder.Property(x => x.BundlesAfter).HasMaxLength(100);

        builder.HasOne(x => x.TraceabilityHeader)
            .WithMany(h => h.Details)
            .HasForeignKey(x => x.TraceabilityHeaderId)
            .OnDelete(DeleteBehavior.Cascade);
    }



}
