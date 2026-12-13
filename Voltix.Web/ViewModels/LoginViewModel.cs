using System.ComponentModel.DataAnnotations;

namespace Voltix.Web.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "أدخل البريد الإلكتروني")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "أدخل كلمة المرور")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
