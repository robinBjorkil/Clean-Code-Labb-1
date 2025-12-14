using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Data.Models;
using Inlämningsuppgift_1.Shared.Requests;

namespace Inlämningsuppgift_1.Data.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private List<Order> _orders = new List<Order>();
        
        public Order CreateOrder(int userId, List<OrderItem> items, decimal total)
        {
            var order = new Order
            {
                Id = _orders.Any() ? _orders.Max(o => o.Id) + 1 : 1,
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                Items = items,
                Total = total
            };
            _orders.Add(order);
            return order;
        }

        public Order? Get(int orderId) => _orders.FirstOrDefault(o => o.Id == orderId);

        public IEnumerable<Order> GetForUser(int userId) => _orders.Where(o => o.UserId == userId);
    }
}
