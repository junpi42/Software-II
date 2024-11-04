//I add this line because if not it doesn't recognize the class, but I don't know if it has to be added or not
using AppForClothes.API.ProductDTOs;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace AppForClothes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClothsController : ControllerBase
    {

        private readonly ApplicationDbContext _context;
        private readonly ILogger<ClothsController> _logger;

        public ClothsController(ApplicationDbContext context, ILogger<ClothsController> logger)

        {
            _context = context;
            _logger = logger;
        }
        //[HttpGet]
        //[ProducesResponseType(typeof(double), (int)HttpStatusCode.OK)]
        //[ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]

        //public async Task<ActionResult> ComputeDivision(double op1, double op2)
        //{
        //    if (op2 == 0)
        //        return BadRequest("Op2 must be different from 0");
        //    double result = op1 / op2;
        //    return Ok(result);
        //}

        [HttpGet]
        [Route("[action]")]

        [ProducesResponseType(typeof(IList<ProductForBuyingDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetMoviesForRental(string? name, string? category)
        {
            IList<ProductForBuyingDTO> cloth = await _context
                .Products
                .Include(m => m.Category)
                .Include(m => BuyingItems).ThenInclude(ri => ri.Buying)
                .Where(m => m.Name.Contains(name) || name == null)
                && (m.Category.Name == category || category == null)
                .OrderBy(m => m.Title)
                .Select(m => new ProductForBuyingDTO(m.Id, m.Name, m.Category.Name, m.BuyingItems.Max(ri => ri))
                .ToLystAsync());
            return Ok(cloth);
        }
    }
}
