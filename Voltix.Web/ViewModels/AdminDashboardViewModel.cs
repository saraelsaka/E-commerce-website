using Voltix.Data.Entities;

namespace Voltix.Web.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int ProductCount { get; set; }
        public int CategoryCount { get; set; }
        public int OrderCount { get; set; }
        public int CustomerCount { get; set; }
        public int LowStockCount { get; set; }
        public decimal Revenue { get; set; }

        public List<Product> LowStockProducts { get; set; } = new List<Product>();
        public List<Order> RecentOrders { get; set; } = new List<Order>();
    }
}
