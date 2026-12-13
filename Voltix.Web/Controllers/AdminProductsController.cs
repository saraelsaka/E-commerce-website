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

        public AdminProductsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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

            _unitOfWork.Products.Add(product);
            _unitOfWork.Save();

            if (!string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                var image = new ProductImage();
                image.ProductId = product.ProductId;
                image.Url = model.ImageUrl;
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

            var image = product.Images.OrderBy(i => i.SortOrder).FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                if (image == null)
                {
                    image = new ProductImage();
                    image.ProductId = product.ProductId;
                    image.Url = model.ImageUrl;
                    image.AltText = product.Name;
                    image.IsPrimary = true;
                    image.SortOrder = 1;
                    _unitOfWork.Products.AddImage(image);
                }
                else
                {
                    image.Url = model.ImageUrl;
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
