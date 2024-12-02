using AppForClothes.Shared.MembershipDTOs;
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
        [ProducesResponseType(typeof(MembershipForCreate), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.Conflict)]
        public async Task<ActionResult> CreateMembershipAndAssignToCustomers(MembershipForCreate membershipForCreate)
        {
       
            if (membershipForCreate.Customers == null || membershipForCreate.Customers.Count == 0)
            {
                ModelState.AddModelError("Customers", "Error! You must include at least one customer to assign the membership to.");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            if (_context.Memberships.Any(m => m.MembershipName == membershipForCreate.MembershipName))
            {
                ModelState.AddModelError("MembershipName", $"A membership with the name {membershipForCreate.MembershipName} already exists.");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

          
            var membership = new Membership
            {
                MembershipName = membershipForCreate.MembershipName,
                MembershipDescription = membershipForCreate.MembershipDescription,
                ApplicableDiscounts = membershipForCreate.ApplicableDiscounts,
                StartDate = membershipForCreate.StartDate,
                EndDate = membershipForCreate.EndDate,
                PromotionId = membershipForCreate.PromotionId,
                Status = membershipForCreate.Status
            };

            _context.Memberships.Add(membership);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("SaveChangesError", "Errors while saving the membership.");
                _logger.LogCritical("Exception while saving the membership: " + ex.Message);
                return Conflict(new ValidationProblemDetails(ModelState));
            }


            foreach (var customerDto in membershipForCreate.Customers)
            {
                var user = await _context.ApplicationUsers.FindAsync(customerDto.ApplicationUserId);
                if (user == null)
                {
                    ModelState.AddModelError("Customers", $"Error! Customer with Id {customerDto.ApplicationUserId} does not exist.");
                }
                else
                {
                    var membershipCustomer = new MembershipCustomer
                    {
                        ApplicationUserId = user.Id,
                        MembershipId = membership.MembershipId,
                        PersonalizedMessage = customerDto.PersonalizedMessage
                    };
                    _context.MembershipCustomers.Add(membershipCustomer);
                }
            }

    
            if (ModelState.ErrorCount > 0)
            {
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("SaveChangesError", "Errors while saving the membership customers.");
                _logger.LogCritical("Exception while saving the membership customers: " + ex.Message);
                return Conflict(new ValidationProblemDetails(ModelState));
            }


            var membershipDetail = new MembershipForCreate
            {
                MembershipId = membership.MembershipId,
                MembershipName = membership.MembershipName,
                MembershipDescription = membership.MembershipDescription,
                ApplicableDiscounts = membership.ApplicableDiscounts,
                StartDate = membership.StartDate,
                EndDate = membership.EndDate,
                PromotionId = membership.PromotionId,
                Status = membership.Status,
                Customers = membershipForCreate.Customers.Select(c => new CustomerDetailDTO
                {
                    ApplicationUserId = c.ApplicationUserId,
                    Name = _context.ApplicationUsers.Find(c.ApplicationUserId).Name,
                    Surname = _context.ApplicationUsers.Find(c.ApplicationUserId).Surname,
                    Email = _context.ApplicationUsers.Find(c.ApplicationUserId).Email,
                    PersonalizedMessage = c.PersonalizedMessage
                }).ToList()
            };

            return CreatedAtAction("GetMembership", new { id = membership.MembershipId }, membershipDetail);
        }

        
    }




}
}