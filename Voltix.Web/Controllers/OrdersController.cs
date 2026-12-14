using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;
using Voltix.Web.ViewModels;
using Voltix.Web.Helpers;

namespace Voltix.Web.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPaymentService _paymentService;

        public OrdersController(IUnitOfWork unitOfWork, IPaymentService paymentService)
        {
            _unitOfWork = unitOfWork;
            _paymentService = paymentService;
        }

        private int CurrentUserId()
        {
            string id = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            return int.Parse(id);
        }

        public IActionResult Index()
        {
            var orders = _unitOfWork.Orders.GetByUser(CurrentUserId());
            return View(orders);
        }

        public IActionResult Details(int id)
        {
            var order = _unitOfWork.Orders.GetDetails(id, CurrentUserId());

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        public IActionResult Checkout()
        {
            var model = BuildCheckoutModel(CurrentUserId());

            if (model == null)
            {
                return RedirectToAction("Index", "Cart");
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            int userId = CurrentUserId();

            var cart = _unitOfWork.Carts.GetCartByUserId(userId);

            if (cart == null)
            {
                return RedirectToAction("Index", "Cart");
            }

            var items = _unitOfWork.Carts.GetItems(cart.CartId);

            if (items.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            // the shelf is checked again here, because the cart may be older than the stock
            foreach (var item in items)
            {
                if (item.Quantity > item.Product.StockQty)
                {
                    TempData["CartMessage"] = Messages.Pick(Request,
                        "الكمية المطلوبة من " + item.Product.Name + " أكبر من المتاح (" + item.Product.StockQty + ").",
                        "Only " + item.Product.StockQty + " of " + item.Product.Name + " are in stock.");
                    return RedirectToAction("Index", "Cart");
                }
            }

            if (string.IsNullOrWhiteSpace(model.RecipientName) || string.IsNullOrWhiteSpace(model.Phone) ||
                string.IsNullOrWhiteSpace(model.Street) || string.IsNullOrWhiteSpace(model.City))
            {
                TempData["Error"] = Messages.Pick(Request,
                    "أدخل اسم المستلم ورقم الهاتف والعنوان.",
                    "Enter the recipient name, the phone number and the address.");
                return RedirectToAction("Checkout");
            }

            if (model.GovernorateId == 0 || model.PaymentMethodId == 0)
            {
                TempData["Error"] = Messages.Pick(Request,
                    "اختر المحافظة وطريقة الدفع.",
                    "Choose the governorate and the payment method.");
                return RedirectToAction("Checkout");
            }

            decimal subtotal = 0;

            foreach (var item in items)
            {
                subtotal = subtotal + (item.Product.Price * item.Quantity);
            }

            // Subtotal is decimal(10,2) in SQL Server: stop before a value that cannot be stored
            if (subtotal > 99999999.99m)
            {
                TempData["Error"] = Messages.Pick(Request,
                    "إجمالي السلة أكبر من الحد الذي تقبله قاعدة البيانات.",
                    "The cart total is above the largest value the database accepts.");
                return RedirectToAction("Checkout");
            }

            decimal deliveryFee = 50;
            if (subtotal >= 5000) { deliveryFee = 0; }

            // the discount code, checked again here: the page is not trusted
            var promo = FindValidPromoCode(model.PromoCode);
            decimal discount = 0;

            if (promo != null)
            {
                discount = Math.Round(subtotal * promo.PercentOff / 100m, 2);
            }

            if (model.ApplyOnly)
            {
                // "Apply code": show the new total on the same page, order nothing yet
                var again = BuildCheckoutModel(userId);

                if (again == null)
                {
                    return RedirectToAction("Index", "Cart");
                }

                again.RecipientName = model.RecipientName;
                again.Phone = model.Phone;
                again.Street = model.Street;
                again.City = model.City;
                again.GovernorateId = model.GovernorateId;
                again.PaymentMethodId = model.PaymentMethodId;
                again.PromoCode = model.PromoCode;
                again.PromoDiscount = discount;
                again.PromoMessage = promo != null ? "Code applied" : "That code is not valid";

                return View(again);
            }

            decimal total = subtotal + deliveryFee - discount;

            var paymentMethod = _unitOfWork.Orders.GetPaymentMethods()
                .FirstOrDefault(p => p.PaymentMethodId == model.PaymentMethodId);

            if (paymentMethod == null)
            {
                TempData["Error"] = Messages.Pick(Request,
                    "طريقة الدفع غير موجودة.",
                    "That payment method does not exist.");
                return RedirectToAction("Checkout");
            }

            bool isCard = paymentMethod.Name.ToLower().Contains("visa");

            string orderNumber = _unitOfWork.Orders.NextOrderNumber();
            string sessionUrl = "";

            if (isCard)
            {
                if (!_paymentService.IsConfigured())
                {
                    TempData["Error"] = Messages.Pick(Request,
                        "الدفع بالبطاقة غير متاح حاليًا. اختر الدفع عند الاستلام.",
                        "Card payment is not available right now. Choose cash on delivery.");
                    return RedirectToAction("Checkout");
                }

                // the customer pays on Stripe's page, then comes back to CheckoutSuccess
                string successUrl = Url.Action("CheckoutSuccess", "Orders", new { orderNumber = orderNumber }, Request.Scheme)
                    + "&session_id={CHECKOUT_SESSION_ID}";
                string cancelUrl = Url.Action("Checkout", "Orders", null, Request.Scheme) ?? "";

                var session = await _paymentService.CreateCheckoutSessionAsync(total, "egp", "Voltix order " + orderNumber, orderNumber, successUrl, cancelUrl);

                if (!session.Success)
                {
                    TempData["Error"] = Messages.Pick(Request,
                        session.Message + " لم يُسجَّل الطلب، اختر الدفع عند الاستلام.",
                        session.Message + " The order was not saved, choose cash on delivery.");
                    return RedirectToAction("Checkout");
                }

                sessionUrl = session.Url;
            }

            var pending = _unitOfWork.Orders.GetStatusByName("Pending");

            if (pending == null)
            {
                TempData["Error"] = Messages.Pick(Request,
                    "حالة الطلب Pending غير موجودة في قاعدة البيانات.",
                    "The Pending order status is missing from the database.");
                return RedirectToAction("Checkout");
            }

            var order = new Order();
            order.OrderNumber = orderNumber;
            order.UserId = userId;
            order.StatusId = pending.StatusId;
            order.PaymentMethodId = model.PaymentMethodId;
            order.RecipientName = model.RecipientName;
            order.Phone = model.Phone;
            order.Street = model.Street;
            order.City = model.City;
            order.GovernorateId = model.GovernorateId;
            order.Subtotal = subtotal;
            order.DeliveryFee = deliveryFee;
            order.DiscountAmount = discount;
            order.PlacedAt = DateTime.Now;

            if (promo != null)
            {
                order.PromoCodeId = promo.PromoCodeId;
                promo.UsedCount = promo.UsedCount + 1;
                _unitOfWork.PromoCodes.Update(promo);
            }

            foreach (var item in items)
            {
                var line = new OrderItem();
                line.ProductId = item.ProductId;
                line.ProductName = item.Product.Name;
                line.UnitPrice = item.Product.Price;
                line.Quantity = item.Quantity;
                order.Items.Add(line);

                // take the sold quantity out of the stock
                item.Product.StockQty = item.Product.StockQty - item.Quantity;
                _unitOfWork.Products.Update(item.Product);
            }

            var history = new OrderStatusHistory();
            history.StatusId = pending.StatusId;
            history.ChangedAt = DateTime.Now;
            history.ChangedByUserId = userId;
            order.StatusHistory.Add(history);

            _unitOfWork.Orders.Add(order);
            _unitOfWork.Carts.RemoveItems(items);
            _unitOfWork.Save();

            if (sessionUrl.Length > 0)
            {
                // the order stays Pending until Stripe tells us the payment went through
                return Redirect(sessionUrl);
            }

            TempData["Done"] = Messages.Pick(Request,
                "تم تسجيل الطلب رقم " + order.OrderNumber,
                "Order " + order.OrderNumber + " was placed.");

            return RedirectToAction("Confirmation", new { id = order.OrderId });
        }

        public async Task<IActionResult> CheckoutSuccess(string? orderNumber, string? session_id)
        {
            int userId = CurrentUserId();

            if (string.IsNullOrEmpty(orderNumber) || string.IsNullOrEmpty(session_id))
            {
                TempData["Error"] = Messages.Pick(Request,
                    "لم تصل بيانات الطلب من Stripe.",
                    "The order details did not arrive from Stripe.");
                return RedirectToAction("Index");
            }

            var order = _unitOfWork.Orders.GetByUser(userId).FirstOrDefault(o => o.OrderNumber == orderNumber);

            if (order == null)
            {
                return NotFound();
            }

            var status = await _paymentService.GetSessionStatusAsync(session_id);

            if (!status.Paid)
            {
                TempData["Error"] = Messages.Pick(Request,
                    "لم يكتمل الدفع. الطلب ما زال قيد الانتظار ويمكنك الدفع عند الاستلام.",
                    "The payment did not complete. The order is still pending and you can pay on delivery.");
                return RedirectToAction("Details", new { id = order.OrderId });
            }

            long expected = (long)Math.Round(order.Total * 100);

            if (status.ClientReference != orderNumber || status.AmountTotal != expected)
            {
                TempData["Error"] = Messages.Pick(Request,
                    "بيانات الدفع لا تطابق الطلب. لم يتم تغيير أي شيء.",
                    "The payment does not match the order. Nothing was changed.");
                return RedirectToAction("Details", new { id = order.OrderId });
            }

            var paid = _unitOfWork.Orders.GetStatusByName("Paid");

            if (paid != null)
            {
                order.StatusId = paid.StatusId;
            }

            order.PaidAt = DateTime.Now;
            order.StripePaymentIntentId = status.PaymentIntentId;
            order.PaymentReference = "Stripe " + session_id.Substring(Math.Max(0, session_id.Length - 8));

            var history = new OrderStatusHistory();
            history.OrderId = order.OrderId;
            history.StatusId = order.StatusId;
            history.ChangedAt = DateTime.Now;
            _unitOfWork.Orders.AddStatusHistory(history);

            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request,
                "تم الدفع وتأكيد الطلب " + order.OrderNumber,
                "Payment received and order " + order.OrderNumber + " confirmed.");

            return RedirectToAction("Details", new { id = order.OrderId });
        }

        public IActionResult Confirmation(int id)
        {
            var order = _unitOfWork.Orders.GetDetails(id, CurrentUserId());

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // a code works when it exists, is switched on, and has not expired
        private PromoCode? FindValidPromoCode(string? code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return null;
            }

            var promo = _unitOfWork.PromoCodes.GetByCode(code);

            if (promo == null || !promo.IsActive)
            {
                return null;
            }

            if (promo.ExpiresAt != null && promo.ExpiresAt.Value < DateTime.Now)
            {
                return null;
            }

            return promo;
        }

        private CheckoutViewModel? BuildCheckoutModel(int userId)
        {
            var cart = _unitOfWork.Carts.GetCartByUserId(userId);

            if (cart == null)
            {
                return null;
            }

            var items = _unitOfWork.Carts.GetItems(cart.CartId);

            if (items.Count == 0)
            {
                return null;
            }

            var model = new CheckoutViewModel();
            model.Items = items;
            model.Governorates = _unitOfWork.Orders.GetGovernorates();

            var methods = _unitOfWork.Orders.GetPaymentMethods();

            // the shop takes cash on delivery only, so the other methods are not offered
            methods = methods.Where(p => p.Name.ToLower().Contains("cash")).ToList();

            model.PaymentMethods = methods;

            foreach (var item in items)
            {
                model.Subtotal = model.Subtotal + (item.Product.Price * item.Quantity);
            }

            model.DeliveryFee = 50;
            if (model.Subtotal >= 5000) { model.DeliveryFee = 0; }

            // fill the form from the default address if there is one
            var address = _unitOfWork.Addresses.GetDefault(userId);

            if (address != null)
            {
                model.RecipientName = address.RecipientName;
                model.Phone = address.Phone;
                model.Street = address.Street;
                model.City = address.City;
                model.GovernorateId = address.GovernorateId;
            }

            return model;
        }
    }
}
