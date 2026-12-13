using System.ComponentModel.DataAnnotations;
using Voltix.Data.Entities;

namespace Voltix.Web.ViewModels
{
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "أدخل الاسم الأول")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "أدخل اسم العائلة")]
        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        /// <summary>The orders this customer placed, newest first.</summary>
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
