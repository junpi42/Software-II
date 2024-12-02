using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace AppForClothes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembershipController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MembershipController> _logger;

        public MembershipController(ApplicationDbContext context, ILogger<MembershipController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(typeof(Membership), (int)HttpStatusCode.Created)]
        public async Task<ActionResult> CreateMembership([FromBody] Membership membership)
        {
            try
            {
                if (membership == null)
                {
                    return BadRequest("The information of the membership is null");
                }

                _context.Memberships.Add(membership);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(CreateMembership), new { id = membership.MembershipId }, membership);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en CreateMembership: {ex.Message}");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error ocurred creating the membership");
            }
        }
    }
}