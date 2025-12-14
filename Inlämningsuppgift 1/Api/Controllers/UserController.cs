using Inlämningsuppgift_1.Core.Interfaces;
using Inlämningsuppgift_1.Shared.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Inlämningsuppgift_1.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Username and password required.");

            var isCreated = _userService.Register(req.Username, req.Password, req.Email);
            if (!isCreated) return Conflict("User already exists.");

            return Ok(new { Message = "Registered" });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Missing credentials.");

            var token = _userService.Login(req.Username, req.Password);
            if (token == null) return Unauthorized("Invalid credentials.");
                       
            return Ok(new { Token = token });
        }

        [HttpGet("getUser")]
        public IActionResult GetUser([FromHeader(Name = "X-Auth-Token")] string token)
        {
            
            if (string.IsNullOrWhiteSpace(token)) return Unauthorized();

            var user = _userService.GetUserByToken(token);
            if (user == null) return Unauthorized();

            return Ok(new { user.Username, user.Email, user.Id });
        }
    }
}
