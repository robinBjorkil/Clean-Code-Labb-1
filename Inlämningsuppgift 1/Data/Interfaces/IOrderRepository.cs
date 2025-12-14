using Inlämningsuppgift_1.Data.Models;

namespace Inlämningsuppgift_1.Data.Interfaces
{
    public interface IOrderRepository
    {
        Order CreateOrder(int userId, List<OrderItem> items, decimal total);
        Order? Get(int orderId);
        IEnumerable<Order> GetForUser(int userId);
    }
}