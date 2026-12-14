using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Data.Entities;
using Voltix.Services.Helpers;
using Voltix.Services.Interfaces;

namespace Voltix.Services.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly VoltixDbContext _db;

        public ProductRepository(VoltixDbContext db)
        {
            _db = db;
        }

        public List<Product> GetAll()
        {
            return _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .OrderBy(p => p.Name)
                .ToList();
        }

        public List<Product> GetNewest(int count)
        {
            return _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.ProductId)
                .Take(count)
                .ToList();
        }

        public List<Product> GetBestSellers(int count)
        {
            return _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.ReviewCount)
                .Take(count)
                .ToList();
        }

        // the units actually sold, taken from the order lines of orders that were not
        // cancelled, so the shelf follows what customers bought
        public List<Product> GetBestSellersBySales(int count)
        {
            var sold = _db.OrderItems
                .Include(i => i.Order)
                .ThenInclude(o => o.Status)
                .Where(i => i.Order.Status.Name != "Cancelled")
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Units = g.Sum(i => i.Quantity) })
                .OrderByDescending(x => x.Units)
                .Take(count)
                .ToList();

            var ids = sold.Select(x => x.ProductId).ToList();

            var products = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Where(p => p.IsActive && ids.Contains(p.ProductId))
                .ToList();

            // keep the order the sales came in
            var ordered = new List<Product>();
            foreach (var row in sold)
            {
                var match = products.FirstOrDefault(p => p.ProductId == row.ProductId);
                if (match != null)
                {
                    ordered.Add(match);
                }
            }

            return ordered;
        }

        // the customers who have an order with this product, for the verified badge
        public List<int> GetBuyerIds(int productId)
        {
            return _db.OrderItems
                .Include(i => i.Order)
                .ThenInclude(o => o.Status)
                .Where(i => i.ProductId == productId && i.Order.Status.Name != "Cancelled")
                .Select(i => i.Order.UserId)
                .Distinct()
                .ToList();
        }

        public List<Product> GetByHomeSection(string code)
        {
            return _db.HomeSectionItems
                .Include(i => i.Product)
                .ThenInclude(p => p.Brand)
                .Include(i => i.Product)
                .ThenInclude(p => p.Category)
                .Include(i => i.Product)
                .ThenInclude(p => p.Images)
                .Where(i => i.HomeSection.Code == code && i.Product.IsActive)
                .OrderBy(i => i.SortOrder)
                .Select(i => i.Product)
                .ToList();
        }

        public List<Product> Search(string? category, string? search, string? brand)
        {
            var query = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Where(p => p.IsActive);

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(p => p.Category.Name == category);
            }

            if (!string.IsNullOrEmpty(brand))
            {
                query = query.Where(p => p.Brand.Name == brand);
            }

            if (!string.IsNullOrEmpty(search))
            {
                // lowercase both sides so "macbook" finds "MacBook"
                string term = search.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(term));
            }

            return query.OrderBy(p => p.Name).ToList();
        }

        // Suggestions for the search box: exact name first, then names that start
        // with the term, then names that contain it, then close spellings.
        public List<Product> SearchWithTypos(string term, int limit)
        {
            string needle = term.ToLower().Trim();

            if (needle.Length == 0)
            {
                return new List<Product>();
            }

            var products = _db.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Where(p => p.IsActive)
                .ToList();

            var scored = new List<Product>();
            var scores = new Dictionary<int, int>();

            foreach (var product in products)
            {
                string name = product.Name.ToLower();
                int score = 0;

                if (name == needle)
                {
                    score = 100;
                }
                else if (name.StartsWith(needle))
                {
                    score = 90;
                }
                else if (name.Contains(needle))
                {
                    score = 80;
                }
                else
                {
                    string[] words = name.Split(' ');

                    foreach (var word in words)
                    {
                        if (word.Length > 0 && word.StartsWith(needle))
                        {
                            score = 70;
                        }
                    }

                    if (score == 0 && needle.Length >= 3)
                    {
                        foreach (var word in words)
                        {
                            if (word.Length == 0) { continue; }

                            int distance = TextMatch.Distance(word, needle);

                            if (distance <= 2)
                            {
                                score = Math.Max(score, 60 - distance);
                            }
                        }

                        // "macbock neo": every word of the term has to find a close word in the name
                        string[] typed = needle.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (score == 0 && typed.Length > 1)
                        {
                            bool allFound = true;

                            foreach (var part in typed)
                            {
                                bool found = false;

                                foreach (var word in words)
                                {
                                    if (word.Contains(part) || TextMatch.Distance(word, part) <= 2)
                                    {
                                        found = true;
                                    }
                                }

                                if (!found) { allFound = false; }
                            }

                            if (allFound) { score = 50; }
                        }

                        int brandDistance = TextMatch.Distance(product.Brand.Name.ToLower(), needle);

                        if (brandDistance <= 2)
                        {
                            score = Math.Max(score, 40 - brandDistance);
                        }
                    }
                }

                if (score > 0)
                {
                    scored.Add(product);
                    scores[product.ProductId] = score;
                }
            }

            return scored
                .OrderByDescending(p => scores[p.ProductId])
                .ThenBy(p => p.Name)
                .Take(limit)
                .ToList();
        }

        // a real offer: the product has a was-price that is higher than what we sell it for
        public List<Product> GetOffers()
        {
            return _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Where(p => p.IsActive && p.WasPrice != null && p.WasPrice > p.Price)
                .OrderByDescending(p => p.WasPrice - p.Price)
                .ToList();
        }

        // The filter column sends three lists: categories, brands and price bands.
        // Inside one list the choices are "or" (a product in Laptops or Monitors),
        // and between the lists it is "and" (a laptop that is also under 5,000).
        public List<Product> Filter(List<string> categories, List<string> brands, List<string> priceBands, string? search, bool offersOnly)
        {
            var query = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Where(p => p.IsActive);

            if (offersOnly)
            {
                query = query.Where(p => p.WasPrice != null && p.WasPrice > p.Price);
            }

            if (categories.Count > 0)
            {
                query = query.Where(p => categories.Contains(p.Category.Name));
            }

            if (brands.Count > 0)
            {
                query = query.Where(p => brands.Contains(p.Brand.Name));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.ToLower().Trim();
                query = query.Where(p => p.Name.ToLower().Contains(term));
            }

            var products = new List<Product>();

            if (priceBands.Count == 0)
            {
                products = query.ToList();
            }
            else
            {
                // one query per chosen range, then the lists are put together
                foreach (var code in priceBands)
                {
                    var band = PriceBands.Find(code);

                    if (band == null)
                    {
                        continue;
                    }

                    decimal low = band.Min;

                    if (band.OpenEnded)
                    {
                        // the last band has no upper edge: nothing above Price's decimal(10,2) range
                        var above = query.Where(p => p.Price >= low).ToList();
                        products.AddRange(above);
                    }
                    else
                    {
                        decimal high = band.Max;
                        var inside = query.Where(p => p.Price >= low && p.Price < high).ToList();
                        products.AddRange(inside);
                    }
                }

                // a product can only fall in one range, but never list it twice
                products = products.GroupBy(p => p.ProductId).Select(g => g.First()).ToList();
            }

            if (offersOnly)
            {
                return products.OrderByDescending(p => p.WasPrice - p.Price).ToList();
            }

            return products.OrderBy(p => p.Name).ToList();
        }

        public List<ProductReview> GetReviews(int productId)
        {
            return _db.ProductReviews
                .Include(r => r.User)
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }

        public ProductReview? GetReview(int productId, int userId)
        {
            return _db.ProductReviews.FirstOrDefault(r => r.ProductId == productId && r.UserId == userId);
        }

        public void AddReview(ProductReview review)
        {
            _db.ProductReviews.Add(review);
        }

        // the average and the count live on the product row, so the cards can show them
        public void RecalculateRating(int productId)
        {
            var product = _db.Products.FirstOrDefault(p => p.ProductId == productId);

            if (product == null)
            {
                return;
            }

            var reviews = _db.ProductReviews.Where(r => r.ProductId == productId).ToList();

            product.ReviewCount = reviews.Count;

            if (reviews.Count == 0)
            {
                product.RatingAvg = 0;
            }
            else
            {
                decimal total = 0;

                foreach (var review in reviews)
                {
                    total = total + review.Rating;
                }

                product.RatingAvg = Math.Round(total / reviews.Count, 2);
            }
        }

        public List<Product> GetLowStock(int limit)
        {
            return _db.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Where(p => p.StockQty <= limit)
                .OrderBy(p => p.StockQty)
                .ToList();
        }

        public Product? GetById(int id)
        {
            return _db.Products.FirstOrDefault(p => p.ProductId == id);
        }

        public Product? GetDetails(int id)
        {
            return _db.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Specifications)
                .FirstOrDefault(p => p.ProductId == id);
        }

        public int CountByCategory(int categoryId)
        {
            return _db.Products.Count(p => p.CategoryId == categoryId && p.IsActive);
        }

        public int CountByBrand(int brandId)
        {
            return _db.Products.Count(p => p.BrandId == brandId && p.IsActive);
        }

        public void Add(Product product)
        {
            _db.Products.Add(product);
        }

        public void AddImage(ProductImage image)
        {
            _db.ProductImages.Add(image);
        }

        public void Update(Product product)
        {
            _db.Products.Update(product);
        }

        public int Count()
        {
            return _db.Products.Count();
        }

        public int CountLowStock(int limit)
        {
            return _db.Products.Count(p => p.StockQty <= limit);
        }
    }
}
