using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;
using Voltix.Web.Helpers;

namespace Voltix.Web.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartController(IUnitOfWork unitOfWork)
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
            var cart = _unitOfWork.Carts.GetOrCreateCart(CurrentUserId());
            var items = _unitOfWork.Carts.GetItems(cart.CartId);

            return View(items);
        }

        // the header badge reads this after an add
        [HttpGet]
        public IActionResult Count()
        {
            var count = _unitOfWork.Carts.GetItemCount(CurrentUserId());
            return Json(new { count = count });
        }

        // The page sends this with fetch, so the customer stays where they are and
        // only the small badge changes. A browser without JavaScript still gets the
        // old redirect, because the same form works without it.
        [HttpPost]
        public IActionResult Add(int productId, int quantity)
        {
            bool fromScript = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            if (quantity < 1) { quantity = 1; }

            var product = _unitOfWork.Products.GetById(productId);

            if (product == null)
            {
                if (fromScript)
                {
                    return Json(new { ok = false, message = "This product is not available", count = _unitOfWork.Carts.GetItemCount(CurrentUserId()) });
                }

                return RedirectToAction("Index");
            }

            // never put more in the cart than the shop actually has
            if (product.StockQty <= 0)
            {
                if (fromScript)
                {
                    return Json(new { ok = false, message = "Out of stock", count = _unitOfWork.Carts.GetItemCount(CurrentUserId()), stock = 0 });
                }

                TempData["CartMessage"] = Messages.Pick(Request, "غير متوفر", "Out of stock");
                return RedirectToAction("Index");
            }

            var cart = _unitOfWork.Carts.GetOrCreateCart(CurrentUserId());
            var item = _unitOfWork.Carts.GetItemByProduct(cart.CartId, productId);

            int already = item == null ? 0 : item.Quantity;
            int wanted = already + quantity;
            bool reduced = false;

            if (wanted > product.StockQty)
            {
                wanted = product.StockQty;
                reduced = true;
            }

            if (item == null)
            {
                item = new CartItem();
                item.CartId = cart.CartId;
                item.ProductId = productId;
                item.Quantity = wanted;
                _unitOfWork.Carts.AddItem(item);
            }
            else
            {
                item.Quantity = wanted;
            }

            _unitOfWork.Save();

            if (fromScript)
            {
                return Json(new
                {
                    ok = true,
                    message = reduced ? "The quantity was reduced to what is in stock." : "Added to cart",
                    count = _unitOfWork.Carts.GetItemCount(CurrentUserId()),
                    quantity = wanted,
                    stock = product.StockQty
                });
            }

            TempData["CartMessage"] = reduced
                ? Messages.Pick(Request, "تم تقليل الكمية إلى المتاح في المخزون.", "The quantity was reduced to what is in stock.")
                : Messages.Pick(Request, "تمت الإضافة إلى السلة", "Added to cart");

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Update(int cartItemId, int quantity)
        {
            var item = _unitOfWork.Carts.GetItem(cartItemId);

            if (item == null || quantity < 1)
            {
                return RedirectToAction("Index");
            }

            var product = _unitOfWork.Products.GetById(item.ProductId);
            int stock = product == null ? 0 : product.StockQty;

            if (stock <= 0)
            {
                TempData["CartMessage"] = Messages.Pick(Request, "غير متوفر", "Out of stock");
                return RedirectToAction("Index");
            }

            if (quantity > stock)
            {
                // ask for more than the shelf has: take the shelf and say so
                quantity = stock;
                TempData["CartMessage"] = Messages.Pick(Request,
                    "المتاح في المخزون " + stock + " قطعة فقط.",
                    "Only " + stock + " left in stock.");
            }

            item.Quantity = quantity;
            _unitOfWork.Save();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int cartItemId)
        {
            var item = _unitOfWork.Carts.GetItem(cartItemId);

            if (item != null)
            {
                _unitOfWork.Carts.RemoveItem(item);
                _unitOfWork.Save();
            }

            return RedirectToAction("Index");
        }
    }
}
