using Voltix.Data.Entities;

namespace Voltix.Web.ViewModels
{
    public class HomeViewModel
    {
        public List<Product> NewArrivals { get; set; } = new List<Product>();
        public List<Product> BestSellers { get; set; } = new List<Product>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Brand> Brands { get; set; } = new List<Brand>();
        // brand name -> logo file under wwwroot, filled only when the file is really there
        public Dictionary<string, string> BrandLogos { get; set; } = new Dictionary<string, string>();
        public List<int> WishlistIds { get; set; } = new List<int>();
    }
}
