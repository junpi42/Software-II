using AppForClothes.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using System.Net;
using AppForClothes.API.ApplicatonUserDTOs;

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
            try
            {
                IList<ApplicationUserForMembershipDTO> selectCustomers = await _context.ApplicationUsers

                    .Include(m => m.MembershipCustomer)
                        .ThenInclude(mc => mc.Membership)

                    .Where(m => (string.IsNullOrEmpty(name) || m.Name.Contains(name))
                                && (string.IsNullOrEmpty(email) || m.Email.Contains(email)))
                    .OrderBy(m => m.Name)
                    .Select(m => new ApplicationUserForMembershipDTO(m.Id, m.Name, m.Surname, m.Email, m.MembershipCustomer.Membership.MembershipName ?? "No Membership")
                    )
                    .ToListAsync();

                return Ok(selectCustomers);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetCustomersForMembership: {ex.Message}");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving customers.");
            }
        }
    }
}
