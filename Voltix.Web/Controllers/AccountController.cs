using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Voltix.Data;
using Voltix.Data.Entities;
using Voltix.Web.Helpers;
using Voltix.Web.ViewModels;

namespace Voltix.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _users;
        private readonly SignInManager<ApplicationUser> _signIn;

        public AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn)
        {
            _users = users;
            _signIn = signIn;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // the messages the visitor sees follow the language of the page
        private void LocalizeRegisterErrors(RegisterViewModel model)
        {
            ModelState.Clear();

            if (string.IsNullOrWhiteSpace(model.FirstName))
            {
                ModelState.AddModelError("FirstName", Language.Pick(Request, "أدخل الاسم الأول", "Enter your first name"));
            }

            if (string.IsNullOrWhiteSpace(model.LastName))
            {
                ModelState.AddModelError("LastName", Language.Pick(Request, "أدخل اسم العائلة", "Enter your last name"));
            }

            if (string.IsNullOrWhiteSpace(model.Email))
            {
                ModelState.AddModelError("Email", Language.Pick(Request, "أدخل البريد الإلكتروني", "Enter your email"));
            }
            else if (!model.Email.Contains("@") || !model.Email.Contains("."))
            {
                ModelState.AddModelError("Email", Language.Pick(Request, "البريد الإلكتروني غير صحيح", "That email does not look right"));
            }

            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError("Password", Language.Pick(Request, "أدخل كلمة المرور", "Enter a password"));
            }
            else if (model.Password.Length < 8)
            {
                ModelState.AddModelError("Password", Language.Pick(Request, "يجب ألا تقل كلمة المرور عن 8 أحرف", "The password needs at least 8 characters"));
            }

            if (string.IsNullOrWhiteSpace(model.ConfirmPassword))
            {
                ModelState.AddModelError("ConfirmPassword", Language.Pick(Request, "أعد إدخال كلمة المرور", "Repeat the password"));
            }
            else if (model.ConfirmPassword != model.Password)
            {
                ModelState.AddModelError("ConfirmPassword", Language.Pick(Request, "كلمتا المرور غير متطابقتين", "The two passwords do not match"));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LocalizeRegisterErrors(model);
                return View(model);
            }

            var user = new ApplicationUser();
            user.UserName = model.Email;
            user.Email = model.Email;
            user.EmailConfirmed = true;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.Phone;
            user.IsActive = true;

            var result = await _users.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _users.AddToRoleAsync(user, "Customer");
                await _signIn.SignInAsync(user, false);
                return RedirectToAction("Index", "Home");
            }

            // Identity's own messages come in English, so they are shown in the page language too
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", Language.Pick(Request, "تعذّر إنشاء الحساب. جرّب بريدًا إلكترونيًا آخر.", error.Description));
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl)
        {
            if (!ModelState.IsValid)
            {
                ValidationText.Translate(ModelState, Request);
                ModelState.Clear();

                if (string.IsNullOrWhiteSpace(model.Email))
                {
                    ModelState.AddModelError("Email", Language.Pick(Request, "أدخل البريد الإلكتروني", "Enter your email"));
                }

                if (string.IsNullOrWhiteSpace(model.Password))
                {
                    ModelState.AddModelError("Password", Language.Pick(Request, "أدخل كلمة المرور", "Enter a password"));
                }

                return View(model);
            }

            var result = await _signIn.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", Language.Pick(Request, "البريد الإلكتروني أو كلمة المرور غير صحيحة.", "Wrong email or password."));
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signIn.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
