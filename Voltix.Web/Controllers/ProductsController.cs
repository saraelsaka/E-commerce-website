using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Voltix.Data.Entities;
using Voltix.Services.Helpers;
using Voltix.Services.Interfaces;
using Voltix.Web.ViewModels;

namespace Voltix.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // /Products?category=Laptops&category=Tablets&brand=Apple&price=under-5000&q=mac
        public IActionResult Index(string[]? category, string[]? brand, string[]? price, string? q)
        {
            var categories = Clean(category);
            var brands = Clean(brand);
            var prices = Clean(price);

            var model = new ProductListViewModel();
            model.FilterAction = "/Products";
            model.Products = _unitOfWork.Products.Filter(categories, brands, prices, q, false);

            // a mistyped word still finds the product, so the page is not empty for nothing
            if (model.Products.Count == 0 && !string.IsNullOrWhiteSpace(q) && q.Trim().Length >= 3)
            {
                model.Products = _unitOfWork.Products.SearchWithTypos(q, 24);
            }

            model.Categories = _unitOfWork.Categories.GetForMenu();
            model.Brands = _unitOfWork.Brands.GetAll();
            model.SelectedCategories = categories;
            model.SelectedBrands = brands;
            model.SelectedPrices = prices;
            model.PriceBands = PriceBands.All();

            // one ticked box still gives the page its title
            if (categories.Count == 1) { model.Category = categories[0]; }
            if (brands.Count == 1) { model.Brand = brands[0]; }

            model.Search = q;
            model.AllCount = _unitOfWork.Products.Search(null, null, null).Count;

            foreach (var menuCategory in model.Categories)
            {
                model.CategoryCounts[menuCategory.CategoryId] = _unitOfWork.Products.CountByCategory(menuCategory.CategoryId);
            }

            foreach (var menuBrand in model.Brands)
            {
                model.BrandCounts[menuBrand.BrandId] = _unitOfWork.Products.CountByBrand(menuBrand.BrandId);
            }

            var userId = CurrentUserId();
            if (userId != null)
            {
                model.WishlistIds = _unitOfWork.Wishlist.GetProductIds(userId.Value);
            }

            return View(model);
        }

        public IActionResult Details(int id)
        {
            var product = _unitOfWork.Products.GetDetails(id);

            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Wishlisted = false;
            ViewBag.Reviews = _unitOfWork.Products.GetReviews(id);
            // who has an order with this product, for the verified badge on a review
            ViewBag.BuyerIds = _unitOfWork.Products.GetBuyerIds(id);
            ViewBag.MyRating = 0;

            var userId = CurrentUserId();
            if (userId != null)
            {
                ViewBag.Wishlisted = _unitOfWork.Wishlist.IsSaved(userId.Value, id);

                var myReview = _unitOfWork.Products.GetReview(id, userId.Value);
                if (myReview != null)
                {
                    ViewBag.MyRating = myReview.Rating;
                    ViewBag.MyComment = myReview.Comment;
                }
            }

            return View(product);
        }

        // the stars and the box under the product page
        [HttpPost]
        public IActionResult AddReview(int productId, int rating, string? comment)
        {
            var product = _unitOfWork.Products.GetById(productId);

            if (product == null)
            {
                return NotFound();
            }

            var userId = CurrentUserId();

            if (userId == null)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Products/Details/" + productId });
            }

            if (rating < 1 || rating > 5)
            {
                TempData["ReviewError"] = true;
                return RedirectToAction("Details", new { id = productId });
            }

            string text = (comment ?? "").Trim();

            if (text.Length > 600)
            {
                text = text.Substring(0, 600);
            }

            var existing = _unitOfWork.Products.GetReview(productId, userId.Value);

            if (existing == null)
            {
                var review = new ProductReview();
                review.ProductId = productId;
                review.UserId = userId.Value;
                review.Rating = rating;
                review.Comment = text.Length == 0 ? null : text;
                review.CreatedAt = DateTime.Now;
                _unitOfWork.Products.AddReview(review);
            }
            else
            {
                // one review per customer: writing again replaces the old one
                existing.Rating = rating;
                existing.Comment = text.Length == 0 ? null : text;
                existing.CreatedAt = DateTime.Now;
            }

            _unitOfWork.Save();

            // the average on the product row is what the cards show
            _unitOfWork.Products.RecalculateRating(productId);
            _unitOfWork.Save();

            TempData["ReviewDone"] = true;

            return RedirectToAction("Details", new { id = productId });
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
