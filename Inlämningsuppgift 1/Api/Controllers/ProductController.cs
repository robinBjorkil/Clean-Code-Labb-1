using Inlämningsuppgift_1.Core.Interfaces;
using Inlämningsuppgift_1.Shared.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Inlämningsuppgift_1.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet("getAll")]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var product = _service.GetById(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? query, [FromQuery] decimal? maxPrice)
        {            
            var results = _service.Search(query);
            if (maxPrice.HasValue) results = results.Where(x => x.Price <= maxPrice.Value).ToList();
            return Ok(results);
        }

        [HttpPost("create")]
        public IActionResult Create([FromBody] ProductRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Name)) return BadRequest("Name required.");
            var created = _service.Create(req.Name, req.Price, req.Stock);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}/stock/increase")]
        public IActionResult IncreaseStock(int id, [FromQuery] int amount)
        {           
            if (amount <= 0) return BadRequest("Amount must be > 0");
            var isStockIncreased = _service.IncreaseStock(id, amount);
            if (!isStockIncreased) return NotFound();
            return Ok();
        }
    }
}
