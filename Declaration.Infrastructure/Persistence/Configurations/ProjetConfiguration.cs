using Declaration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Declaration.Infrastructure.Configurations;

public class ProjetConfiguration : IEntityTypeConfiguration<Projet>
{
    public void Configure(EntityTypeBuilder<Projet> builder)
    {
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.IsDisabled)
            .HasDefaultValue(false);

        // Index unique sur le nom
        builder.HasIndex(x => x.Name)
            .IsUnique();
    }
}
