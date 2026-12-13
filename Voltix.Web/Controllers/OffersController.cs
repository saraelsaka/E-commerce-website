using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Voltix.Services.Helpers;
using Voltix.Services.Interfaces;
using Voltix.Web.ViewModels;

namespace Voltix.Web.Controllers
{
    public class OffersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OffersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // /Offers: only products that really have a was-price above the current price,
        // and the same filter column as the products page works inside them
        public IActionResult Index(string[]? category, string[]? brand, string[]? price)
        {
            var categories = Clean(category);
            var brands = Clean(brand);
            var prices = Clean(price);

            var model = new ProductListViewModel();
            model.OffersOnly = true;
            model.FilterAction = "/Offers";
            model.Products = _unitOfWork.Products.Filter(categories, brands, prices, null, true);
            model.Categories = _unitOfWork.Categories.GetForMenu();
            model.Brands = _unitOfWork.Brands.GetAll();
            model.SelectedCategories = categories;
            model.SelectedBrands = brands;
            model.SelectedPrices = prices;
            model.PriceBands = PriceBands.All();

            if (categories.Count == 1) { model.Category = categories[0]; }
            if (brands.Count == 1) { model.Brand = brands[0]; }

            var userId = CurrentUserId();
            if (userId != null)
            {
                model.WishlistIds = _unitOfWork.Wishlist.GetProductIds(userId.Value);
            }

            return View(model);
        }

        private static List<string> Clean(string[]? values)
        {
            var list = new List<string>();

            if (values == null)
            {
                return list;
            }

            foreach (var value in values)
            {
                if (!string.IsNullOrWhiteSpace(value) && !list.Contains(value))
                {
                    list.Add(value.Trim());
                }
            }

            return list;
        }

        private int? CurrentUserId()
        {
            var text = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (text == null)
            {
                return null;
            }

            return int.Parse(text);
        }
    }
}
