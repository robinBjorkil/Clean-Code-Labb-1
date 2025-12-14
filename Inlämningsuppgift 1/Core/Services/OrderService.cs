using Inlämningsuppgift_1.Core.Interfaces;
using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Shared.Requests;
using Inlämningsuppgift_1.Shared.Responses;
using Inlämningsuppgift_1.Data.Models;

namespace Inlämningsuppgift_1.Core.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductService _productService;
        private readonly ICartService _cartService;
        public OrderService(IOrderRepository orderRepository, IProductService productService, ICartService cartService)
        {
            _orderRepository = orderRepository;
            _productService = productService;
            _cartService = cartService;
        }

        public OrderResponse CreateOrder(int userId, IEnumerable<CreateOrderRequest> requests)
        {
            List<OrderItem>items = new List<OrderItem>();
            decimal total = 0;

            foreach (var ci in requests)
            {
                var product = _productService.GetById(ci.ProductId);
                if (product == null) return null;
                if (product.Stock < ci.Quantity) return null;
                
            }
            foreach (var ci in requests)
            {
                var product = _productService.GetById(ci.ProductId);

                product.Stock -= ci.Quantity;
                var request = new DecreaseProductRequest()
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Stock = product.Stock
                };
                _productService.UpdateProduct(request);

                items.Add(new OrderItem{ProductId = product.Id, ProductName = product.Name, Quantity = ci.Quantity, Price = product.Price });
                total += product.Price * ci.Quantity;
            }
            var order = _orderRepository.CreateOrder(userId, items, total);
            _cartService.ClearCart(userId);
            return MapToOrderResponse(order);
        }

        public OrderResponse? Get(int orderId)
        {
            var order = _orderRepository.Get(orderId);
            if (order == null) return null;
            return MapToOrderResponse(order);

        }

        public IEnumerable<OrderResponse> GetForUser(int userId)
        {
            var orders = _orderRepository.GetForUser(userId);
            return orders
                .Select(order => new OrderResponse
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    CreatedAt = order.CreatedAt,
                    Total = order.Total,
                    Items = order.Items.Select(i => new OrderItemResponse
                    {
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        Quantity = i.Quantity,
                        Price = i.Price
                    }).ToList()
                });
        }

        private OrderResponse MapToOrderResponse(Order order)
        {
            var itemsResponse = order.Items.Select(i => new OrderItemResponse
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList();
            return new OrderResponse
            {
                Id = order.Id,
                UserId = order.UserId,
                CreatedAt = order.CreatedAt,
                Total = order.Total,
                Items = itemsResponse
            };
        }
    }
}
