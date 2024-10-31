using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;
using System;
using AppForClothes.API.Data;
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
        [ProducesResponseType(typeof(IList<ProductToPromoteDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetProductsToPromote()
        {
           var products = await _context.Products
                .Select(p => new ProductToPromoteDTO(p.Id, p.Name, p.SellPrice))
                .ToListAsync();
            return Ok(products);
        }

    }
}
