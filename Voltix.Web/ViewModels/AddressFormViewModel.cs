using System.ComponentModel.DataAnnotations;
using Voltix.Data.Entities;

namespace Voltix.Web.ViewModels
{
    public class AddressFormViewModel
    {
        public int AddressId { get; set; }

        [Required(ErrorMessage = "أدخل اسم العنوان مثل المنزل أو العمل")]
        public string Label { get; set; } = string.Empty;

        [Required(ErrorMessage = "أدخل اسم المستلم")]
        public string RecipientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "أدخل رقم الهاتف")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "أدخل اسم الشارع")]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "أدخل المدينة")]
        public string City { get; set; } = string.Empty;

        [Range(1, 100, ErrorMessage = "اختر المحافظة")]
        public int GovernorateId { get; set; }

        public bool IsDefault { get; set; }

        public List<Governorate> Governorates { get; set; } = new List<Governorate>();
    }
}
