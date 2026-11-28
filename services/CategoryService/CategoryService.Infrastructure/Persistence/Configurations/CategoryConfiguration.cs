using CategoryService.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CategoryService.Infrastructure.Persistence.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(category => category.Id);
        builder.Property(category => category.Id).ValueGeneratedNever();
        builder.Property(category => category.Name)
            .IsRequired()
            .HasMaxLength(100)
            .UseCollation("NOCASE");
        builder.HasIndex(category => category.Name).IsUnique();
        builder.Property(category => category.Description).HasMaxLength(500);
        builder.Property(category => category.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(category => category.CreatedAtUtc).IsRequired();
        builder.Property(category => category.UpdatedAtUtc);
    }
}
