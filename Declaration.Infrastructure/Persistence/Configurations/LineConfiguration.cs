using Declaration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Declaration.Infrastructure.Configurations;

public class LineConfiguration : IEntityTypeConfiguration<Line>
{
    public void Configure(EntityTypeBuilder<Line> builder)
    {
        builder.Property(x => x.NameLine)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.TeamLeader)
            .HasMaxLength(100);

        builder.Property(x => x.Customer)
            .HasMaxLength(100);

        builder.Property(x => x.IsDisabled).HasDefaultValue(false);

    }
}
