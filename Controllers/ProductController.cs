using Microsoft.AspNetCore.Mvc;
using ASP.NET_step_4.Modules;

namespace ASP.NET_step_4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static readonly List<Product> _products = new List<Product>
        {
            new Product { Id = 1, 
                Name = "Laptop", 
                Category = "Electronics", 
                Brand = "Dell", 
                Price = 75000,
                StockQuantity = 10, 
                IsAvailable = true,
                Description = "15-inch business laptop" },

            new Product { Id = 2, 
                Name = "Wireless Mouse",
                Category = "Accessories",
                Brand = "Logitech", 
                Price = 1500, 
                StockQuantity = 50, 
                IsAvailable = true, 
                Description = "Ergonomic optical mouse" }
        };

        // GET: api/Product
        [HttpGet]
        public ActionResult<List<Product>> GetAll()
        {
            return Ok(_products);
        }

        // GET: api/Product/1
        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound($"Product with Id {id} not found.");
            }
            return Ok(product);
        }
    }
}