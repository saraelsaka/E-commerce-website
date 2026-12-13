using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;
using Voltix.Web.ViewModels;
using Voltix.Web.Helpers;

namespace Voltix.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCategoriesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminCategoriesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var categories = _unitOfWork.Categories.GetAll();
            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new AdminCategoryViewModel());
        }

        [HttpPost]
        public IActionResult Create(AdminCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ValidationText.Translate(ModelState, Request);
                return View(model);
            }

            var category = new Category();
            category.Name = model.Name;
            category.Slug = model.Name.Replace(" ", "-").ToLower();
            category.Description = model.Description;
            category.ShowInMenu = model.ShowInMenu;
            category.SortOrder = model.SortOrder;

            _unitOfWork.Categories.Add(category);
            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request, "تم إضافة القسم.", "Category added.");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = _unitOfWork.Categories.GetById(id);

            if (category == null)
            {
                return NotFound();
            }

            var model = new AdminCategoryViewModel();
            model.CategoryId = category.CategoryId;
            model.Name = category.Name;
            model.Description = category.Description;
            model.ShowInMenu = category.ShowInMenu;
            model.SortOrder = category.SortOrder;

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(AdminCategoryViewModel model)
        {
            var category = _unitOfWork.Categories.GetById(model.CategoryId);

            if (category == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ValidationText.Translate(ModelState, Request);
                return View(model);
            }

            category.Name = model.Name;
            category.Slug = model.Name.Replace(" ", "-").ToLower();
            category.Description = model.Description;
            category.ShowInMenu = model.ShowInMenu;
            category.SortOrder = model.SortOrder;

            _unitOfWork.Categories.Update(category);
            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request, "تم تعديل القسم.", "Category updated.");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var category = _unitOfWork.Categories.GetById(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _unitOfWork.Categories.GetById(id);

            if (category == null)
            {
                return RedirectToAction("Index");
            }

            var products = _unitOfWork.Products.GetAll().Where(p => p.CategoryId == id).ToList();

            if (products.Count > 0)
            {
                TempData["Error"] = Messages.Pick(Request,
                    "لا يمكن حذف قسم يحتوي على " + products.Count + " منتج. انقل المنتجات أولًا.",
                    "This category still holds " + products.Count + " products. Move them first.");
                return RedirectToAction("Index");
            }

            _unitOfWork.Categories.Delete(category);
            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request, "تم مسح القسم.", "Category deleted.");
            return RedirectToAction("Index");
        }
    }
}
