namespace Voltix.Data.Seed;

/// <summary>
/// The catalogue the delivered front end already shows: 8 categories, 15 brands,
/// 26 products, the three home page shelves, and the closed lists the pages use.
/// The same rows are in voltix-schema.sql, so a database created either way
/// holds the same shop.
/// </summary>
public static class CatalogueSeed
{
    public record ProductSeed(
        int Id,
        string Name,
        string Brand,
        string Category,
        decimal Price,
        decimal? WasPrice,
        int Stock,
        string Slug,
        string Photo,
        string CutOut,
        string? Description,
        decimal Rating,
        int Reviews,
        (string Label, string Value)[] Specs);

    public static readonly (int Id, string Name)[] Governorates =
    {
        (1, "Beheira"),
        (2, "Cairo"),
        (3, "Alexandria"),
        (4, "Giza"),
    };

    public static readonly (int Id, string Name, bool IsFinal)[] OrderStatuses =
    {
        (1, "Pending", false),
        (2, "Paid", false),
        (3, "Shipped", false),
        (4, "Delivered", true),
        (5, "Cancelled", true),
        (6, "Processing", false),
    };

    // Cash on delivery is the only method the shop offers. InstaPay and the card
    // route through Stripe are not live, so they are not in this list.
    public static readonly (int Id, string Name, string Note)[] PaymentMethods =
    {
        (1, "Cash on delivery", "Pay the courier when the order arrives."),
    };

    /// <summary>
    /// Two codes so the checkout page has something to try on day one.
    /// No id here: PromoCodeId is an identity column, so SQL Server fills it.
    /// </summary>
    public static readonly (string Code, int PercentOff)[] PromoCodes =
    {
        ("WELCOME10", 10),
        ("VOLTIX15", 15),
    };

    public static readonly (int Id, string Name, string Slug, string Description, int SortOrder)[] Categories =
    {
        (1, "Laptops", "laptops", "Ultrabooks, everyday machines and gaming laptops", 1),
        (2, "Desktops", "desktops", "Towers and all-in-ones for work, study and play", 2),
        (3, "Monitors", "monitors", "Displays for work, study and everything after", 3),
        (4, "Smartphones", "smartphones", "Phones from the brands people actually buy", 4),
        (5, "Tablets", "tablets", "Tablets for reading, drawing and streaming", 5),
        (6, "Audio", "audio", "Headsets, earbuds and speakers", 6),
        (7, "Accessories", "accessories", "Keyboards, mice, webcams and everyday add-ons", 7),
        (8, "Storage", "storage", "SSDs and drives for builds, backups and upgrades", 8),
    };

    public static readonly (int Id, string Name, string Slug)[] Brands =
    {
        (1, "Apple", "apple"),
        (2, "HP", "hp"),
        (3, "Lenovo", "lenovo"),
        (4, "Dell", "dell"),
        (5, "Samsung", "samsung"),
        (6, "LG", "lg"),
        (7, "Sony", "sony"),
        (8, "Logitech", "logitech"),
        (9, "Xiaomi", "xiaomi"),
        (10, "Anker", "anker"),
        (11, "Corsair", "corsair"),
        (12, "Voltix", "voltix"),
        (13, "EIZO", "eizo"),
        (14, "Realme", "realme"),
        (15, "Honor", "honor"),
    };

    // the rating and count on a product row are not typed here: the seeder
    // works them out from the review rows, so the two can never disagree
    public static readonly ProductSeed[] Products =
    {
        new(1, "Apple MacBook Neo 13", "Apple", "Laptops", 62099.00m, null, 6, "macbook-neo-13", "assets/img/p-macbook-neo-13.jpg", "assets/img/c-macbook-neo-13.png", "Apple A18 Pro, 13-inch Liquid Retina, 512 GB SSD, 8 GB RAM, macOS.", 0m, 0, new[] { ("Processor", "Apple A18 Pro"), ("Display", "13-inch"), ("Memory", "8 GB RAM"), ("Storage", "512 GB SSD") }),
        new(2, "HP OmniBook 3 14", "HP", "Laptops", 51999.00m, null, 9, "hp-omnibook-3", "assets/img/p-hp-omnibook-3.jpg", "assets/img/c-hp-omnibook-3.png", "Intel Core Ultra 5, 14-inch, 512 GB SSD, 16 GB RAM, Windows 11.", 0m, 0, new[] { ("Processor", "Intel Core Ultra 5"), ("Memory", "16 GB"), ("Storage", "512 GB SSD"), ("Display", "14-inch IPS"), ("Graphics", "Intel Arc"), ("System", "Windows 11") }),
        new(3, "Lenovo LOQ Essential 15", "Lenovo", "Laptops", 60440.00m, 71320.00m, 7, "lenovo-loq-15", "assets/img/p-lenovo-loq-15.jpg", "assets/img/c-lenovo-loq-15.png", null, 0m, 0, new[] { ("Processor", "Intel Core i5-12450HX"), ("Display", "15.6-inch"), ("Memory", "16 GB RAM"), ("Storage", "512 GB SSD") }),
        new(4, "Dell Inspiron 3520", "Dell", "Laptops", 28888.00m, null, 12, "dell-inspiron-3520", "assets/img/p-dell-inspiron-3520.jpg", "assets/img/c-dell-inspiron-3520.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(5, "HP ProBook 16", "HP", "Laptops", 43999.00m, null, 5, "laptop-probook16", "assets/img/p-laptop-probook16.jpg", "assets/img/c-laptop-probook16.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(6, "Voltix Titan Gaming Tower", "Voltix", "Desktops", 74500.00m, 87910.00m, 4, "desktop-tower", "assets/img/p-desktop-tower.jpg", "assets/img/c-desktop-tower.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(7, "Voltix Core Desktop i5", "Voltix", "Desktops", 31900.00m, null, 8, "desktop-core", "assets/img/p-desktop-core.jpg", "assets/img/c-desktop-core.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(8, "EIZO Foris FG2421 24-inch Monitor", "EIZO", "Monitors", 15999.00m, null, 6, "monitor-27", "assets/img/p-monitor-27.jpg", "assets/img/c-monitor-27.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(9, "Dell P2422H 24-inch Monitor", "Dell", "Monitors", 8450.00m, 9970.00m, 11, "monitor-dell-24", "assets/img/p-monitor-dell-24.jpg", "assets/img/c-monitor-dell-24.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(10, "LG UltraWide 34-inch Monitor", "LG", "Monitors", 24500.00m, null, 7, "monitor-ultrawide-34", "assets/img/p-monitor-ultrawide-34.jpg", "assets/img/c-monitor-ultrawide-34.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(11, "Apple iPhone 17 Pro Max", "Apple", "Smartphones", 96939.00m, null, 8, "iphone-17-pro-max", "assets/img/p-iphone-17-pro-max.jpg", "assets/img/c-iphone-17-pro-max.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(12, "Samsung Galaxy S26 FE", "Samsung", "Smartphones", 42520.00m, 50170.00m, 10, "galaxy-s26-fe", "assets/img/p-galaxy-s26-fe.jpg", "assets/img/c-galaxy-s26-fe.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(13, "Realme C85", "Realme", "Smartphones", 16999.00m, null, 18, "realme-c85", "assets/img/p-realme-c85.jpg", "assets/img/c-realme-c85.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(14, "Xiaomi Redmi 17", "Xiaomi", "Smartphones", 13950.00m, null, 21, "redmi-17", "assets/img/p-redmi-17.jpg", "assets/img/c-redmi-17.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(15, "Apple iPad 11th Gen 11-inch", "Apple", "Tablets", 27900.00m, 32920.00m, 13, "ipad-11th-gen", "assets/img/p-ipad-11th-gen.jpg", "assets/img/c-ipad-11th-gen.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(16, "Xiaomi Pad 8", "Xiaomi", "Tablets", 32999.00m, null, 8, "xiaomi-pad-8", "assets/img/p-xiaomi-pad-8.jpg", "assets/img/c-xiaomi-pad-8.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(17, "Honor Pad 10", "Honor", "Tablets", 26888.00m, null, 16, "honor-pad-10", "assets/img/p-honor-pad-10.jpg", "assets/img/c-honor-pad-10.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(18, "Sony Pulse Elite Headset", "Sony", "Audio", 8905.00m, 10510.00m, 9, "sony-pulse-elite", "assets/img/p-sony-pulse-elite.jpg", "assets/img/c-sony-pulse-elite.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(19, "Logitech G733 Wireless Headset", "Logitech", "Audio", 8999.00m, null, 14, "logitech-g733", "assets/img/p-logitech-g733.jpg", "assets/img/c-logitech-g733.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(20, "Logitech PRO X 2 Lightspeed", "Logitech", "Audio", 12999.00m, null, 11, "logitech-pro-x2", "assets/img/p-logitech-pro-x2.jpg", "assets/img/c-logitech-pro-x2.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(21, "Anker Aerobuds X", "Anker", "Audio", 2450.00m, 2890.00m, 20, "earbuds-aerobuds", "assets/img/p-earbuds-aerobuds.jpg", "assets/img/c-earbuds-aerobuds.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(22, "Logitech Mechanical Keyboard TKL", "Logitech", "Accessories", 4290.00m, null, 23, "keyboard-mech", "assets/img/p-keyboard-mech.jpg", "assets/img/c-keyboard-mech.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(23, "Logitech G903 Lightspeed Mouse", "Logitech", "Accessories", 5490.00m, null, 15, "mouse-gaming", "assets/img/p-mouse-gaming.jpg", "assets/img/c-mouse-gaming.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(24, "Logitech Brio 301 Webcam", "Logitech", "Accessories", 3290.00m, 3880.00m, 12, "webcam-brio", "assets/img/p-webcam-brio.jpg", "assets/img/c-webcam-brio.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(25, "Corsair Force 480 GB SSD", "Corsair", "Storage", 2190.00m, null, 27, "ssd-480", "assets/img/p-ssd-480.jpg", "assets/img/c-ssd-480.png", null, 0m, 0, Array.Empty<(string, string)>()),
        new(26, "Voltix Portable Drive 2 TB", "Voltix", "Storage", 3150.00m, null, 17, "hdd-2tb", "assets/img/p-hdd-2tb.jpg", "assets/img/c-hdd-2tb.png", null, 0m, 0, Array.Empty<(string, string)>()),
    };

    /// <summary>
    /// The reviews the demo pages show: three for every product, written by three of
    /// the seeded customers. The average on a product card is the average of these
    /// rows, so the number in the header always matches the list under it.
    /// </summary>
    public static readonly (int Rating, string Comment)[] ReviewPool =
    {
        (5, "Arrived in two days and works exactly as described."),
        (4, "Good value for the price. The box was a little dented but the device is fine."),
        (5, "I have used it for a month now and I am happy with it."),
        (4, "Solid build and fast delivery. Would buy from here again."),
        (3, "It does the job, but I expected a better finish for the price."),
        (5, "Exactly what I needed for my university work."),
        (4, "The battery lasts a full working day. Happy with the purchase."),
        (5, "The courier called before arriving, which was helpful."),
        (4, "Setup was quick and everything worked out of the box."),
        (5, "Very good quality, and this was the best price I found."),
        (3, "Fine for everyday use, though it gets warm under load."),
        (4, "Second order from Voltix and both arrived on time."),
    };

    public static readonly (int Id, string Code, string Title, string LinkText, int[] ProductIds)[] HomeSections =
    {
        (1, "new-arrivals", "New arrivals", "All new", new[] { 1, 11, 22, 6, 15 }),
        (2, "best-sellers", "Best sellers", "All products", new[] { 11, 12, 2, 19, 15, 21, 3, 22 }),
        (3, "weeks-pick", "Week's pick", "Shop the pick", new[] { 4 }),
    };

    /// <summary>The two addresses on addresses.html, and the one the admin order page prints.</summary>
    public static readonly (int UserId, string Label, string Recipient, string Phone, string Street, string City, int GovernorateId, bool IsDefault)[] Addresses =
    {
        (1, "Home", "Sara Elsaka", "+20 100 000 0000", "12 El Geish Street", "Damanhur", 1, true),
        (1, "Work", "Sara Elsaka", "+20 100 000 0000", "4 Ahmed Orabi Street", "Damanhur", 1, false),
        (2, "Home", "Ahmed Mostafa", "+20 100 000 0001", "12 El Geish Street", "Damanhur", 1, true),
        (3, "Home", "Mariam Adel", "+20 100 000 0002", "8 El Nasr Street", "Damanhur", 1, true),
        (4, "Home", "Youssef Hany", "+20 100 000 0003", "31 Saad Zaghloul Street", "Damanhur", 1, true),
        (5, "Home", "Nour Ibrahim", "+20 100 000 0004", "6 El Gomhoria Street", "Damanhur", 1, true),
        (6, "Home", "Karim Fathy", "+20 100 000 0005", "19 Nile Corniche", "Cairo", 2, true),
        (7, "Home", "Salma Gamal", "+20 100 000 0006", "44 Makram Ebeid Street", "Cairo", 2, true),
        (8, "Home", "Omar Tarek", "+20 100 000 0007", "5 El Horreya Road", "Alexandria", 3, true),
        (9, "Home", "Hana Sherif", "+20 100 000 0008", "22 El Haram Street", "Giza", 4, true),
    };

    /// <summary>
    /// The twelve orders the pages print: four on My orders, eight on the admin
    /// list. Their lines are the ones that add up to each total on the screen.
    /// </summary>
    // every seeded order was paid in cash on delivery: no card and no transfer
    public static readonly (string Number, int UserId, string Status, DateTime Placed,
        (int ProductId, int Quantity)[] Lines)[] Orders =
    {
        ("VTX-2312", 1, "Cancelled", new DateTime(2026, 10, 30, 13, 24, 0), new[] { (9, 1) }),
        ("VTX-2389", 1, "Paid", new DateTime(2026, 11, 14, 10, 7, 0), new[] { (16, 1) }),
        ("VTX-2437", 1, "Shipped", new DateTime(2026, 11, 28, 19, 41, 0), new[] { (2, 1), (18, 1) }),
        ("VTX-2481", 1, "Delivered", new DateTime(2026, 12, 6, 16, 52, 0), new[] { (11, 1), (21, 2) }),
        ("VTX-2491", 9, "Cancelled", new DateTime(2026, 12, 7, 9, 18, 0), new[] { (5, 1) }),
        ("VTX-2492", 8, "Delivered", new DateTime(2026, 12, 7, 18, 36, 0), new[] { (10, 1), (22, 1) }),
        ("VTX-2493", 7, "Delivered", new DateTime(2026, 12, 8, 11, 3, 0), new[] { (12, 1) }),
        ("VTX-2494", 6, "Shipped", new DateTime(2026, 12, 8, 15, 47, 0), new[] { (25, 2) }),
        ("VTX-2495", 5, "Shipped", new DateTime(2026, 12, 9, 8, 29, 0), new[] { (1, 1) }),
        ("VTX-2496", 4, "Paid", new DateTime(2026, 12, 9, 20, 12, 0), new[] { (8, 1), (18, 1) }),
        ("VTX-2497", 3, "Paid", new DateTime(2026, 12, 10, 10, 55, 0), new[] { (15, 1) }),
        ("VTX-2498", 2, "Pending", new DateTime(2026, 12, 10, 19, 2, 0), new[] { (2, 1), (21, 2) }),
    };

    /// <summary>Sara's cart and wishlist, matching cart.html and wishlist.html.</summary>
    public static readonly (int ProductId, int Quantity)[] DemoCart =
    {
        (2, 1), (21, 2), (17, 1)
    };

    public static readonly int[] DemoWishlist = { 1, 11, 16, 18 };
}
