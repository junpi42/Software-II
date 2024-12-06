using AppForClothes.Shared.ProductDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AppForClothes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger _logger;

        public ProductsController(ApplicationDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Products/GetProductsForPurchase
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ProductForPurchaseDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetProductsForPurchase(
            string? productName,
            string? productCategory,
            string? gender,
            string? size,
            string? typeOfClothing)
        {
            var query = _context.Products
                .Include(p => p.Category) // Incluimos la categoría
                .Where(product => product.Quantity > 0); // Filtro de stock disponible

            // Filtros opcionales
           

            

            if (!string.IsNullOrEmpty(gender))
            {
                query = query.Where(p => p.Gender == gender);
            }

            if (!string.IsNullOrEmpty(size))
            {
                query = query.Where(p => p.Size == size);
            }

            if (!string.IsNullOrEmpty(typeOfClothing))
            {
                query = query.Where(p => p.Type == typeOfClothing);
            }

            // Orden y selección final del DTO
            var selectProducts = await query
                .OrderBy(p => p.Name)
                .Select(p => new ProductForPurchaseDTO(
                    p.Id,
                    p.Name,
                    p.SellPrice,
                    p.Gender,
                    p.Size,
                    p.Type,
                    p.Quantity)) // Usar p.Quantity como Stock
                .ToListAsync();

            return Ok(selectProducts);

        }
    }
}
