using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Voltix.Services.Interfaces;
using Voltix.Web.Models;
using Voltix.Web.ViewModels;

namespace Voltix.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public HomeController(IUnitOfWork unitOfWork, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _env = env;
        }

        public IActionResult Index()
        {
            var model = new HomeViewModel();
            model.NewArrivals = _unitOfWork.Products.GetByHomeSection("new-arrivals");
            // best sellers are the products customers actually bought, not a fixed list
            model.BestSellers = _unitOfWork.Products.GetBestSellersBySales(8);

            // if a shelf comes back empty we still show something
            if (model.NewArrivals.Count == 0)
            {
                model.NewArrivals = _unitOfWork.Products.GetNewest(8);
            }

            if (model.BestSellers.Count == 0)
            {
                model.BestSellers = _unitOfWork.Products.GetBestSellers(8);
            }

            if (model.BestSellers.Count == 0)
            {
                model.BestSellers = _unitOfWork.Products.GetByHomeSection("best-sellers");
            }

            model.Categories = _unitOfWork.Categories.GetForMenu();

            // the strip is for the companies the shop sells: Voltix is the shop itself
            model.Brands = _unitOfWork.Brands.GetAll()
                .Where(b => b.Name != "Voltix")
                .ToList();

            // a brand shows its logo only when the file is in wwwroot/assets/img/brands,
            // otherwise the strip keeps the brand name as text
            foreach (var brand in model.Brands)
            {
                string slug = brand.Name.ToLower().Replace(" ", "-");
                string folder = Path.Combine(_env.WebRootPath, "assets", "img", "brands");

                // the png is the trimmed copy, the svg is the sharp original
                if (System.IO.File.Exists(Path.Combine(folder, slug + ".png")))
                {
                    model.BrandLogos[brand.Name] = "/assets/img/brands/" + slug + ".png";
                }
                else if (System.IO.File.Exists(Path.Combine(folder, slug + ".svg")))
                {
                    model.BrandLogos[brand.Name] = "/assets/img/brands/" + slug + ".svg";
                }
            }

            var userId = CurrentUserId();
            if (userId != null)
            {
                model.WishlistIds = _unitOfWork.Wishlist.GetProductIds(userId.Value);
            }

            return View(model);
        }

        // the page a visitor lands on when an address does not exist
        [Route("/Home/NotFound")]
        public IActionResult NotFoundPage()
        {
            Response.StatusCode = 404;
            return View("NotFound");
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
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
