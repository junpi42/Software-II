using AppForClothes.API.Models;
using AppForClothes.Shared.OrderDTOs;
using AppForMovies.Shared.OrderDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppForClothes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(ApplicationDbContext context, ILogger<OrdersController> logger)
        {
            _context = context;
            _logger = logger;
        }





        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(OrderDetailDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetPurchase(int id)
        {
            if (_context.Orders == null)
            {
                _logger.LogError("Error: Orders table does not exist");
                return NotFound();
            }

            var orderdto = await _context.Orders
            .Where(order => order.Id == id)
            .Include(order => order.OrderItems)
               .ThenInclude(orderItem => orderItem.Product)
            .ThenInclude(product => product.Category)
                .Select(order => new OrderDetailDTO(
                 order.Id,
                 order.DeliveryAddress,
                 order.OrderItems
                .Select(pi => new OrderItemDTO(
                pi.Product.Id,
                pi.Product.Name,
                pi.Product.PurchasePrice, // Ajusta el nombre del campo acorde a tu modelo
                pi.Product.Category.Name,     // Ajusta si la propiedad se llama Type/Genre/Category
                pi.Quantity
            ))
            .ToList(),
        order.CustomerUserName,
        order.CustomerNameSurname,
        (Shared.PaymentMethodTypes)order.PaymentMethod,
        order.OrderDate
    ))
    .FirstOrDefaultAsync();



            if (orderdto == null)
            {
                _logger.LogError($"Error: Purchase with id {id} does not exist");
                return NotFound();
            }

            return Ok(orderdto);
        }
    }
}
