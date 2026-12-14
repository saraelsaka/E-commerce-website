using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Voltix.Data.Entities;

namespace Voltix.Data;

/// <summary>
/// The one DbContext. It inherits IdentityDbContext, so the seven AspNet tables
/// come with it, and it adds the eighteen tables of the shop.
///
/// Run "dotnet ef migrations add InitialCreate -p Voltix.Data -s Voltix.Web"
/// from the solution folder to turn this model into the schema in
/// voltix-schema.sql.
/// </summary>
public class VoltixDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{
    public VoltixDbContext(DbContextOptions<VoltixDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductSpecification> ProductSpecifications => Set<ProductSpecification>();
    public DbSet<HomeSection> HomeSections => Set<HomeSection>();
    public DbSet<HomeSectionItem> HomeSectionItems => Set<HomeSectionItem>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Governorate> Governorates => Set<Governorate>();
    public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStatusHistory> OrderStatusHistory => Set<OrderStatusHistory>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<ProductReview> ProductReviews => Set<ProductReview>();
    public DbSet<PromoCode> PromoCodes => Set<PromoCode>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // every IEntityTypeConfiguration in this assembly
        builder.ApplyConfigurationsFromAssembly(typeof(VoltixDbContext).Assembly);
    }
}
