using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Voltix.Data.Entities;

namespace Voltix.Data.Configurations;

public class OrderStatusConfiguration : IEntityTypeConfiguration<OrderStatus>
{
    public void Configure(EntityTypeBuilder<OrderStatus> builder)
    {
        builder.ToTable("OrderStatuses");
        builder.HasKey(s => s.StatusId);
        builder.Property(s => s.StatusId).ValueGeneratedNever();
        builder.Property(s => s.Name).HasMaxLength(30).IsRequired();
        builder.Property(s => s.IsFinal).HasDefaultValue(false);
        builder.HasIndex(s => s.Name).IsUnique();
    }
}

public class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethod>
{
    public void Configure(EntityTypeBuilder<PaymentMethod> builder)
    {
        builder.ToTable("PaymentMethods");
        builder.HasKey(p => p.PaymentMethodId);
        builder.Property(p => p.PaymentMethodId).ValueGeneratedNever();
        builder.Property(p => p.Name).HasMaxLength(40).IsRequired();
        builder.Property(p => p.Note).HasMaxLength(200);
        builder.HasIndex(p => p.Name).IsUnique();
    }
}

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders", t =>
        {
            t.HasCheckConstraint("CK_Orders_Subtotal", "[Subtotal] >= 0");
            t.HasCheckConstraint("CK_Orders_DeliveryFee", "[DeliveryFee] >= 0");
            t.HasCheckConstraint("CK_Orders_Reference",
                "[PaymentReference] IS NULL OR LEN([PaymentReference]) >= 4");
        });

        builder.HasKey(o => o.OrderId);
        builder.Property(o => o.OrderNumber).HasMaxLength(20).IsRequired();
        builder.Property(o => o.StatusId).HasDefaultValue(1);
        builder.Property(o => o.PaymentReference).HasMaxLength(60);
        builder.Property(o => o.StripePaymentIntentId).HasMaxLength(200);
        builder.Property(o => o.RecipientName).HasMaxLength(120).IsRequired();
        builder.Property(o => o.Phone).HasMaxLength(20).IsRequired();
        builder.Property(o => o.Street).HasMaxLength(200).IsRequired();
        builder.Property(o => o.City).HasMaxLength(80).IsRequired();
        builder.Property(o => o.Subtotal).HasPrecision(10, 2);
        builder.Property(o => o.DeliveryFee).HasPrecision(10, 2).HasDefaultValue(0m);
        builder.Property(o => o.DiscountAmount).HasPrecision(10, 2).HasDefaultValue(0m);
        builder.Property(o => o.PlacedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(o => o.Notes).HasMaxLength(400);

        // the total is not stored by the application: the database works it out
        builder.Property(o => o.Total)
               .HasPrecision(18, 2)
               .HasComputedColumnSql("[Subtotal] + [DeliveryFee] - [DiscountAmount]", stored: true)
               .ValueGeneratedOnAddOrUpdate();

        builder.HasIndex(o => o.OrderNumber).IsUnique();
        builder.HasIndex(o => new { o.UserId, o.PlacedAt }).IsDescending(false, true);
        builder.HasIndex(o => o.StatusId);
        builder.HasIndex(o => o.PlacedAt).IsDescending(true);
        builder.HasIndex(o => o.PromoCodeId);

        builder.HasOne(o => o.User)
               .WithMany(u => u.Orders)
               .HasForeignKey(o => o.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Status)
               .WithMany(s => s.Orders)
               .HasForeignKey(o => o.StatusId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.PaymentMethod)
               .WithMany(p => p.Orders)
               .HasForeignKey(o => o.PaymentMethodId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.PromoCode)
               .WithMany(c => c.Orders)
               .HasForeignKey(o => o.PromoCodeId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(o => o.Governorate)
               .WithMany(g => g.Orders)
               .HasForeignKey(o => o.GovernorateId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems", t =>
        {
            t.HasCheckConstraint("CK_OrderItems_UnitPrice", "[UnitPrice] > 0");
            t.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] BETWEEN 1 AND 99");
        });

        builder.HasKey(i => i.OrderItemId);
        builder.Property(i => i.ProductName).HasMaxLength(120).IsRequired();
        builder.Property(i => i.UnitPrice).HasPrecision(10, 2);

        builder.Property(i => i.LineTotal)
               .HasPrecision(18, 2)
               .HasComputedColumnSql("[UnitPrice] * [Quantity]", stored: true)
               .ValueGeneratedOnAddOrUpdate();

        builder.HasIndex(i => new { i.OrderId, i.ProductId }).IsUnique();
        builder.HasIndex(i => i.ProductId);

        builder.HasOne(i => i.Order)
               .WithMany(o => o.Items)
               .HasForeignKey(i => i.OrderId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Product)
               .WithMany(p => p.OrderItems)
               .HasForeignKey(i => i.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.ToTable("OrderStatusHistory");
        builder.HasKey(h => h.OrderStatusHistoryId);
        builder.Property(h => h.ChangedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.HasIndex(h => new { h.OrderId, h.ChangedAt });

        builder.HasOne(h => h.Order)
               .WithMany(o => o.StatusHistory)
               .HasForeignKey(h => h.OrderId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(h => h.Status)
               .WithMany(s => s.History)
               .HasForeignKey(h => h.StatusId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(h => h.ChangedByUser)
               .WithMany()
               .HasForeignKey(h => h.ChangedByUserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements", t =>
            t.HasCheckConstraint("CK_StockMovements_Delta", "[Delta] <> 0"));

        builder.HasKey(m => m.StockMovementId);

        // the reason is stored as text, so the table reads "Order" and "Restock"
        builder.Property(m => m.Reason)
               .HasConversion<string>()
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(m => m.Note).HasMaxLength(200);
        builder.Property(m => m.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(m => new { m.ProductId, m.CreatedAt }).IsDescending(false, true);

        builder.HasOne(m => m.Product)
               .WithMany(p => p.StockMovements)
               .HasForeignKey(m => m.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Order)
               .WithMany(o => o.StockMovements)
               .HasForeignKey(m => m.OrderId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.CreatedByUser)
               .WithMany()
               .HasForeignKey(m => m.CreatedByUserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
