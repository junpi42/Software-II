using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AppForClothes.Shared.ProductDTOs;

namespace AppForClothes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PromotionController> _logger;

        public PromotionController(ApplicationDbContext context, ILogger<PromotionController> logger)
        {
            _context = context;
            _logger = logger;
        }

        //GET: api/Promotions/GetProductsToPromote
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ProductToPromoteDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetProductsToPromote(int minimumStock = 0, string? category = null)
        {
            //Si el stock es cero es cero no lo devuelve
            IList<ProductToPromoteDTO> selectedProducts = await _context.Products
                .Include(m => m.Category)
                .Where(product => product.Quantity > minimumStock
                    && (string.IsNullOrEmpty(category) || product.Category.Name.Equals(category))) // Filtra por categoría si se ha proporcionado
                .OrderBy(m => m.Name)
                .Select(m => new ProductToPromoteDTO(
                    m.Id,
                    m.Name,
                    m.Category.Name,
                    m.Gender, 
                    m.Quantity, //Tiene otro nombre en la clase product. Cambiar tb en DTO
                    m.PurchasePrice,
                    m.SellPrice
                ))
                .ToListAsync();

                if (!selectedProducts.Any())
                {
                    _logger.LogWarning("No products found matching the given promotion filters.");
                }

                return Ok(selectedProducts); // Devuelve la lista de productos al cliente
        }
    }
}
