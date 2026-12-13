using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;
using Voltix.Web.ViewModels;
using Voltix.Web.Helpers;

namespace Voltix.Web.Controllers
{
    [Authorize]
    public class AddressesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddressesController(IUnitOfWork unitOfWork)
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
            var addresses = _unitOfWork.Addresses.GetByUser(CurrentUserId());
            return View(addresses);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new AddressFormViewModel();
            model.Governorates = _unitOfWork.Orders.GetGovernorates();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(AddressFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ValidationText.Translate(ModelState, Request);
                model.Governorates = _unitOfWork.Orders.GetGovernorates();
                return View(model);
            }

            int userId = CurrentUserId();

            var address = new Address();
            address.UserId = userId;
            address.Label = model.Label;
            address.RecipientName = model.RecipientName;
            address.Phone = model.Phone;
            address.Street = model.Street;
            address.City = model.City;
            address.GovernorateId = model.GovernorateId;
            address.CreatedAt = DateTime.Now;

            // the first address is the default one
            var existing = _unitOfWork.Addresses.GetByUser(userId);
            address.IsDefault = model.IsDefault || existing.Count == 0;

            if (address.IsDefault)
            {
                _unitOfWork.Addresses.ClearDefault(userId);
            }

            _unitOfWork.Addresses.Add(address);
            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request, "تم حفظ العنوان.", "Address saved.");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var address = _unitOfWork.Addresses.GetById(id);

            if (address == null || address.UserId != CurrentUserId())
            {
                return NotFound();
            }

            var model = new AddressFormViewModel();
            model.AddressId = address.AddressId;
            model.Label = address.Label;
            model.RecipientName = address.RecipientName;
            model.Phone = address.Phone;
            model.Street = address.Street;
            model.City = address.City;
            model.GovernorateId = address.GovernorateId;
            model.IsDefault = address.IsDefault;
            model.Governorates = _unitOfWork.Orders.GetGovernorates();

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(AddressFormViewModel model)
        {
            var address = _unitOfWork.Addresses.GetById(model.AddressId);

            if (address == null || address.UserId != CurrentUserId())
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ValidationText.Translate(ModelState, Request);
                model.Governorates = _unitOfWork.Orders.GetGovernorates();
                return View(model);
            }

            address.Label = model.Label;
            address.RecipientName = model.RecipientName;
            address.Phone = model.Phone;
            address.Street = model.Street;
            address.City = model.City;
            address.GovernorateId = model.GovernorateId;

            if (model.IsDefault)
            {
                _unitOfWork.Addresses.ClearDefault(address.UserId);
                address.IsDefault = true;
            }

            _unitOfWork.Addresses.Update(address);
            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request, "تم تعديل العنوان.", "Address updated.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MakeDefault(int id)
        {
            var address = _unitOfWork.Addresses.GetById(id);

            if (address == null || address.UserId != CurrentUserId())
            {
                return NotFound();
            }

            _unitOfWork.Addresses.ClearDefault(address.UserId);
            address.IsDefault = true;
            _unitOfWork.Addresses.Update(address);
            _unitOfWork.Save();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int id)
        {
            var address = _unitOfWork.Addresses.GetById(id);

            if (address == null || address.UserId != CurrentUserId())
            {
                return NotFound();
            }

            _unitOfWork.Addresses.Delete(address);
            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request, "تم مسح العنوان.", "Address deleted.");
            return RedirectToAction("Index");
        }
    }
}
