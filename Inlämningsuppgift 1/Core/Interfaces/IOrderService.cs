using Inlämningsuppgift_1.Shared.Requests;
using Inlämningsuppgift_1.Shared.Responses;

namespace Inlämningsuppgift_1.Core.Interfaces
{
    public interface IOrderService
    {
        OrderResponse CreateOrder(int userId, IEnumerable<CreateOrderRequest> requests);
        OrderResponse? Get(int orderId);
        IEnumerable<OrderResponse> GetForUser(int userId);
    }
   
}
