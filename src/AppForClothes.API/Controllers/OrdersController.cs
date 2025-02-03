using AppForClothes.API.Models;
using AppForClothes.Shared.OrderDTOs;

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
        [ProducesResponseType(typeof(IEnumerable<OrderDetailDTO>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetPurchase(int? id) // Hacemos que el parámetro sea opcional
        {
            

            if (id.HasValue) // Si se proporciona un id, devolvemos un pedido específico
            {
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
                                pi.Product.PurchasePrice,
                                pi.Product.Category.Name,
                                pi.Quantity
                            ))
                            .ToList(),
                        order.CustomerUserName,
                        order.CustomerNameSurname,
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
            else // Si no se proporciona un id, devolvemos todos los pedidos
            {
                var orders = await _context.Orders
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
                                pi.Product.PurchasePrice,
                                pi.Product.Category.Name,
                                pi.Quantity
                            ))
                            .ToList(),
                        order.CustomerUserName,
                        order.CustomerNameSurname,
                        order.OrderDate
                    ))
                    .ToListAsync();

                if (!orders.Any())
                {
                    _logger.LogError("Error: No orders found");
                    return NotFound();
                }

                return Ok(orders);
            }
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

            if (!orderForCreate.DeliveryAddress.Contains(","))
            {
                ModelState.AddModelError("Address", "Address must be split by ','");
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
            var user = _context.ApplicationUsers.FirstOrDefault(u => u.UserName == orderForCreate.UserName);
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
            await _context.SaveChangesAsync();

            // Crear un DTO para devolver detalles del pedido usando el constructor
            var orderDetailDTO = new OrderDetailDTO(
                order.Id,
                order.DeliveryAddress,
                order.OrderItems.Select(oi => new OrderItemDTO(
                    oi.Product.Id,
                    oi.Product.Name,
                    oi.Product.PurchasePrice,
                    oi.Product.Category.Name, // Asegurando que el tipo esté presente
                    oi.Quantity
                )).ToList(),
                order.CustomerUserName,
                order.CustomerNameSurname,
                order.OrderDate
            );

            return Ok( orderDetailDTO );
        }




    }
}
