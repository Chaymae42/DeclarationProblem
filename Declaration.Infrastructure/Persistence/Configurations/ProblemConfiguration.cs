// src/Infrastructure/Declaration.Infrastructure/Persistence/Configurations/ProblemConfiguration.cs
using Declaration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Declaration.Infrastructure.Persistence.Configurations;

public class ProblemConfiguration : IEntityTypeConfiguration<Problem>
{
    public void Configure(EntityTypeBuilder<Problem> builder)
    {
        builder.Property(p => p.NameProb)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(p => p.IsDisabled).HasDefaultValue(false);

        // filtre global => on ne lit JAMAIS les disabled par défaut
        builder.HasQueryFilter(p => !p.IsDisabled);


    }
}
