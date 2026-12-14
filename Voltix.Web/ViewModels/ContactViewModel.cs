using System.ComponentModel.DataAnnotations;

namespace Voltix.Web.ViewModels
{
    public class ContactViewModel
    {
        [Required(ErrorMessage = "أدخل اسمك")]
        [StringLength(120, ErrorMessage = "الاسم أطول من الحد المسموح")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "أدخل بريدك الإلكتروني")]
        [EmailAddress(ErrorMessage = "أدخل بريدًا إلكترونيًا صحيحًا")]
        [StringLength(200, ErrorMessage = "البريد الإلكتروني أطول من الحد المسموح")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "اكتب رسالتك")]
        [StringLength(2000, ErrorMessage = "الرسالة أطول من الحد المسموح")]
        public string Message { get; set; } = string.Empty;
    }
}
