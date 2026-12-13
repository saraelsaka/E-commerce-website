using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;
using Voltix.Web.Helpers;

namespace Voltix.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminPromoCodesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminPromoCodesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var codes = _unitOfWork.PromoCodes.GetAll();
            return View(codes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new PromoCode());
        }

        [HttpPost]
        public IActionResult Create(PromoCode model)
        {
            string code = (model.Code ?? "").Trim().ToUpper();

            if (code.Length < 3)
            {
                TempData["Error"] = Messages.Pick(Request, "الرمز يجب أن يتكون من 3 أحرف على الأقل.", "The code needs at least 3 characters.");
                return RedirectToAction("Create");
            }

            if (model.PercentOff < 1 || model.PercentOff > 90)
            {
                TempData["Error"] = Messages.Pick(Request, "نسبة الخصم يجب أن تكون بين 1 و 90.", "The percentage must be between 1 and 90.");
                return RedirectToAction("Create");
            }

            if (_unitOfWork.PromoCodes.GetByCode(code) != null)
            {
                TempData["Error"] = Messages.Pick(Request, "هذا الرمز موجود بالفعل.", "That code already exists.");
                return RedirectToAction("Create");
            }

            var promo = new PromoCode();
            promo.Code = code;
            promo.PercentOff = model.PercentOff;
            promo.IsActive = true;
            promo.ExpiresAt = model.ExpiresAt;
            promo.CreatedAt = DateTime.Now;

            _unitOfWork.PromoCodes.Add(promo);
            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request, "تم إضافة الرمز " + code + ".", "Code " + code + " was added.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Toggle(int id)
        {
            var promo = _unitOfWork.PromoCodes.GetById(id);

            if (promo == null)
            {
                return NotFound();
            }

            promo.IsActive = !promo.IsActive;
            _unitOfWork.PromoCodes.Update(promo);
            _unitOfWork.Save();

            TempData["Done"] = promo.IsActive
                ? Messages.Pick(Request, "تم تشغيل الرمز " + promo.Code + ".", "Code " + promo.Code + " is active again.")
                : Messages.Pick(Request, "تم إيقاف الرمز " + promo.Code + ".", "Code " + promo.Code + " was stopped.");

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var promo = _unitOfWork.PromoCodes.GetById(id);

            if (promo == null)
            {
                return NotFound();
            }

            // an order keeps its discount after the code is gone
            if (promo.UsedCount > 0)
            {
                TempData["Error"] = Messages.Pick(Request,
                    "لا يمكن حذف رمز استُخدم في طلبات. أوقفه بدل ذلك.",
                    "A code used on orders cannot be deleted. Stop it instead.");
                return RedirectToAction("Index");
            }

            _unitOfWork.PromoCodes.Delete(promo);
            _unitOfWork.Save();

            TempData["Done"] = Messages.Pick(Request, "تم حذف الرمز.", "Code deleted.");
            return RedirectToAction("Index");
        }
    }
}
