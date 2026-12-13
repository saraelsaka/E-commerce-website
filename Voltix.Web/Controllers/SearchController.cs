using Microsoft.AspNetCore.Mvc;
using Voltix.Services.Interfaces;

namespace Voltix.Web.Controllers
{
    public class SearchController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public SearchController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET /Search/Suggest?term=macb
        // Returns a short list for the drop-down under the search box.
        [HttpGet]
        public IActionResult Suggest(string? term)
        {
            string clean = (term ?? "").Trim();

            // the box is public, so keep the work small and the answer short
            if (clean.Length < 2)
            {
                return Json(new object[0]);
            }

            if (clean.Length > 40)
            {
                clean = clean.Substring(0, 40);
            }

            var products = _unitOfWork.Products.SearchWithTypos(clean, 8);

            var items = new List<object>();

            foreach (var product in products)
            {
                var image = product.Images.FirstOrDefault(i => i.IsPrimary) ?? product.Images.FirstOrDefault();

                items.Add(new
                {
                    id = product.ProductId,
                    name = product.Name,
                    brand = product.Brand.Name,
                    price = product.Price.ToString("N0"),
                    image = image != null ? "/" + image.Url : "/assets/img/p-macbook-neo-13.jpg",
                    url = "/Products/Details/" + product.ProductId
                });
            }

            return Json(items);
        }
    }
}
