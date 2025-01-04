using AppForClothes.Shared.ProductDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AppForClothes.API.Controllers.Products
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

        // GET: api/Products/GetProductsForPurchase
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ProductForPurchaseDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetProductsForPurchase(string? genre = null, string? productType = null)
        {
            // Si no se especifica un filtro, devuelve todos los productos automáticamente.
            IList<ProductForPurchaseDTO> selectProducts = await _context.Products
                .Include(m => m.Category)
                .Include(m => m.OrderItems).ThenInclude(pi => pi.Order)
                .Where(product => product.Quantity > 0 // Siempre filtra productos con cantidad > 0
                    && (string.IsNullOrEmpty(genre) || product.Gender.Equals(genre)) // Aplica filtro de género si está presente
                    && (string.IsNullOrEmpty(productType) || product.Category.Name.Equals(productType))) // Aplica filtro de tipo de producto si está presente
                .OrderBy(m => m.Name)
                .Select(m => new ProductForPurchaseDTO(m.Id, m.Name, m.Category.Name, m.Gender, m.PurchasePrice, m.Quantity, m.Size, m.Quantity))
                .ToListAsync();

            // Si no hay productos, registrar advertencia
            if (!selectProducts.Any())
            {
                _logger.LogWarning("No products found matching the given filters.");
            }

            return Ok(selectProducts); // Devuelve la lista de productos al cliente
        }

    }
}
