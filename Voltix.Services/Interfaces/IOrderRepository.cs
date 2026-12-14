using Voltix.Data.Entities;

namespace Voltix.Services.Interfaces
{
    public interface IOrderRepository
    {
        List<Order> GetByUser(int userId);
        List<Order> GetAll();
        Order? GetDetails(int orderId, int userId);
        Order? GetDetailsForAdmin(int orderId);
        Order? GetById(int orderId);
        List<OrderStatus> GetStatuses();
        List<Governorate> GetGovernorates();
        List<PaymentMethod> GetPaymentMethods();
        OrderStatus? GetStatusByName(string name);
        void Add(Order order);
        void AddStatusHistory(OrderStatusHistory history);
        int Count();
        string NextOrderNumber();
        decimal GetRevenue();
    }
}
