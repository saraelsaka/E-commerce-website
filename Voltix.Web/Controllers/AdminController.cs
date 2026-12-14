using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;
using Voltix.Web.ViewModels;

namespace Voltix.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _users;

        public AdminController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> users)
        {
            _unitOfWork = unitOfWork;
            _users = users;
        }

        // the messages visitors send from the Contact us page
        public IActionResult Messages()
        {
            var messages = _unitOfWork.ContactMessages.GetAll();
            ViewBag.Active = "Messages";
            return View(messages);
        }

        public IActionResult Index()
        {
            var model = new AdminDashboardViewModel();
            model.ProductCount = _unitOfWork.Products.Count();
            model.CategoryCount = _unitOfWork.Categories.Count();
            model.OrderCount = _unitOfWork.Orders.Count();
            model.CustomerCount = _users.Users.Count();
            model.LowStockCount = _unitOfWork.Products.CountLowStock(8);
            model.Revenue = _unitOfWork.Orders.GetRevenue();
            model.LowStockProducts = _unitOfWork.Products.GetLowStock(8);
            model.RecentOrders = _unitOfWork.Orders.GetAll().Take(5).ToList();

            return View(model);
        }
    }
}
