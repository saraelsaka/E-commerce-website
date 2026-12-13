using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Voltix.Data.Entities;

namespace Voltix.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(c => c.CategoryId);
        builder.Property(c => c.Name).HasMaxLength(60).IsRequired();
        builder.Property(c => c.Slug).HasMaxLength(80).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(200);
        builder.Property(c => c.ShowInMenu).HasDefaultValue(true);
        builder.Property(c => c.SortOrder).HasDefaultValue(0);
        builder.HasIndex(c => c.Name).IsUnique();
        builder.HasIndex(c => c.Slug).IsUnique();
    }
}

public class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ToTable("Brands");
        builder.HasKey(b => b.BrandId);
        builder.Property(b => b.Name).HasMaxLength(60).IsRequired();
        builder.Property(b => b.Slug).HasMaxLength(80).IsRequired();
        builder.HasIndex(b => b.Name).IsUnique();
        builder.HasIndex(b => b.Slug).IsUnique();
    }
}

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", t =>
        {
            t.HasCheckConstraint("CK_Products_Price", "[Price] > 0");
            t.HasCheckConstraint("CK_Products_WasPrice", "[WasPrice] IS NULL OR [WasPrice] > [Price]");
            t.HasCheckConstraint("CK_Products_StockQty", "[StockQty] >= 0");
            t.HasCheckConstraint("CK_Products_Rating", "[RatingAvg] BETWEEN 0 AND 5");
            t.HasCheckConstraint("CK_Products_ReviewCount", "[ReviewCount] >= 0");
        });

        builder.HasKey(p => p.ProductId);
        builder.Property(p => p.Name).HasMaxLength(120).IsRequired();
        builder.Property(p => p.Slug).HasMaxLength(120).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(400);
        builder.Property(p => p.Price).HasPrecision(10, 2);
        builder.Property(p => p.WasPrice).HasPrecision(10, 2);
        builder.Property(p => p.RatingAvg).HasPrecision(2, 1);
        builder.Property(p => p.StockQty).HasDefaultValue(0);
        builder.Property(p => p.ReviewCount).HasDefaultValue(0);
        builder.Property(p => p.IsActive).HasDefaultValue(true);
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(p => p.Slug).IsUnique();
        builder.HasIndex(p => p.CategoryId);
        builder.HasIndex(p => p.BrandId);
        builder.HasIndex(p => new { p.IsActive, p.Price });

        builder.HasOne(p => p.Category)
               .WithMany(c => c.Products)
               .HasForeignKey(p => p.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Brand)
               .WithMany(b => b.Products)
               .HasForeignKey(p => p.BrandId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("ProductImages");
        builder.HasKey(i => i.ProductImageId);
        builder.Property(i => i.Url).HasMaxLength(300).IsRequired();
        builder.Property(i => i.AltText).HasMaxLength(160);
        builder.Property(i => i.SortOrder).HasDefaultValue(1);
        builder.Property(i => i.IsPrimary).HasDefaultValue(false);

        builder.HasIndex(i => new { i.ProductId, i.SortOrder }).IsUnique();

        // one main photo per product, enforced by a filtered unique index
        builder.HasIndex(i => i.ProductId)
               .IsUnique()
               .HasFilter("[IsPrimary] = 1")
               .HasDatabaseName("UX_ProductImages_OnePrimary");

        builder.HasOne(i => i.Product)
               .WithMany(p => p.Images)
               .HasForeignKey(i => i.ProductId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ProductSpecificationConfiguration : IEntityTypeConfiguration<ProductSpecification>
{
    public void Configure(EntityTypeBuilder<ProductSpecification> builder)
    {
        builder.ToTable("ProductSpecifications");
        builder.HasKey(s => new { s.ProductId, s.Label });
        builder.Property(s => s.Label).HasMaxLength(40);
        builder.Property(s => s.Value).HasMaxLength(80).IsRequired();
        builder.Property(s => s.SortOrder).HasDefaultValue(1);

        builder.HasOne(s => s.Product)
               .WithMany(p => p.Specifications)
               .HasForeignKey(s => s.ProductId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
