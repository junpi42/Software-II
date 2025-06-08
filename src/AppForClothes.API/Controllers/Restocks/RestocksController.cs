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

            if (dto.ExpectedDeliveryDate == default)
            {
                return BadRequest("ExpectedDeliveryDate is required.");
            }


            var manager = _context.ApplicationUsers.FirstOrDefault(u => u.UserName == dto.ManagerEmail);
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

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IEnumerable<RestockDetailDTO>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetRestocks(string username, int? id = null)
        {
            var manager = await _context.Users.OfType<ApplicationUser>()
                .FirstOrDefaultAsync(u => u.UserName == username);

            if (manager == null)
            {
                return BadRequest("Manager not found.");
            }

            if (id.HasValue)
            {
                var restock = await _context.Restock
                    .Include(r => r.RestockProducts)
                        .ThenInclude(rp => rp.ProductSupplied)
                            .ThenInclude(ps => ps.Product)
                                .ThenInclude(p => p.Brand)
                    .FirstOrDefaultAsync(r => r.RestockId == id && r.ApplicationUser.UserName == username);

                if (restock == null)
                    return NotFound();

                var dto = new RestockDetailDTO(
                    restock.RestockId,
                    restock.DeliveryAddress,
                    restock.RestockProducts.Select(rp => new RestockItemDTO
                    {
                        ProductSuppliedId = rp.ProductSuppliedId,
                        Name = rp.ProductSupplied.Product.Name,
                        Brand = rp.ProductSupplied.Product.Brand.Name,
                        Size = rp.ProductSupplied.Product.Size,
                        Quantity = rp.Quantity,
                        Price = (decimal)rp.UnityPrice
                    }).ToList(),
                    manager.Email,
                    restock.PaymentMethod,
                    restock.ExpectedDeliveryDate.ToDateTime(TimeOnly.MinValue),
                    restock.RestockDate
                );

                return Ok(new List<RestockDetailDTO> { dto });
            }
            else
            {
                var restocks = await _context.Restock
                    .Include(r => r.RestockProducts)
                        .ThenInclude(rp => rp.ProductSupplied)
                            .ThenInclude(ps => ps.Product)
                                .ThenInclude(p => p.Brand)
                    .Where(r => r.ApplicationUser.UserName == username)
                    .OrderBy(r => r.RestockDate)
                    .ToListAsync();

                if (!restocks.Any())
                    return NotFound();

                var result = restocks.Select(restock => new RestockDetailDTO(
                    restock.RestockId,
                    restock.DeliveryAddress,
                    restock.RestockProducts.Select(rp => new RestockItemDTO
                    {
                        ProductSuppliedId = rp.ProductSuppliedId,
                        Name = rp.ProductSupplied.Product.Name,
                        Brand = rp.ProductSupplied.Product.Brand.Name,
                        Size = rp.ProductSupplied.Product.Size,
                        Quantity = rp.Quantity,
                        Price = (decimal)rp.UnityPrice
                    }).ToList(),
                    manager.Email,
                    restock.PaymentMethod,
                    restock.ExpectedDeliveryDate.ToDateTime(TimeOnly.MinValue),
                    restock.RestockDate
                )).ToList();

                return Ok(result);
            }
        }
    }
}