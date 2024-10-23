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
        //[ProducesResponseType(typeof(double),(int) HttpStatusCode.OK)]
        //[ProducesResponseType(typeof(string),(int) HttpStatusCode.BadRequest)]

        //public async Task<ActionResult> ComputeDivision(double op1, double op2)
        //{
        //    if (op2 == 0)
        //        return BadRequest("Op2 must be different from 0");
        //    double result= op1/op2;
        //    return Ok(result);
        //}

        [HttpGet]
        [Route("[action]")]
        [ProduceResponseType(typeof(IList<Cloth>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetMoviesForRental()
        {
            IList<Cloth> cloth = await _context.Cloths.ToListAsync();
            return Ok(cloths);
        }
    }
}
