using System.ComponentModel.DataAnnotations;
using Voltix.Data.Entities;

namespace Voltix.Web.ViewModels
{
    public class CheckoutViewModel
    {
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

        [Range(1, 100, ErrorMessage = "اختر طريقة الدفع")]
        public int PaymentMethodId { get; set; }

        public decimal Subtotal { get; set; }
        public decimal DeliveryFee { get; set; }

        /// <summary>What the customer typed in the discount box.</summary>
        public string? PromoCode { get; set; }

        /// <summary>The money that code takes off. Zero until a code is accepted.</summary>
        public decimal PromoDiscount { get; set; }

        /// <summary>Set by the "Apply code" button, so the page comes back without ordering.</summary>
        public bool ApplyOnly { get; set; }

        /// <summary>"Code applied" or "That code is not valid": the English text i18n.js knows.</summary>
        public string? PromoMessage { get; set; }

        public decimal Total
        {
            get { return Subtotal + DeliveryFee - PromoDiscount; }
        }

        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public List<Governorate> Governorates { get; set; } = new List<Governorate>();
        public List<PaymentMethod> PaymentMethods { get; set; } = new List<PaymentMethod>();
    }
}
