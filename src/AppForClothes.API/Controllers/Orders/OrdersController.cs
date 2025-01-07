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
        [ProducesResponseType(typeof(IList<OrderDetailDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetPurchase(string? username = null, int? id = null)
        {
            // Si no se especifica un filtro, devuelve todas las órdenes automáticamente.
            IList<OrderDetailDTO> selectOrders = await _context.Orders
                .Include(order => order.OrderItems) // Incluye los ítems del pedido
                    .ThenInclude(orderItem => orderItem.Product) // Incluye los productos relacionados
                .Where(order =>
                    (string.IsNullOrEmpty(username) || order.CustomerUserName.Equals(username)) // Aplica filtro de username si está presente
                    && (!id.HasValue || order.Id == id.Value)) // Aplica filtro de ID si está presente
                .OrderBy(order => order.OrderDate) // Ordena por fecha de pedido
                .Select(order => new OrderDetailDTO(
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
                ))
                .ToListAsync();

            // Si no hay órdenes, registrar advertencia
            if (!selectOrders.Any())
            {
                _logger.LogWarning("No orders found matching the given filters.");
            }

            return Ok(selectOrders); // Devuelve la lista de órdenes al cliente
        }






        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(typeof(OrderDetailDTO), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.Conflict)]
        public async Task<ActionResult> CreateOrder(OrderForCreateDTO orderForCreate)
        {
            // Validación inicial: verificar si hay al menos un producto en el pedido
            if (orderForCreate.OrderItems.Count == 0)
            {
                ModelState.AddModelError("OrderItems", "Error! You must include at least one product in the order.");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            // Validar productos y verificar cantidades disponibles
            foreach (var item in orderForCreate.OrderItems)
            {
                if (item.Quantity <= 0)
                {
                    ModelState.AddModelError("OrderItems", $"Error! Product {item.Name} must have a quantity greater than 0.");
                    continue;
                }

                // Incluir la categoría al buscar el producto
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

            // Verificar usuario
            var user = _context.ApplicationUsers.FirstOrDefault(u => u.UserName == orderForCreate.Email);
            if (user == null)
            {
                ModelState.AddModelError("CustomerUserName", "Error! User does not exist.");
            }

            // Verificar si hubo errores durante las validaciones
            if (ModelState.ErrorCount > 0)
            {
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            // Crear el pedido
            var order = new Order(
                orderForCreate.Email,
                orderForCreate.CustomerFullName,
                user,
                orderForCreate.DeliveryAddress,
                DateTime.Now,
                new List<OrderItem>()
            );

            // Agregar los productos al pedido y ajustar el stock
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

            // Calcular el precio total del pedido
            order.TotalPrice = order.OrderItems.Sum(oi => oi.Quantity * oi.Product.PurchasePrice);

            // Guardar el pedido en la base de datos
            _context.Orders.Add(order);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("SaveChangesError", "An error occurred while saving the order.");
                _logger.LogCritical($"Exception while saving the order: {ex.Message}");
                return Conflict(new ValidationProblemDetails(ModelState));
            }

            // Crear y devolver el DTO del pedido
            try
            {
                var orderDetail = new OrderDetailDTO(
                    order.Id,
                    order.DeliveryAddress,
                    order.OrderItems.Select(oi => new OrderItemDTO(
                        oi.Product?.Id ?? 0, // Validar si el producto es null
                        oi.Product?.Name ?? "Unknown", // Validar si el nombre es null
                        oi.Product?.PurchasePrice ?? 0m, // Validar si el precio es null
                        oi.Product?.Category?.Name ?? "No Category", // Validar si la categoría es null
                        oi.Quantity,
                        oi.Product?.Size ?? "Unknown"

                    )).ToList(),
                    order.CustomerUserName,
                    order.CustomerNameSurname,
                    order.OrderDate
                );

                return CreatedAtAction("GetPurchase", new { id = order.Id }, orderDetail);
            }
            catch (NullReferenceException ex)
            {
                _logger.LogError(ex, "Null reference encountered while creating OrderDetailDTO");
                return StatusCode(500, "An unexpected error occurred.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the request.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

    }
}
