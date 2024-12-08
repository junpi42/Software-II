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
        private readonly ILogger <ProductsController> _logger;

        public ProductsController(ApplicationDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Products/GetProductsForPurchase
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ProductForPurchaseDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetProductsForPurchase( string? productName,string? productType)
            
        {
            IList<ProductForPurchaseDTO> selectProducts = await _context.Products
            .Include(m => m.TypeofClothes)

            .Include(m => m.OrderItems).ThenInclude(pi => pi.Order)

            .Where(product => product.QuantityforPurchase >0
                && (productName == null || product.Name.Contains(productName)
                && (productType == null || product.TypeofClothes.Name.Equals(productType)))
            .OrderBy(m => m.Name)

            .Select(m => new ProductForPurchaseDTO(m.Id, m.Name, m.TypeofClothes.Name,
                        m.PriceForPurchase, m.QuantityForPurchase,
                        m.OrderItems.Count()
                        )
                    )
                )
                .ToListAsync(); 
            return Ok(selectProducts);



           
        }
    }
}
