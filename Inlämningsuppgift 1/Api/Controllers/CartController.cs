using Inlämningsuppgift_1.Core.Interfaces;
using Inlämningsuppgift_1.Data.Models;
using Inlämningsuppgift_1.Shared.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Inlämningsuppgift_1.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IUserService _userService;
        private readonly IProductService _productService;

        public CartController(ICartService cartService, IUserService userService, IProductService productService)
        {
            _cartService = cartService;
            _userService = userService;
            _productService = productService;
        }

        [HttpPost("add")]
        public IActionResult AddItem([FromHeader(Name = "X-Auth-Token")] string token, [FromBody] CreateOrderRequest req)
        {
            var user = _userService.GetUserByToken(token);
            if (user == null) return Unauthorized("Invalid Token");

            if (req.Quantity <= 0) return BadRequest("Quantity must be > 0");
            var product = _productService.GetById(req.ProductId);
            if (product.Stock < req.Quantity)
            {
                return BadRequest("Quantity can't exceed the total stock in inventory");
            }

            var cartItemResponse = _cartService.AddToCart(user.Id, req.ProductId, req.Quantity);
            return Created(string.Empty, cartItemResponse);
        }

        [HttpGet("myCart")]
        public IActionResult GetCart([FromHeader(Name = "X-Auth-Token")] string token)
        {
            var user = _userService.GetUserByToken(token);
            if (user == null) return Unauthorized("Invalid Token");

            var cart = _cartService.GetCartForUser(user.Id);
            
            var productsInCart = cart.Select(ci =>
            {
                var product = _productService.GetById(ci.ProductId);
                return new { ci.ProductId, ProductName = product?.Name, ci.Quantity, UnitPrice = product?.Price };
            });
            return Ok(productsInCart);
        }

        [HttpDelete("remove")]
        public IActionResult RemoveItem([FromHeader(Name = "X-Auth-Token")] string token, [FromQuery] int productId)
        {
            var user = _userService.GetUserByToken(token);
            if (user == null) return Unauthorized();

            _cartService.RemoveFromCart(user.Id, productId);
            return Ok();
        }

        [HttpDelete("clear")]
        public IActionResult ClearCart([FromHeader(Name = "X-Auth-Token")] string token)
        {
            var user = _userService.GetUserByToken(token);
            if (user == null) return Unauthorized();

            _cartService.ClearCart(user.Id);
            return Ok();
        }
    }
}
