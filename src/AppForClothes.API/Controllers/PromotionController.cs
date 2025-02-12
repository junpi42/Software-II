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

        // GET: api/Promotions/GetProductsToPromote
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ProductToPromoteDTO>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetProductsToPromote(int? minimumStock, string? category = null)
        {
            if (minimumStock == null || minimumStock <= 0)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Stock Value",
                    Detail = "The minimumStock parameter must be greater than zero.",
                    Status = (int)HttpStatusCode.BadRequest
                });
            }

            if (!string.IsNullOrEmpty(category))
            {
                bool categoryExists = await _context.TypeofClothes.AnyAsync(c => c.Name.Equals(category));
                if (!categoryExists)
                {
                    return NotFound(new ProblemDetails
                    {
                        Title = "Category Not Found",
                        Detail = $"The category '{category}' does not exist.",
                        Status = (int)HttpStatusCode.NotFound
                    });
                }
            }

            IList<ProductToPromoteDTO> selectedProducts = await _context.Products
                .Include(m => m.Category)
                .Where(product => product.Quantity >= minimumStock
                    && (string.IsNullOrEmpty(category) || product.Category.Name.Equals(category)))
                .OrderBy(m => m.Name)
                .Select(m => new ProductToPromoteDTO(
                    m.Id,
                    m.Name,
                    m.Category.Name,
                    m.Gender,
                    m.Quantity,
                    m.PurchasePrice,
                    m.SellPrice
                ))
                .ToListAsync();

            if (!selectedProducts.Any())
            {
                return NotFound(new ProblemDetails
                {
                    Title = "No Products Found",
                    Detail = "No products match the given promotion filters.",
                    Status = (int)HttpStatusCode.NotFound
                });
            }

            return Ok(selectedProducts);
        }
    }
}
