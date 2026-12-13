using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;
using Voltix.Web.ViewModels;
using Voltix.Web.Helpers;

namespace Voltix.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _users;
        private readonly IUnitOfWork _unitOfWork;

        public ProfileController(UserManager<ApplicationUser> users, IUnitOfWork unitOfWork)
        {
            _users = users;
            _unitOfWork = unitOfWork;
        }

        private async Task<ApplicationUser?> CurrentUser()
        {
            return await _users.GetUserAsync(User);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await CurrentUser();

            if (user == null)
            {
                return NotFound();
            }

            var model = new ProfileViewModel();
            model.FirstName = user.FirstName;
            model.LastName = user.LastName;
            model.Email = user.Email ?? "";
            model.Phone = user.PhoneNumber;

            // the account page shows the details first and the orders under them
            model.Orders = _unitOfWork.Orders.GetByUser(user.Id);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            var user = await CurrentUser();

            if (user == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ValidationText.Translate(ModelState, Request);
                model.Email = user.Email ?? "";
                return View(model);
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.Phone;

            await _users.UpdateAsync(user);

            TempData["Done"] = Messages.Pick(Request, "تم حفظ بياناتك.", "Your details were saved.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var user = await CurrentUser();

            if (user == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ValidationText.Translate(ModelState, Request);
                TempData["Error"] = Messages.Pick(Request, "كلمة المرور الجديدة غير صحيحة.", "The new password is not valid.");
                return RedirectToAction("Index");
            }

            var result = await _users.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            if (!result.Succeeded)
            {
                TempData["Error"] = Messages.Pick(Request, "كلمة المرور الحالية غير صحيحة.", "The current password is not correct.");
                return RedirectToAction("Index");
            }

            TempData["Done"] = Messages.Pick(Request, "تم تغيير كلمة المرور.", "Your password was changed.");
            return RedirectToAction("Index");
        }
    }
}
