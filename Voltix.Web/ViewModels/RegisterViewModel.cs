using System.ComponentModel.DataAnnotations;

namespace Voltix.Web.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "أدخل الاسم الأول")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "أدخل اسم العائلة")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "أدخل البريد الإلكتروني")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        [Required(ErrorMessage = "أدخل كلمة المرور")]
        [MinLength(8, ErrorMessage = "يجب ألا تقل كلمة المرور عن 8 أحرف")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "أعد إدخال كلمة المرور")]
        [Compare("Password", ErrorMessage = "كلمتا المرور غير متطابقتين")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
