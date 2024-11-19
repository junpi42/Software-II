using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using AppForClothes.API.Data;
using AppForClothes.API.Models;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AppForClothes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ApplicationDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(List<Product>), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<ActionResult> GetProducts(string? name, string? genre, string? size, string? clothingType, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                // Initial query to get all products
                var products = _context.Products.AsQueryable();

                // Filter by name if provided
                if (!string.IsNullOrEmpty(name))
                {
                    products = products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
                }

                // Filter by genre if provided
                if (!string.IsNullOrEmpty(genre))
                {
                    products = products.Where(p => p.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));
                }

                // Filter by size if provided
                if (!string.IsNullOrEmpty(size))
                {
                    products = products.Where(p => p.Size.Equals(size, StringComparison.OrdinalIgnoreCase));
                }

                // Filter by clothing type if provided
                if (!string.IsNullOrEmpty(clothingType))
                {
                    products = products.Where(p => p.ClothingType.Equals(clothingType, StringComparison.OrdinalIgnoreCase));
                }

                // Apply pagination
                var paginatedProducts = await products
                    .Skip((pageNumber - 1) * pageSize) // Skip products from previous pages
                    .Take(pageSize) // Take the products for the current page
                    .ToListAsync();

                if (!paginatedProducts.Any())
                {
                    return NotFound("No products found");
                }

                return Ok(paginatedProducts);
            }
            catch (Exception ex)
            {
                // Log the error and return an error response
                _logger.LogError($"{DateTime.Now} - Error: {ex.Message}");
                return BadRequest("Unable to get products");
            }
        }
    }
}
