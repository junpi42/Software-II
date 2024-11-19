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
        public async Task<ActionResult> GetProducts(string? name, string? genre, string? size, string? clothingType)
        {
            try
            {
                // Consulta inicial para obtener todos los productos
                var products = _context.Products.AsQueryable();

                // Filtrar por nombre si se proporciona
                if (!string.IsNullOrEmpty(name))
                {
                    products = products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
                }

                // Filtrar por género si se proporciona
                if (!string.IsNullOrEmpty(genre))
                {
                    products = products.Where(p => p.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));
                }

                // Filtrar por tamaño si se proporciona
                if (!string.IsNullOrEmpty(size))
                {
                    products = products.Where(p => p.Size.Equals(size, StringComparison.OrdinalIgnoreCase));
                }

                // Filtrar por tipo de prenda si se proporciona
                if (!string.IsNullOrEmpty(clothingType))
                {
                    products = products.Where(p => p.ClothingType.Equals(clothingType, StringComparison.OrdinalIgnoreCase));
                }

                // Obtener la lista de productos resultante
                var result = await products.ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Registrar el error y devolver una respuesta de error
                _logger.LogError($"{DateTime.Now} - Error: {ex.Message}");
                return BadRequest("No se pueden obtener los productos");
            }
        }
    }
}
