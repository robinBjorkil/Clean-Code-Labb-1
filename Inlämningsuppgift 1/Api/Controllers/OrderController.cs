using Inlämningsuppgift_1.Core.Interfaces;
using Inlämningsuppgift_1.Shared.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Inlämningsuppgift_1.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly IProductService _productService;
        private readonly IUserService _userService;

        public OrderController(IOrderService orderService, ICartService cartService, IProductService productService, IUserService userService)
        {
            _orderService = orderService;
            _cartService = cartService;
            _productService = productService;
            _userService = userService;
        }

        [HttpPost("create")]
        public IActionResult CreateOrder([FromHeader(Name = "X-Auth-Token")] string token)
        {
            var user = _userService.GetUserByToken(token);
            if (user == null) return Unauthorized();

            var cart = _cartService.GetCartForUser(user.Id).ToList();
            if (!cart.Any()) return BadRequest("Cart is empty");

            var addItemRequests = cart.Select(ci => new CreateOrderRequest{ ProductId = ci.ProductId, Quantity = ci.Quantity });

            var order = _orderService.CreateOrder(user.Id, addItemRequests );
            if(order == null) return BadRequest("Failed to create order");

            return Ok(new { OrderId = order.Id, Total = order.Total });
        }

        [HttpGet("{orderId}")]
        public IActionResult GetOrder(int orderId, [FromHeader(Name = "X-Auth-Token")] string token)
        {
            var user = _userService.GetUserByToken(token);
            if (user == null) return Unauthorized();

            var order = _orderService.Get(orderId);
            if (order == null) return NotFound();
            if (order.UserId != user.Id) return Forbid();

            return Ok(order);
        }
    }
}
