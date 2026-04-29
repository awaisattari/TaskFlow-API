using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> b)
    {
        b.HasKey(c => c.Id);
        b.Property(c => c.Name).IsRequired().HasMaxLength(80);
        b.Property(c => c.Color).HasMaxLength(7);
        b.Property(c => c.OwnerId).IsRequired();
        b.HasIndex(c => new { c.OwnerId, c.Name }).IsUnique();
    }
}
