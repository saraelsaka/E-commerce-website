using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Voltix.Data.Entities;

namespace Voltix.Data.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Carts");
        builder.HasKey(c => c.CartId);
        builder.Property(c => c.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        // one open cart per customer
        builder.HasIndex(c => c.UserId).IsUnique();

        builder.HasOne(c => c.User)
               .WithOne(u => u.Cart)
               .HasForeignKey<Cart>(c => c.UserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems", t =>
            t.HasCheckConstraint("CK_CartItems_Quantity", "[Quantity] BETWEEN 1 AND 99"));

        builder.HasKey(i => i.CartItemId);
        builder.Property(i => i.Quantity).HasDefaultValue(1);
        builder.Property(i => i.AddedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(i => new { i.CartId, i.ProductId }).IsUnique();
        builder.HasIndex(i => i.ProductId);

        builder.HasOne(i => i.Cart)
               .WithMany(c => c.Items)
               .HasForeignKey(i => i.CartId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Product)
               .WithMany(p => p.CartItems)
               .HasForeignKey(i => i.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class WishlistItemConfiguration : IEntityTypeConfiguration<WishlistItem>
{
    public void Configure(EntityTypeBuilder<WishlistItem> builder)
    {
        builder.ToTable("WishlistItems");
        builder.HasKey(w => w.WishlistItemId);
        builder.Property(w => w.AddedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();
        builder.HasIndex(w => w.ProductId);

        builder.HasOne(w => w.User)
               .WithMany(u => u.WishlistItems)
               .HasForeignKey(w => w.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(w => w.Product)
               .WithMany(p => p.WishlistItems)
               .HasForeignKey(w => w.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class GovernorateConfiguration : IEntityTypeConfiguration<Governorate>
{
    public void Configure(EntityTypeBuilder<Governorate> builder)
    {
        builder.ToTable("Governorates");
        builder.HasKey(g => g.GovernorateId);
        builder.Property(g => g.GovernorateId).ValueGeneratedNever();
        builder.Property(g => g.Name).HasMaxLength(40).IsRequired();
        builder.HasIndex(g => g.Name).IsUnique();
    }
}

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("Addresses");
        builder.HasKey(a => a.AddressId);
        builder.Property(a => a.Label).HasMaxLength(20).IsRequired();
        builder.Property(a => a.RecipientName).HasMaxLength(120).IsRequired();
        builder.Property(a => a.Phone).HasMaxLength(20).IsRequired();
        builder.Property(a => a.Street).HasMaxLength(200).IsRequired();
        builder.Property(a => a.City).HasMaxLength(80).IsRequired();
        builder.Property(a => a.IsDefault).HasDefaultValue(false);
        builder.Property(a => a.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(a => a.UserId);

        // one default address per customer
        builder.HasIndex(a => a.UserId)
               .IsUnique()
               .HasFilter("[IsDefault] = 1")
               .HasDatabaseName("UX_Addresses_OneDefault");

        builder.HasOne(a => a.User)
               .WithMany(u => u.Addresses)
               .HasForeignKey(a => a.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Governorate)
               .WithMany(g => g.Addresses)
               .HasForeignKey(a => a.GovernorateId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
