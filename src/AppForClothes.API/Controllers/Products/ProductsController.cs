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

        
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ProductForPurchaseDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetProductsForPurchase(string? genre = null, string? productType = null)
        {
            
            IList<ProductForPurchaseDTO> selectProducts = await _context.Products
                .Include(m => m.Category)
                .Include(m => m.OrderItems).ThenInclude(pi => pi.Order)
                .Where(product => product.Quantity > 0 
                    && (string.IsNullOrEmpty(genre) || product.Gender.Equals(genre)) 
                    && (string.IsNullOrEmpty(productType) || product.Category.Name.Equals(productType))) 
                .OrderBy(m => m.Name)
                .Select(m => new ProductForPurchaseDTO(m.Id, m.Name, m.Category.Name, m.Gender, m.PurchasePrice, m.Quantity, m.Size, m.Quantity))
                .ToListAsync();

           
            if (!selectProducts.Any())
            {
                _logger.LogWarning("No products found matching the given filters.");
            }

            return Ok(selectProducts); 
        }

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ProductForRestockDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetProductsForRestock([FromQuery] string? supplierName = "Puma", [FromQuery] int? quantityLessThan = 5)
        {
            var query = _context.Products
                .Include(p => p.Brand)
                .Include(p => p.ProductsSupplied)
                    .ThenInclude(ps => ps.Supplier)
                .Where(p => p.Quantity < (quantityLessThan ?? 5))
                .Where(p => p.ProductsSupplied.Any(ps => ps.Supplier.Name == supplierName));

            var result = await query
                .OrderBy(p => p.Name)
                .Select(p => new ProductForRestockDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Brand = p.Brand.Name,
                    QuantityAvailable = p.Quantity,
                    Price = p.PurchasePrice,
                    ProductSuppliedId = p.ProductsSupplied
                        .First(ps => ps.Supplier.Name == supplierName) // asegúrate de filtrar primero con .Any(...)
                        .ProductSuppliedId

                })
                .ToListAsync();

            if (!result.Any())
            {
                _logger.LogInformation("No low-stock products found under the given filters.");
                return NotFound("No matching products.");
            }

            return Ok(result);
        }




    }
}
