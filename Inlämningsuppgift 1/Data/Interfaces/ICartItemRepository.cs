using Inlämningsuppgift_1.Data.Models;

namespace Inlämningsuppgift_1.Data.Interfaces
{
    public interface ICartItemRepository
    {
        CartItem AddToCart(int userId, int productId, int quantity);
        void ClearCart(int userId);
        IEnumerable<CartItem> GetCartForUser(int userId);
        void RemoveFromCart(int userId, int productId);
    }
}