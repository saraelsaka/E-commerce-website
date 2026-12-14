using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;
using Voltix.Web.Helpers;

namespace Voltix.Web.Controllers
{
    // the list must show the order that was placed a minute ago, so the browser is
    // never allowed to hand back an older copy of these pages
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [Authorize(Roles = "Admin")]
    public class AdminOrdersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminOrdersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var orders = _unitOfWork.Orders.GetAll();
            ViewBag.Statuses = _unitOfWork.Orders.GetStatuses();

            return View(orders);
        }

        public IActionResult Details(int id)
        {
            var order = _unitOfWork.Orders.GetDetailsForAdmin(id);

            if (order == null)
            {
                return NotFound();
            }

            ViewBag.Statuses = _unitOfWork.Orders.GetStatuses();

            return View(order);
        }

        [HttpPost]
        public IActionResult ChangeStatus(int orderId, int statusId)
        {
            var order = _unitOfWork.Orders.GetById(orderId);
            var status = _unitOfWork.Orders.GetStatuses().FirstOrDefault(s => s.StatusId == statusId);

            if (order == null || status == null)
            {
                TempData["Error"] = Messages.Pick(Request, "الطلب أو الحالة غير موجودين.", "That order or status does not exist.");
                return RedirectToAction("Index");
            }

            order.StatusId = status.StatusId;

            var history = new OrderStatusHistory();
            history.OrderId = order.OrderId;
            history.StatusId = status.StatusId;
            history.ChangedAt = DateTime.Now;
            _unitOfWork.Orders.AddStatusHistory(history);

            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request,
                "تم تحديث حالة الطلب " + order.OrderNumber + " إلى " + status.Name + ".",
                "Order " + order.OrderNumber + " is now " + status.Name + ".");
            return RedirectToAction("Index");
        }
    }
}
