using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;
using Voltix.Web.ViewModels;
using Voltix.Web.Helpers;

namespace Voltix.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminProductsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public AdminProductsController(IUnitOfWork unitOfWork, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _env = env;
        }

        // 2 MB is plenty for a product photo and keeps the request small
        private const long MaxImageBytes = 2 * 1024 * 1024;

        private static readonly string[] AllowedImageTypes = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

        /// <summary>
        /// Copies the picture the admin picked into wwwroot/assets/img/uploads under a
        /// name of its own, and returns the path the product row keeps.
        /// Returns null and adds a model error when the file is the wrong kind or too big.
        /// </summary>
        private string? SaveProductImage(IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedImageTypes.Contains(extension))
            {
                ModelState.AddModelError("ImageFile", Messages.Pick(Request,
                    "الملف لازم يكون صورة بصيغة jpg أو png أو webp أو gif.",
                    "The file must be an image: jpg, png, webp or gif."));
                return null;
            }

            if (file.Length > MaxImageBytes)
            {
                ModelState.AddModelError("ImageFile", Messages.Pick(Request,
                    "حجم الصورة أكبر من 2 ميجابايت.",
                    "The image is larger than 2 MB."));
                return null;
            }

            string folder = Path.Combine(_env.WebRootPath, "assets", "img", "uploads");
            Directory.CreateDirectory(folder);

            // a name of its own, so two products can both have photo.jpg
            string name = Guid.NewGuid().ToString("N") + extension;
            string fullPath = Path.Combine(folder, name);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return "assets/img/uploads/" + name;
        }

        private void FillLists()
        {
            ViewBag.Categories = _unitOfWork.Categories.GetAll();
            ViewBag.Brands = _unitOfWork.Brands.GetAll();
        }

        public IActionResult Index()
        {
            var products = _unitOfWork.Products.GetAll();
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            FillLists();
            return View(new AdminProductViewModel());
        }

        [HttpPost]
        public IActionResult Create(AdminProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ValidationText.Translate(ModelState, Request);
                FillLists();
                return View(model);
            }

            var product = new Product();
            product.Name = model.Name;
            product.Slug = model.Name.Replace(" ", "-").ToLower();
            product.CategoryId = model.CategoryId;
            product.BrandId = model.BrandId;
            product.Price = model.Price;
            product.WasPrice = model.WasPrice;
            product.StockQty = model.StockQty;
            product.Description = model.Description;
            product.IsActive = true;
            product.CreatedAt = DateTime.Now;

            string? uploaded = SaveProductImage(model.ImageFile);

            if (uploaded == null && ModelState.IsValid == false)
            {
                FillLists();
                return View(model);
            }

            _unitOfWork.Products.Add(product);
            _unitOfWork.Save();

            string? path = uploaded;

            if (path == null && !string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                path = model.ImageUrl;
            }

            if (!string.IsNullOrWhiteSpace(path))
            {
                var image = new ProductImage();
                image.ProductId = product.ProductId;
                image.Url = path;
                image.AltText = product.Name;
                image.IsPrimary = true;
                image.SortOrder = 1;
                _unitOfWork.Products.AddImage(image);
                _unitOfWork.Save();
            }

            TempData["Done"] = Messages.Pick(Request, "تم إضافة المنتج.", "Product added.");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _unitOfWork.Products.GetDetails(id);

            if (product == null)
            {
                return NotFound();
            }

            FillLists();

            var model = new AdminProductViewModel();
            model.ProductId = product.ProductId;
            model.Name = product.Name;
            model.CategoryId = product.CategoryId;
            model.BrandId = product.BrandId;
            model.Price = product.Price;
            model.WasPrice = product.WasPrice;
            model.StockQty = product.StockQty;
            model.Description = product.Description;

            var image = product.Images.OrderBy(i => i.SortOrder).FirstOrDefault();
            if (image != null)
            {
                model.ImageUrl = image.Url;
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(AdminProductViewModel model)
        {
            var product = _unitOfWork.Products.GetDetails(model.ProductId);

            if (product == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ValidationText.Translate(ModelState, Request);
                FillLists();
                return View(model);
            }

            product.Name = model.Name;
            product.Slug = model.Name.Replace(" ", "-").ToLower();
            product.CategoryId = model.CategoryId;
            product.BrandId = model.BrandId;
            product.Price = model.Price;
            product.WasPrice = model.WasPrice;
            product.StockQty = model.StockQty;
            product.Description = model.Description;
            product.UpdatedAt = DateTime.Now;

            _unitOfWork.Products.Update(product);

            string? uploaded = SaveProductImage(model.ImageFile);

            if (uploaded == null && ModelState.IsValid == false)
            {
                FillLists();
                return View(model);
            }

            var image = product.Images.OrderBy(i => i.SortOrder).FirstOrDefault();

            string? path = uploaded;

            if (path == null && !string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                path = model.ImageUrl;
            }

            if (!string.IsNullOrWhiteSpace(path))
            {
                if (image == null)
                {
                    image = new ProductImage();
                    image.ProductId = product.ProductId;
                    image.Url = path;
                    image.AltText = product.Name;
                    image.IsPrimary = true;
                    image.SortOrder = 1;
                    _unitOfWork.Products.AddImage(image);
                }
                else
                {
                    image.Url = path;
                }
            }

            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request, "تم تعديل المنتج.", "Product updated.");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = _unitOfWork.Products.GetAll().FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _unitOfWork.Products.GetById(id);

            if (product != null)
            {
                // orders that are already placed keep their own copy of the name and price,
                // so we hide the product instead of deleting the row
                product.IsActive = false;
                _unitOfWork.Products.Update(product);
                _unitOfWork.Save();
            }

            TempData["Done"] = Messages.Pick(Request, "تم إخفاء المنتج من المتجر.", "Product hidden from the store.");
            return RedirectToAction("Index");
        }
    }
}
