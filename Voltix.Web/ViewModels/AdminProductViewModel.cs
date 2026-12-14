using System.ComponentModel.DataAnnotations;

namespace Voltix.Web.ViewModels
{
    public class AdminProductViewModel
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "أدخل اسم المنتج")]
        public string Name { get; set; } = string.Empty;

        [Range(1, 100, ErrorMessage = "اختر القسم")]
        public int CategoryId { get; set; }

        [Range(1, 100, ErrorMessage = "اختر العلامة التجارية")]
        public int BrandId { get; set; }

        [Range(1, 1000000, ErrorMessage = "أدخل سعرًا أكبر من صفر")]
        public decimal Price { get; set; }

        // Price and WasPrice are decimal(10,2) in SQL Server, so the form stops at that ceiling
        [Range(0, 99999999.99, ErrorMessage = "السعر قبل الخصم أكبر من الحد المسموح")]
        public decimal? WasPrice { get; set; }

        [Range(0, 100000, ErrorMessage = "الكمية غير صحيحة")]
        public int StockQty { get; set; }

        public string? Description { get; set; }

        /// <summary>The path already saved for the product, shown as the preview.</summary>
        public string? ImageUrl { get; set; }

        /// <summary>The picture the admin picks from their own machine.</summary>
        public IFormFile? ImageFile { get; set; }
    }
}
