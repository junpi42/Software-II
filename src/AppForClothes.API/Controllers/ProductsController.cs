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
        public async Task<ActionResult> GetProductsForPurchase( string? productName,string? productCategory)
            
        {
            IList<ProductForPurchaseDTO> selectProducts = await_context.Products
            .Include(m => m.Type)

            .Include(m => m.OrderItems).ThenInclude(pi => pi.Order)

            .Where(product => product.QuantityforPurchase >0
                && (productName == null || product.Name.Contains(productName)
                && (productType == null || product.type.Name.Equals(product.Type)))
            .OrderBy(m => m.Name)

            .Select(m => new ProductForPurchaseDTO(m.Id, m.Name, m.Type.Name,
                        m.PriceForPurchase, m.QuantityForPurchase)
                    )
                )
                .ToListAsync(); 
            return Ok(selectProducts);



           
        }
    }
}
