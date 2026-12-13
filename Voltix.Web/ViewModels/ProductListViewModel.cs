using Voltix.Data.Entities;
using Voltix.Services.Helpers;

namespace Voltix.Web.ViewModels
{
    public class ProductListViewModel
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Brand> Brands { get; set; } = new List<Brand>();
        public List<int> WishlistIds { get; set; } = new List<int>();
        public Dictionary<int, int> CategoryCounts { get; set; } = new Dictionary<int, int>();
        public Dictionary<int, int> BrandCounts { get; set; } = new Dictionary<int, int>();
        public string? Category { get; set; }
        public string? Brand { get; set; }
        public string? Search { get; set; }
        public int AllCount { get; set; }

        // the boxes that are ticked in the filter column
        public List<string> SelectedCategories { get; set; } = new List<string>();
        public List<string> SelectedBrands { get; set; } = new List<string>();
        public List<string> SelectedPrices { get; set; } = new List<string>();
        public List<PriceBand> PriceBands { get; set; } = new List<PriceBand>();

        /// <summary>/Products or /Offers: where the filter form sends the visitor.</summary>
        public string FilterAction { get; set; } = "/Products";
        public bool OffersOnly { get; set; }
    }
}
