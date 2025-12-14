using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Data.Models;

namespace Inlämningsuppgift_1.Data.Repositories
{
    public class CartItemRepository : ICartItemRepository
    {
        private Dictionary<int, List<CartItem>> _carts = new();

        public CartItem AddToCart(int userId, int productId, int quantity)
        {
            if (!_carts.ContainsKey(userId))
            {
                _carts[userId] = new List<CartItem>();
            }

            var addedItem = new CartItem { ProductId = productId, Quantity = quantity };
            _carts[userId].Add(addedItem);
            return addedItem;
        }

        public IEnumerable<CartItem> GetCartForUser(int userId)
        {
            if (_carts.ContainsKey(userId))
            {
                return _carts[userId];
            }
            return Enumerable.Empty<CartItem>();
        }

        public void RemoveFromCart(int userId, int productId)
        {
            if (_carts.ContainsKey(userId))
            {
                var item = _carts[userId].FirstOrDefault(ci => ci.ProductId == productId);
                if (item != null)
                {
                    _carts[userId].Remove(item);
                }
            }
        }

        public void ClearCart(int userId)
        {
            if (_carts.ContainsKey(userId))
            {
                _carts[userId].Clear();
            }
        }
    }
}