using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Voltix.Data.Entities;

namespace Voltix.Data.Seed;

/// <summary>
/// Fills an empty database with the same rows voltix-schema.sql seeds: the closed
/// lists, the catalogue the front end shows, the demo accounts, and the twelve
/// orders the pages print. Running it twice does nothing the second time.
///
/// Call it once at startup, inside a scope:
///     await DbSeeder.SeedAsync(scope.ServiceProvider);
/// </summary>
public static class DbSeeder
{
    /// <summary>Every seeded account uses this password.</summary>
    public const string DemoPassword = "Voltix@2026";

    private static readonly (int SeedId, string First, string Last, string Email, string Phone, string Role)[] Users =
    {
        (1, "Sara", "Elsaka", "sara.elsaka@example.com", "+20 100 000 0000", "Customer"),
        (2, "Ahmed", "Mostafa", "ahmed.mostafa@example.com", "+20 100 000 0001", "Customer"),
        (3, "Mariam", "Adel", "mariam.adel@example.com", "+20 100 000 0002", "Customer"),
        (4, "Youssef", "Hany", "youssef.hany@example.com", "+20 100 000 0003", "Customer"),
        (5, "Nour", "Ibrahim", "nour.ibrahim@example.com", "+20 100 000 0004", "Customer"),
        (6, "Karim", "Fathy", "karim.fathy@example.com", "+20 100 000 0005", "Customer"),
        (7, "Salma", "Gamal", "salma.gamal@example.com", "+20 100 000 0006", "Customer"),
        (8, "Omar", "Tarek", "omar.tarek@example.com", "+20 100 000 0007", "Customer"),
        (9, "Hana", "Sherif", "hana.sherif@example.com", "+20 100 000 0008", "Customer"),
        (10, "Voltix", "Admin", "admin@voltix.example", "+20 100 000 0009", "Admin")
    };

    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        var db = services.GetRequiredService<VoltixDbContext>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole<int>>>();

        await SeedRolesAsync(roles);
        await SeedLookupsAsync(db, ct);
        var people = await SeedUsersAsync(users);
        var products = await SeedCatalogueAsync(db, ct);
        await SeedDemoShoppingAsync(db, people, products, ct);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole<int>> roles)
    {
        foreach (var name in new[] { "Customer", "Admin" })
        {
            if (!await roles.RoleExistsAsync(name))
            {
                await roles.CreateAsync(new IdentityRole<int>(name));
            }
        }
    }

    /// <summary>
    /// The closed lists (governorates, order statuses, payment methods, promo codes).
    /// Each row is added only when its id is missing, so a database that was seeded
    /// before a new row was introduced gets the new row on the next start.
    /// </summary>
    private static async Task SeedLookupsAsync(VoltixDbContext db, CancellationToken ct)
    {
        foreach (var g in CatalogueSeed.Governorates)
        {
            if (!await db.Governorates.AnyAsync(x => x.GovernorateId == g.Id, ct))
            {
                db.Governorates.Add(new Governorate { GovernorateId = g.Id, Name = g.Name });
            }
        }

        foreach (var s in CatalogueSeed.OrderStatuses)
        {
            if (!await db.OrderStatuses.AnyAsync(x => x.StatusId == s.Id, ct))
            {
                db.OrderStatuses.Add(new OrderStatus { StatusId = s.Id, Name = s.Name, IsFinal = s.IsFinal });
            }
        }

        foreach (var p in CatalogueSeed.PaymentMethods)
        {
            if (!await db.PaymentMethods.AnyAsync(x => x.PaymentMethodId == p.Id, ct))
            {
                db.PaymentMethods.Add(new PaymentMethod { PaymentMethodId = p.Id, Name = p.Name, Note = p.Note });
            }
        }

        // PromoCodeId is an identity column: SQL Server gives the key, so the row is
        // found again by its code and the key is never written by hand.
        foreach (var c in CatalogueSeed.PromoCodes)
        {
            if (!await db.PromoCodes.AnyAsync(x => x.Code == c.Code, ct))
            {
                db.PromoCodes.Add(new PromoCode { Code = c.Code, PercentOff = c.PercentOff, IsActive = true });
            }
        }

        await db.SaveChangesAsync(ct);
    }

    private static async Task<Dictionary<int, ApplicationUser>> SeedUsersAsync(UserManager<ApplicationUser> users)
    {
        var map = new Dictionary<int, ApplicationUser>();

        foreach (var seed in Users)
        {
            var existing = await users.FindByEmailAsync(seed.Email);
            if (existing is not null)
            {
                map[seed.SeedId] = existing;
                continue;
            }

            var user = new ApplicationUser
            {
                UserName = seed.Email,
                Email = seed.Email,
                EmailConfirmed = true,
                PhoneNumber = seed.Phone,
                FirstName = seed.First,
                LastName = seed.Last,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var created = await users.CreateAsync(user, DemoPassword);
            if (!created.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not seed {seed.Email}: {string.Join("; ", created.Errors.Select(e => e.Description))}");
            }

            await users.AddToRoleAsync(user, seed.Role);
            map[seed.SeedId] = user;
        }

        return map;
    }

    private static async Task<Dictionary<int, Product>> SeedCatalogueAsync(VoltixDbContext db, CancellationToken ct)
    {
        var products = new Dictionary<int, Product>();

        if (await db.Categories.AnyAsync(ct))
        {
            // already there: find the products again by slug, so the demo orders
            // and the cart can still be checked without guessing at identity values
            var existing = await db.Products.ToListAsync(ct);
            foreach (var seed in CatalogueSeed.Products)
            {
                var match = existing.FirstOrDefault(p => p.Slug == seed.Slug);
                if (match is not null)
                {
                    products[seed.Id] = match;
                }
            }
            return products;
        }

        var categories = new Dictionary<string, Category>();
        foreach (var c in CatalogueSeed.Categories)
        {
            var category = new Category
            {
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                ShowInMenu = true,
                SortOrder = c.SortOrder
            };
            categories[c.Name] = category;
            db.Categories.Add(category);
        }

        var brands = new Dictionary<string, Brand>();
        foreach (var b in CatalogueSeed.Brands)
        {
            var brand = new Brand { Name = b.Name, Slug = b.Slug };
            brands[b.Name] = brand;
            db.Brands.Add(brand);
        }

        foreach (var seed in CatalogueSeed.Products)
        {
            var product = new Product
            {
                Category = categories[seed.Category],
                Brand = brands[seed.Brand],
                Name = seed.Name,
                Slug = seed.Slug,
                Description = seed.Description,
                Price = seed.Price,
                WasPrice = seed.WasPrice,
                StockQty = seed.Stock,
                RatingAvg = seed.Rating,
                ReviewCount = seed.Reviews,
                IsActive = true
            };

            product.Images.Add(new ProductImage
            {
                Url = seed.Photo,
                AltText = $"{seed.Name} on a plain background",
                SortOrder = 1,
                IsPrimary = true
            });
            product.Images.Add(new ProductImage
            {
                Url = seed.CutOut,
                AltText = "Front view",
                SortOrder = 2,
                IsPrimary = false
            });

            var specOrder = 1;
            foreach (var spec in seed.Specs)
            {
                product.Specifications.Add(new ProductSpecification
                {
                    Label = spec.Label,
                    Value = spec.Value,
                    SortOrder = specOrder++
                });
            }

            products[seed.Id] = product;
            db.Products.Add(product);
        }

        await db.SaveChangesAsync(ct);

        foreach (var shelf in CatalogueSeed.HomeSections)
        {
            var section = new HomeSection
            {
                SectionId = shelf.Id,
                Code = shelf.Code,
                Title = shelf.Title,
                LinkText = shelf.LinkText,
                SortOrder = shelf.Id
            };

            var position = 1;
            foreach (var productId in shelf.ProductIds)
            {
                section.Items.Add(new HomeSectionItem
                {
                    ProductId = products[productId].ProductId,
                    SortOrder = position++
                });
            }

            db.HomeSections.Add(section);
        }

        await db.SaveChangesAsync(ct);
        return products;
    }

    private static async Task SeedDemoShoppingAsync(VoltixDbContext db,
                                                    Dictionary<int, ApplicationUser> people,
                                                    Dictionary<int, Product> products,
                                                    CancellationToken ct)
    {
        var statuses = await db.OrderStatuses.ToDictionaryAsync(s => s.Name, ct);
        var payments = await db.PaymentMethods.ToDictionaryAsync(p => p.Name, ct);
        var governorates = await db.Governorates.ToDictionaryAsync(g => g.GovernorateId, ct);
        var admin = people[10];

        if (!await db.Addresses.AnyAsync(ct))
        {
            foreach (var a in CatalogueSeed.Addresses)
            {
                db.Addresses.Add(new Address
                {
                    User = people[a.UserId],
                    Label = a.Label,
                    RecipientName = a.Recipient,
                    Phone = a.Phone,
                    Street = a.Street,
                    City = a.City,
                    Governorate = governorates[a.GovernorateId],
                    IsDefault = a.IsDefault
                });
            }

            await db.SaveChangesAsync(ct);
        }

        if (!await db.Orders.AnyAsync(ct))
        {
            foreach (var seed in CatalogueSeed.Orders)
            {
                var user = people[seed.UserId];
                var address = await db.Addresses.FirstAsync(a => a.UserId == user.Id && a.IsDefault, ct);
                var status = statuses[seed.Status];
                var payment = payments[seed.Payment];

                var order = new Order
                {
                    OrderNumber = seed.Number,
                    User = user,
                    Status = status,
                    PaymentMethod = payment,
                    PaymentReference = seed.Reference,
                    StripePaymentIntentId = seed.Intent,
                    RecipientName = address.RecipientName,
                    Phone = address.Phone,
                    Street = address.Street,
                    City = address.City,
                    Governorate = address.Governorate,
                    DeliveryFee = 0m,
                    PlacedAt = seed.Placed,
                    PaidAt = status.Name is "Paid" or "Shipped" or "Delivered" ? seed.Placed : null
                };

                foreach (var line in seed.Lines)
                {
                    var product = products[line.ProductId];
                    order.Items.Add(new OrderItem
                    {
                        Product = product,
                        ProductName = product.Name,
                        UnitPrice = product.Price,
                        Quantity = line.Quantity
                    });
                    order.Subtotal += product.Price * line.Quantity;
                }

                order.StatusHistory.Add(new OrderStatusHistory
                {
                    Status = statuses["Pending"],
                    ChangedAt = seed.Placed,
                    ChangedByUser = null
                });

                if (status.Name is "Paid" or "Shipped" or "Delivered")
                {
                    order.StatusHistory.Add(new OrderStatusHistory
                    {
                        Status = statuses["Paid"],
                        ChangedAt = seed.Placed.AddHours(2),
                        ChangedByUser = admin
                    });
                }

                if (status.Name is "Shipped" or "Delivered")
                {
                    order.StatusHistory.Add(new OrderStatusHistory
                    {
                        Status = statuses["Shipped"],
                        ChangedAt = seed.Placed.AddDays(1),
                        ChangedByUser = admin
                    });
                }

                if (status.Name == "Delivered")
                {
                    order.StatusHistory.Add(new OrderStatusHistory
                    {
                        Status = statuses["Delivered"],
                        ChangedAt = seed.Placed.AddDays(3),
                        ChangedByUser = admin
                    });
                }

                if (status.Name == "Cancelled")
                {
                    order.StatusHistory.Add(new OrderStatusHistory
                    {
                        Status = statuses["Cancelled"],
                        ChangedAt = seed.Placed.AddHours(6),
                        ChangedByUser = admin
                    });
                }

                db.Orders.Add(order);
            }

            await db.SaveChangesAsync(ct);
        }

        if (!await db.StockMovements.AnyAsync(ct))
        {
            foreach (var product in products.Values)
            {
                db.StockMovements.Add(new StockMovement
                {
                    Product = product,
                    Delta = product.StockQty,
                    Reason = StockMovementReason.Restock,
                    Note = "Opening balance from the seeded catalogue",
                    CreatedByUser = admin,
                    CreatedAt = new DateTime(2026, 9, 20, 9, 5, 0)
                });
            }

            await db.SaveChangesAsync(ct);
        }

        var sara = people[1];

        if (!await db.Carts.AnyAsync(c => c.UserId == sara.Id, ct))
        {
            var cart = new Cart { User = sara, CreatedAt = new DateTime(2026, 12, 10, 19, 40, 0) };
            foreach (var line in CatalogueSeed.DemoCart)
            {
                cart.Items.Add(new CartItem
                {
                    Product = products[line.ProductId],
                    Quantity = line.Quantity,
                    AddedAt = new DateTime(2026, 12, 10, 19, 40, 0)
                });
            }
            db.Carts.Add(cart);
            await db.SaveChangesAsync(ct);
        }

        if (!await db.WishlistItems.AnyAsync(w => w.UserId == sara.Id, ct))
        {
            foreach (var productId in CatalogueSeed.DemoWishlist)
            {
                db.WishlistItems.Add(new WishlistItem
                {
                    User = sara,
                    Product = products[productId],
                    AddedAt = new DateTime(2026, 11, 2, 12, 15, 0)
                });
            }
            await db.SaveChangesAsync(ct);
        }
    }
}
