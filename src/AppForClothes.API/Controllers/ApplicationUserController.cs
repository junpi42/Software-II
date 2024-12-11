using AppForClothes.API.ProductDTOs;
//using AppForClothes.Shared.ApplicationUserDTOs;


using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace AppForClothes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationUsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ApplicationUsersController> _logger;

        public ApplicationUsersController(ApplicationDbContext context, ILogger<ApplicationUsersController> logger)
        {
            _context = context;
            _logger = logger;
        }


        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ApplicationUserForMembershipDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetCustomersForMembership(string? name, string? email)
        {
            IList<ApplicationUserForMembershipDTO> selectUsers = await _context.ApplicationUsers
                .Include(u => u.MembershipCustomer)
                .Where(u => (name == null || u.Name.Contains(name))
                            && (email == null || u.Email.Contains(email)))
                .OrderBy(u => u.Name)
                .Select(u => new ApplicationUserForMembershipDTO(
                    u.Id,
                    u.Name,
                    u.Surname,
                    u.Email,
                    u.TotalSpending,
                    u.MembershipCustomer.PersonalizedMessage
                ))
                .ToListAsync();

            return Ok(selectUsers);
        }
    }
}
