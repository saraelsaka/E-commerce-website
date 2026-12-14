using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Data.Entities;
using Voltix.Services.Interfaces;

namespace Voltix.Services.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly VoltixDbContext _db;

        public OrderRepository(VoltixDbContext db)
        {
            _db = db;
        }

        public List<Order> GetByUser(int userId)
        {
            return _db.Orders
                .Include(o => o.Status)
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderId)
                .ToList();
        }

        public List<Order> GetAll()
        {
            return _db.Orders
                .Include(o => o.Status)
                .Include(o => o.PaymentMethod)
                .Include(o => o.User)
                .Include(o => o.Items)
                .OrderByDescending(o => o.OrderId)
                .ToList();
        }

        public Order? GetDetails(int orderId, int userId)
        {
            return _db.Orders
                .Include(o => o.Status)
                .Include(o => o.PaymentMethod)
                .Include(o => o.Governorate)
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .ThenInclude(p => p.Images)
                .Include(o => o.StatusHistory)
                .ThenInclude(h => h.Status)
                .Include(o => o.PromoCode)
                .FirstOrDefault(o => o.OrderId == orderId && o.UserId == userId);
        }

        public Order? GetDetailsForAdmin(int orderId)
        {
            return _db.Orders
                .Include(o => o.Status)
                .Include(o => o.PaymentMethod)
                .Include(o => o.User)
                .Include(o => o.Items)
                .Include(o => o.StatusHistory)
                .ThenInclude(h => h.Status)
                .Include(o => o.PromoCode)
                .FirstOrDefault(o => o.OrderId == orderId);
        }

        public Order? GetById(int orderId)
        {
            return _db.Orders.FirstOrDefault(o => o.OrderId == orderId);
        }

        // the order the shop moves an order through, not the order of the ids
        private static readonly string[] StatusOrder =
        {
            "Pending", "Paid", "Processing", "Shipped", "Delivered", "Cancelled"
        };

        public List<OrderStatus> GetStatuses()
        {
            var statuses = _db.OrderStatuses.ToList();
            return statuses.OrderBy(s => Array.IndexOf(StatusOrder, s.Name)).ToList();
        }

        public List<Governorate> GetGovernorates()
        {
            return _db.Governorates.OrderBy(g => g.Name).ToList();
        }

        public List<PaymentMethod> GetPaymentMethods()
        {
            return _db.PaymentMethods.OrderBy(p => p.PaymentMethodId).ToList();
        }

        public OrderStatus? GetStatusByName(string name)
        {
            return _db.OrderStatuses.FirstOrDefault(s => s.Name == name);
        }

        public void Add(Order order)
        {
            _db.Orders.Add(order);
        }

        public void AddStatusHistory(OrderStatusHistory history)
        {
            _db.OrderStatusHistory.Add(history);
        }

        public int Count()
        {
            return _db.Orders.Count();
        }

        // The numbers read VTX-2312, VTX-2498 and so on, and OrderNumber is unique.
        // Counting the rows would hand out a number that is already taken as soon as
        // one order is missing from the middle, so the highest number is used.
        public string NextOrderNumber()
        {
            var numbers = _db.Orders.Select(o => o.OrderNumber).ToList();

            int highest = 1000;

            foreach (var number in numbers)
            {
                if (number.StartsWith("VTX-"))
                {
                    int value;
                    if (int.TryParse(number.Substring(4), out value) && value > highest)
                    {
                        highest = value;
                    }
                }
            }

            return "VTX-" + (highest + 1);
        }

        public decimal GetRevenue()
        {
            // cancelled orders are not money the shop made
            return _db.Orders
                .Include(o => o.Status)
                .Where(o => o.Status.Name != "Cancelled")
                .Sum(o => (decimal?)o.Total) ?? 0;
        }
    }
}
