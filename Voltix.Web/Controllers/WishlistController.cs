using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Voltix.Services.Interfaces;
using Voltix.Web.ViewModels;

namespace Voltix.Web.Controllers
{
    [Authorize]
    public class WishlistController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public WishlistController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private int CurrentUserId()
        {
            string id = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            return int.Parse(id);
        }

        public IActionResult Index()
        {
            var model = new WishlistViewModel();
            model.Items = _unitOfWork.Wishlist.GetByUser(CurrentUserId());
            return View(model);
        }

        // called by the heart button on the cards
        [HttpPost]
        public IActionResult Toggle(int productId)
        {
            var saved = _unitOfWork.Wishlist.Toggle(CurrentUserId(), productId);
            var count = _unitOfWork.Wishlist.Count(CurrentUserId());

            return Json(new { saved = saved, count = count });
        }

        // the Remove button on the wishlist page
        [HttpPost]
        public IActionResult Remove(int productId)
        {
            _unitOfWork.Wishlist.Toggle(CurrentUserId(), productId);

            return RedirectToAction("Index");
        }
    }
}
