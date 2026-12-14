using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Data.Entities;
using Voltix.Data.Seed;
using Voltix.Services;
using Voltix.Services.Interfaces;
using Voltix.Services.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1) MVC: controllers and views.
// Every POST checks the anti-forgery token that the forms carry, so another site
// cannot post on the visitor's behalf.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
});

// 2) the database
var connectionString = builder.Configuration.GetConnectionString("VoltixDb")
    ?? throw new InvalidOperationException("Connection string 'VoltixDb' was not found.");

builder.Services.AddDbContext<VoltixDbContext>(options => options.UseSqlServer(connectionString));

// 3) Identity: our user, int keys, roles, and the same DbContext
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole<int>>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = true;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<VoltixDbContext>()
    .AddDefaultTokenProviders();

// 4) the repositories and the unit of work (this is the new part)
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IBrandRepository, BrandRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// 4b) Stripe: the keys come from appsettings.json, and the card route stays off while they are empty
var stripeSection = builder.Configuration.GetSection("Stripe");
string stripeSecret = stripeSection["SecretKey"] ?? "";
string stripePublishable = stripeSection["PublishableKey"] ?? "";
builder.Services.AddScoped<IPaymentService>(sp => new PaymentService(stripeSecret, stripePublishable));

var app = builder.Build();

// 5) seed once, in its own scope, after the database exists
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider);
    Console.WriteLine("Database seeded.");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// an address that does not exist shows the store's own page, not the browser's
app.UseStatusCodePagesWithReExecute("/Home/NotFound");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
