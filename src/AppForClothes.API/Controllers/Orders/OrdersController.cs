using AppForClothes.Shared.OrderDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AppForClothes.API.Controllers.Orders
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
        [ProducesResponseType(typeof(IEnumerable<OrderDetailDTO>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult> GetPurchase(string username, int? id = null)
        {

            if (string.IsNullOrWhiteSpace(username))
            {
                _logger.LogWarning("El parámetro username es obligatorio.");
                return BadRequest("El parámetro username es obligatorio.");
            }

            if (id.HasValue)
            {
                // Buscar el pedido con el id dado y que pertenezca al usuario indicado
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                            .ThenInclude(p => p.Category)
                    .Where(o => o.Id == id.Value && o.CustomerUserName.Equals(username))
                    .FirstOrDefaultAsync();

                if (order == null)
                {
                    _logger.LogWarning($"No se encontró ningún pedido con id {id.Value} para el usuario {username}.");
                    return NotFound();
                }

                var orderDetail = new OrderDetailDTO(
                    order.Id,
                    order.DeliveryAddress,
                    order.OrderItems.Select(oi => new OrderItemDTO(
                        oi.Product.Id,
                        oi.Product.Name,
                        oi.Product.PurchasePrice,
                        oi.Product.Category.Name,
                        oi.Quantity,
                        oi.Product.Size
                    )).ToList(),
                    order.CustomerUserName,
                    order.CustomerNameSurname,
                    order.OrderDate
                );

                return Ok(new List<OrderDetailDTO> { orderDetail });
            }
            else
            {
                // Si no se proporciona id, se obtienen todos los pedidos del usuario indicado
                var orders = await _context.Orders
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                            .ThenInclude(p => p.Category)
                    .Where(o => o.CustomerUserName.Equals(username))
                    .OrderBy(o => o.OrderDate)
                    .ToListAsync();

                if (orders == null || !orders.Any())
                {
                    _logger.LogWarning($"No se encontraron pedidos para el usuario {username}.");
                    return NotFound();
                }

                var ordersDetail = orders.Select(order => new OrderDetailDTO(
                    order.Id,
                    order.DeliveryAddress,
                    order.OrderItems.Select(oi => new OrderItemDTO(
                        oi.Product.Id,
                        oi.Product.Name,
                        oi.Product.PurchasePrice,
                        oi.Product.Category.Name,
                        oi.Quantity,
                        oi.Product.Size
                    )).ToList(),
                    order.CustomerUserName,
                    order.CustomerNameSurname,
                    order.OrderDate
                )).ToList();

                return Ok(ordersDetail);
            }
        }


        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(typeof(OrderDetailDTO), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.Conflict)]
        public async Task<ActionResult> CreateOrder(OrderForCreateDTO orderForCreate)
        {
            if (orderForCreate.OrderItems.Count == 0)
            {
                ModelState.AddModelError("OrderItems", "Error! You must include at least one product in the order.");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            if (!orderForCreate.DeliveryAddress.Contains(","))
            {
                ModelState.AddModelError("Address", "Address must be split by ','");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            foreach (var item in orderForCreate.OrderItems)
            {
                if (item.Quantity <= 0)
                {
                    ModelState.AddModelError("OrderItems", $"Error! Product {item.Name} must have a quantity greater than 0.");
                    continue;
                }

                var product = await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == item.ProductID);

                if (product == null)
                {
                    ModelState.AddModelError("OrderItems", $"Error! {item.Name} with ID {item.ProductID} does not exist in the database.");
                    continue;
                }

                if (product.Quantity < item.Quantity)
                {
                    ModelState.AddModelError("OrderItems", $"Error! Product {product.Name} only has {product.Quantity} units available, but {item.Quantity} were selected.");
                }
            }

            var user = _context.ApplicationUsers.FirstOrDefault(u => u.UserName == orderForCreate.UserName);
            if (user == null)
            {
                ModelState.AddModelError("CustomerUserName", "Error! User does not exist.");
            }

            if (ModelState.ErrorCount > 0)
            {
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            var order = new Order(
                orderForCreate.Email,
                orderForCreate.CustomerFullName,
                user,
                orderForCreate.DeliveryAddress,
                DateTime.Now,
                new List<OrderItem>()
            );

            foreach (var item in orderForCreate.OrderItems)
            {
                var product = await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == item.ProductID);

                if (product != null && product.Quantity >= item.Quantity)
                {
                    product.Quantity -= item.Quantity;
                    order.OrderItems.Add(new OrderItem(product, item.Quantity, order));
                }
            }

            order.TotalPrice = order.OrderItems.Sum(oi => oi.Quantity * oi.Product.PurchasePrice);

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            try
            {
                var orderDetail = new OrderDetailDTO(
                    order.Id,
                    order.DeliveryAddress,
                    order.OrderItems.Select(oi => new OrderItemDTO(
                        oi.Product?.Id ?? 0,
                        oi.Product?.Name ?? "Unknown",
                        oi.Product?.PurchasePrice ?? 0m,
                        oi.Product?.Category?.Name ?? "No Category",
                        oi.Quantity,
                        oi.Product?.Size ?? "Unknown"
                    )).ToList(),
                    order.CustomerUserName,
                    order.CustomerNameSurname,
                    order.OrderDate
                );


                return CreatedAtAction(nameof(GetPurchase), new { id = order.Id }, orderDetail);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating order DTO: {ex.Message}");
                return StatusCode(500, "Internal Server Error");
            }
        }
    }
}
