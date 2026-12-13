using System.ComponentModel.DataAnnotations;

namespace Voltix.Web.ViewModels
{
    public class AdminCategoryViewModel
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "أدخل اسم القسم")]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool ShowInMenu { get; set; } = true;

        [Range(0, 100, ErrorMessage = "الترتيب من 0 إلى 100")]
        public int SortOrder { get; set; }
    }
}
