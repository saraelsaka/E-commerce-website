# Voltix.Data

The data layer: the EF Core model, its configurations, the DbContext and the
seeder. This is the project the ERD and `voltix-schema.sql` describe.

```
Voltix.Data/
    Voltix.Data.csproj
    VoltixDbContext.cs            IdentityDbContext + the 18 shop tables
    Entities/                     19 entity classes (plain POCOs)
    Configurations/               IEntityTypeConfiguration, one file per area
    Seed/CatalogueSeed.cs         the data: categories, brands, products, orders
    Seed/DbSeeder.cs              writes that data into an empty database
```

## Add it to the solution

1. `dotnet new classlib -n Voltix.Data`, then copy these files in, or open this
   folder as an existing project.
2. Reference it from `Voltix.Web` and from `Voltix.Services`.

## Register it (Program.cs in Voltix.Web)

```csharp
builder.Services.AddDbContext<VoltixDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("VoltixDb")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>(options =>
    {
        options.Password.RequiredLength = 8;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<VoltixDbContext>()
    .AddDefaultTokenProviders();
```

`appsettings.json`:

```json
"ConnectionStrings": {
  "VoltixDb": "Server=(localdb)\\MSSQLLocalDB;Database=VoltixDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

## Create the database

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate -p Voltix.Data -s Voltix.Web
dotnet ef database update -p Voltix.Data -s Voltix.Web
```

Then seed once at startup:

```csharp
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}
```

The seeded accounts all use the password `Voltix@2026`:
`sara.elsaka@example.com` (Customer) and `admin@voltix.example` (Admin).

## Two ways to build the same database

- **Migrations** (code first): this model is the truth, `dotnet ef` writes the tables.
- **voltix-schema.sql**: the same 25 tables written out as DDL with the same seed.
  Use it when you want the physical schema in your report, or the demo orders
  without running the app.

Either route ends with the same tables, columns, keys and rows. If you change the
model, change the script too, or let the new migration rewrite it.

## Two small differences if you compare them line by line

- Unique rules. The model expresses them as unique indexes (`IX_...`); the script
  writes most of them as `UNIQUE` constraints (`UQ_...`). Same effect, different name.
- Index `INCLUDE` columns. The script adds covering columns to
  `IX_Products_CategoryId`; EF has no way to say `INCLUDE` from a configuration, so
  the migration creates the plain index. Add it by hand in the migration if you want it.

## Where each table is reached from (N-Tier)

| Layer | What it touches |
| --- | --- |
| Voltix.Web | controllers and Razor views; never touches `VoltixDbContext` |
| Voltix.Services | business rules: place an order, change a status, add stock |
| Voltix.Data | `VoltixDbContext`, the repositories and the unit of work |

The DbContext lives only in the Data layer. Services ask a repository for
entities; they do not build LINQ against the context themselves.
