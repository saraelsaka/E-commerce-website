using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Voltix.Data.Entities;

namespace Voltix.Data.Configurations;

public class HomeSectionConfiguration : IEntityTypeConfiguration<HomeSection>
{
    public void Configure(EntityTypeBuilder<HomeSection> builder)
    {
        builder.ToTable("HomeSections");
        builder.HasKey(s => s.SectionId);
        builder.Property(s => s.SectionId).ValueGeneratedNever();
        builder.Property(s => s.Code).HasMaxLength(30).IsRequired();
        builder.Property(s => s.Title).HasMaxLength(60).IsRequired();
        builder.Property(s => s.LinkText).HasMaxLength(40);
        builder.Property(s => s.SortOrder).HasDefaultValue(1);
        builder.HasIndex(s => s.Code).IsUnique();
    }
}

public class HomeSectionItemConfiguration : IEntityTypeConfiguration<HomeSectionItem>
{
    public void Configure(EntityTypeBuilder<HomeSectionItem> builder)
    {
        builder.ToTable("HomeSectionItems");
        builder.HasKey(i => new { i.SectionId, i.ProductId });
        builder.HasIndex(i => new { i.SectionId, i.SortOrder }).IsUnique();

        builder.HasOne(i => i.HomeSection)
               .WithMany(s => s.Items)
               .HasForeignKey(i => i.SectionId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Product)
               .WithMany(p => p.HomeSectionItems)
               .HasForeignKey(i => i.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
