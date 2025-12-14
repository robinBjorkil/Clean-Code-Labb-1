using Inlämningsuppgift_1.Core.Interfaces;
using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Shared.Responses;

namespace Inlämningsuppgift_1.Core.Services
{
    public class CartService : ICartService
    {
        private readonly ICartItemRepository _cartItemRepository;

        public CartService(ICartItemRepository cartItemRepository)
        {
            _cartItemRepository = cartItemRepository;
        }


        public CartItemResponse AddToCart(int userId, int productId, int quantity)
        {
            var CartItem = _cartItemRepository.AddToCart(userId, productId, quantity);
            var response = new CartItemResponse
            {
                ProductId = CartItem.ProductId,
                Quantity = CartItem.Quantity
            };
            return response;
        }

        public IEnumerable<CartItemResponse> GetCartForUser(int userId)
        {
            return _cartItemRepository.GetCartForUser(userId)
                .Select(ci => new CartItemResponse { ProductId = ci.ProductId, Quantity = ci.Quantity});
        }

        public void RemoveFromCart(int userId, int productId)
        {
            _cartItemRepository.RemoveFromCart(userId, productId);
        }

        public void ClearCart(int userId)
        {
            _cartItemRepository.ClearCart(userId);
        }
    }
}
