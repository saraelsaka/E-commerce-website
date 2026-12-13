using System.ComponentModel.DataAnnotations;

namespace Voltix.Web.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "أدخل كلمة المرور الحالي")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "أدخل كلمة المرور الجديد")]
        [MinLength(8, ErrorMessage = "يجب ألا تقل كلمة المرور عن 8 أحرف")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "أعد إدخال كلمة المرور الجديد")]
        [Compare("NewPassword", ErrorMessage = "كلمتا المرور غير متطابقتين")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
