# Voltix

Voltix is an electronics store web application: a browsable catalogue of laptops, desktops, monitors, phones, tablets and audio, a cart and a checkout, product reviews, and an admin area for managing the shop. It is a graduation project built with ASP.NET Core MVC and SQL Server, and the whole interface works in English and Arabic, including a right to left layout.

Live demo: http://voltix.runasp.net

## Built with

- ASP.NET Core MVC on .NET 10
- Entity Framework Core 10 with SQL Server
- ASP.NET Core Identity, with Customer and Admin roles
- Repository and Unit of Work for data access, split across three projects
- Bootstrap 5, plain JavaScript and hand written CSS
- English and Arabic, with the language switch in the header

## Features

For the customer:

- Home page with category shortcuts and product shelves
- Product list with search, filters by category, brand and price band, and sorting
- Product page with a gallery, specifications, stock and reviews
- Special offers, showing the old price and the discount
- Cart with the quantity capped to the available stock, and items added without leaving the page
- Wishlist
- Checkout with a delivery address, governorate and delivery fee, a promo code, and cash on delivery
- Order history, with the status history of each order
- Star ratings and written reviews on products
- Profile page and saved addresses
- Language switch and a light or dark theme

For the admin:

- Dashboard with product, order, revenue and low stock figures
- Products: add, edit, hide and adjust stock
- Categories
- Orders: view and change the status (Pending, Processing, Shipped, Delivered, Cancelled)
- Promo codes: add, stop and delete

## Project structure

```
Voltix.sln
Voltix.Data/       entities, DbContext, configurations, migrations and seed data
Voltix.Services/   repositories, unit of work, payment service and helpers
Voltix.Web/        controllers, Razor views, view models and wwwroot assets
database/          VoltixDemo-schema.sql
```

## Run it locally

What you need:

- .NET 10 SDK
- SQL Server (LocalDB, Express or the full edition), plus SQL Server Management Studio if you want to run the script by hand
- Visual Studio 2022 or newer, or the .NET CLI

Steps:

1. Clone the repository and open `Voltix.sln`.
2. Set the connection string. In `Voltix.Web/appsettings.json`, the entry named `VoltixDb` under `ConnectionStrings` should point at your SQL Server and at a database called `VoltixDemo`. On most machines only the server name needs to change.
3. Create the tables, using either way:
   - In Visual Studio, open Tools > NuGet Package Manager > Package Manager Console and run
     `Update-Database -Project Voltix.Data -StartupProject Voltix.Web`
   - Or run `database/VoltixDemo-schema.sql` against the `VoltixDemo` database in SQL Server Management Studio. The script runs once and creates every table.
4. Run the project with F5. On the first run the seeder fills the database with the demo catalogue, the accounts and a set of orders.
5. Sign in with a demo account. The customer is `sara.elsaka@example.com` and the admin is `admin@voltix.example`. The seeded password is set in `Voltix.Data/Seed/DbSeeder.cs`. If the environment variable `VOLTIX_ADMIN_PASSWORD` is set before the first run, that value is used for the admin account instead of the seeded one.

## Payments

Cash on delivery is the only payment method shown at checkout.

The Stripe integration is in the code: Stripe hosts the payment page and the server checks the session before an order is marked as paid. It is switched off by default and its keys are read from environment variables, never from a file in the repository. Stripe is not available in Egypt, so the store does not use it.

## Database

The database has 27 tables, created either by the two migrations in `Voltix.Data/Migrations` or by `database/VoltixDemo-schema.sql`. The seed data is applied when the application starts and is skipped when it is already there.

## Notes

- Prices are in Egyptian pounds.
- The language switch in the header changes the interface, the messages the server writes and the form validation text.
- Built by Sara Elsaka as a graduation project.
