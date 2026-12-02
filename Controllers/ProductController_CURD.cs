using Microsoft.AspNetCore.Mvc;
using ASP.NET_step_4.Modules;

namespace ASP.NET_step_4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController_CURD : ControllerBase
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", 
                Brand = "Dell", Price = 75000, StockQuantity = 10, 
                 IsAvailable = true, Description = "15-inch business laptop" },
            new Product { Id = 2, Name = "Wireless Mouse", Category = "Accessories", Brand = "Logitech", Price = 1500, StockQuantity = 50,
                IsAvailable = true, Description = "Ergonomic optical mouse" }
        };

        // GET: api/ProductController_CURD
        [HttpGet]
        public ActionResult<List<Product>> GetAllProducts()
        {
            return Ok(_products);
        }

        // GET: api/ProductController_CURD/1
        [HttpGet("{id}")]
        public ActionResult<Product> GetProductById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        // POST: api/ProductController_CURD
        [HttpPost]
        public ActionResult<Product> CreateProduct(Product newProduct)
        {
            newProduct.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(newProduct);
            return CreatedAtAction(nameof(GetProductById), new { id = newProduct.Id }, newProduct);
        }

        // PUT: api/ProductController_CURD/1
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Product updatedProduct)
        {
            var existing = _products.FirstOrDefault(p => p.Id == id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Name = updatedProduct.Name;
            existing.Category = updatedProduct.Category;
            existing.Brand = updatedProduct.Brand;
            existing.Price = updatedProduct.Price;
            existing.StockQuantity = updatedProduct.StockQuantity;
            existing.Description = updatedProduct.Description;
            existing.IsAvailable = updatedProduct.IsAvailable;

            return NoContent();
        }

        // DELETE: api/ProductController_CURD/1
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            _products.Remove(product);
            return NoContent();
        }
    }
}