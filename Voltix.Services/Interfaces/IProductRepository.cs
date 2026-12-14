using Voltix.Data.Entities;

namespace Voltix.Services.Interfaces
{
    public interface IProductRepository
    {
        List<Product> GetAll();
        List<Product> GetNewest(int count);
        List<Product> GetBestSellers(int count);
        List<Product> GetByHomeSection(string code);
        List<Product> GetBestSellersBySales(int count);
        List<int> GetBuyerIds(int productId);
        List<Product> Search(string? category, string? search, string? brand);
        List<Product> GetLowStock(int limit);
        List<Product> GetOffers();

        // the filter column: any number of categories, brands and price ranges
        List<Product> Filter(List<string> categories, List<string> brands, List<string> priceBands, string? search, bool offersOnly);

        // reviews
        List<ProductReview> GetReviews(int productId);
        ProductReview? GetReview(int productId, int userId);
        void AddReview(ProductReview review);
        void RecalculateRating(int productId);
        List<Product> SearchWithTypos(string term, int limit);
        Product? GetById(int id);
        Product? GetDetails(int id);
        int CountByCategory(int categoryId);
        int CountByBrand(int brandId);
        void Add(Product product);
        void AddImage(ProductImage image);
        void Update(Product product);
        int Count();
        int CountLowStock(int limit);
    }
}
