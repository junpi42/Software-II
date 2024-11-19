using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using AppForClothes.API.Data;
using AppForClothes.API.Models;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using AppForClothes.Shared.ProductDTOs;
using AppForClothes.Shared.ProductsDTOs;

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
        [ProducesResponseType(typeof(List<ProductDTO>), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<ActionResult> GetProducts(string? name, string? genre, string? size, string? clothingType, int pageNumber = 1, int pageSize = 15)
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

                
                var paginatedProducts = await products
                    .Skip((pageNumber - 1) * pageSize) 
                    .Take(pageSize) 
                    .Select(p => new ProductDTO      //Usamos el productDTO para mostrar lo necesario al cliente
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Genre = p.Genre,
                        Size = p.Size,
                        ClothingType = p.ClothingType,
                        SellPrice = p.SellPrice 
                    })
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
                _logger.LogError($"{DateTime.Now} - Error in GetProducts: {ex.Message}");
                return BadRequest("Unable to get products");
            }
        }

        //GET: api/Products/GetProductsToPromote
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ProductToPromoteDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetMoviesForPurchase(string? name, string? category)
        {
            IList<ProductToPromoteDTO> selectProducts = await _context.Products
                .Include(p => p.Category)

                //join tables Movie and PurchaseItem and then Purchase
                //more info about lazy loading and eager loading https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager
                .Include(p=> p.PromotedProducts).ThenInclude(pp=>pp.Promotion)

                .Where(movie => movie.Quantity > 0 // where clause
                    && (name == null || movie.Name.Contains(name)) //in case user has provided a title
                    && (category == null || movie.Category.Name.Equals(category))) //in case user has selected a genre
 
                .OrderBy(p => p.Name)

                .Select(p => new ProductToPromoteDTO(p.Id, p.Name, p.SellPrice, p.PurchasePrice, p.Category.Name))
                .ToListAsync();

            return Ok(selectProducts);
        }
    }
}