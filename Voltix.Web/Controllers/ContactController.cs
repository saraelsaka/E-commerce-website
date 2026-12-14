using Microsoft.AspNetCore.Mvc;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;
using Voltix.Web.Helpers;
using Voltix.Web.ViewModels;

namespace Voltix.Web.Controllers
{
    public class ContactController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ContactController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new ContactViewModel());
        }

        [HttpPost]
        public IActionResult Index(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ValidationText.Translate(ModelState, Request);
                return View(model);
            }

            var message = new ContactMessage();
            message.Name = model.Name.Trim();
            message.Email = model.Email.Trim();
            message.Message = model.Message.Trim();
            message.CreatedAt = DateTime.Now;

            _unitOfWork.ContactMessages.Add(message);
            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request,
                "وصلتنا رسالتك، وهنرد عليك في أقرب وقت.",
                "Your message reached us and we will reply soon.");

            return RedirectToAction("Index");
        }
    }
}
