using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using AppForClothes.API.Data; 
using AppForClothes.API.Models; 
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Humanizer.Localisation;
using System.Drawing;

namespace AppForClothes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ValuesController> _logger;

        public ValuesController(ApplicationDbContext context, ILogger<ValuesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(List<Product>), 100)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<ActionResult> GetProducts(string? name, string? genre, string? size, string? clothingType)
        {
            try
            {
                
                var products = _context.Products.AsQueryable();

                
                if (!string.IsNullOrEmpty(name))
                {
                    products = products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
                }

                
                if (!string.IsNullOrEmpty(genre))
                {
                    products = products.Where(p => p.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));
                }

                
                if (!string.IsNullOrEmpty(size))
                {
                    products = products.Where(p => p.Size.Equals(size, StringComparison.OrdinalIgnoreCase));
                }

                
                if (!string.IsNullOrEmpty(clothingType))
                {
                    products = products.Where(p => p.ClothingType.Equals(clothingType, StringComparison.OrdinalIgnoreCase));
                }

                
                var result = await products.ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                
                _logger.LogError($"{DateTime.Now} - Error: {ex.Message}");
                return BadRequest("No se pueden obtener los productos");
            }
        }
    }
}