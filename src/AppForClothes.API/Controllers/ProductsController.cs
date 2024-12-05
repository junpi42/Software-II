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
        private ILogger _logger;

        public ProductsController(ApplicationDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Products/GetProductsForPurchase
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ProductDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetProductsForPurchase(string? productName, string? productCategory)
        {
            IList<ProductDTO> selectProducts = await _context.Products

                // Incluir la relación con la categoría del producto
                .Include(p => p.Category)

                // Filtro por cantidad disponible
                .Where(product => product.Quantity > 0 // Comprobamos que hay stock disponible
                    && (productName == null || product.Name.Contains(productName)) // Filtrar por nombre si se proporciona
                    && (productCategory == null || product.Category.Name.Equals(productCategory))) // Filtrar por categoría si se proporciona

                .OrderBy(p => p.Name)

                // Seleccionamos el DTO con la información que necesitamos
                .Select(p => new ProductDTO(p.Id, p.Name, p.Category.Name, p.SellPrice))
                .ToListAsync();

            return Ok(selectProducts);
        }
    }
}

// DTO actualizado para adaptarse a los datos requeridos
namespace AppForClothes.Shared.ProductDTOs
{
    public class ProductDTO
    {
        public ProductDTO(int id, string name, string category, decimal sellPrice)
        {
            Id = id;
            Name = name;
            Category = category;
            SellPrice = sellPrice;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal SellPrice { get; set; }
    }
}
