using Inlämningsuppgift_1.Shared.Responses;

namespace Inlämningsuppgift_1.Core.Interfaces
{
    public interface ICartService
    {
        CartItemResponse AddToCart(int userId, int productId, int quantity);
        IEnumerable<CartItemResponse> GetCartForUser(int userId);
        void RemoveFromCart(int userId, int productId);
        void ClearCart(int userId);
        
    }
}
