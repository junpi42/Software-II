using AppForClothes.API.Models;
using AppForClothes.Shared.RestockDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AppForClothes.API.Controllers.Restocks
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestocksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RestocksController> _logger;

        public RestocksController(ApplicationDbContext context, ILogger<RestocksController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(typeof(RestockDetailDTO), (int)HttpStatusCode.Created)]
        public async Task<ActionResult> CreateRestock([FromBody] RestockForCreateDTO dto)
        {
            if (!ModelState.IsValid || dto.Items == null || !dto.Items.Any())
            {
                return BadRequest("Invalid restock request or no products selected.");
            }

            var manager = await _context.Users.OfType<ApplicationUser>()
                .FirstOrDefaultAsync(u => u.Email == dto.ManagerEmail);
            if (manager == null)
            {
                return BadRequest("Manager not found.");
            }

            var restock = new Restock
            {
                DeliveryAddress = dto.DeliveryAddress,
                ExpectedDeliveryDate = DateOnly.FromDateTime(dto.ExpectedDeliveryDate),
                PaymentMethod = dto.PaymentMethod,
                RestockDate = DateTime.UtcNow,
                TotalPrice = (double)dto.TotalPrice,
                ApplicationUser = manager,
                RestockState = RestockStates.Confirmed,
                RestockProducts = new List<RestockProduct>()
            };

            foreach (var item in dto.Items)
            {
                var ps = await _context.ProductSupplied
                    .Include(ps => ps.Product)
                    .FirstOrDefaultAsync(p => p.ProductSuppliedId == item.ProductSuppliedId);

                if (ps == null)
                    return BadRequest($"ProductSupplied with ID {item.ProductSuppliedId} not found.");

                restock.RestockProducts.Add(new RestockProduct
                {
                    ProductSupplied = ps,
                    Quantity = item.Quantity,
                    UnityPrice = (double)item.Price
                });

                ps.Product.Quantity += item.Quantity;
            }

            _context.Restock.Add(restock);
            await _context.SaveChangesAsync();

            var detailDto = new RestockDetailDTO(
                restock.RestockId,
                restock.DeliveryAddress,
                dto.Items,
                manager.Email,
                dto.PaymentMethod,
                dto.ExpectedDeliveryDate,
                restock.RestockDate
            );

            return CreatedAtAction(nameof(CreateRestock), new { id = restock.RestockId }, detailDto);
        }
    }
}
