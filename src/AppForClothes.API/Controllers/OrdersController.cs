using AppForClothes.Shared.ProductDTOs;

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

    [HttpPost]
    [Route("[action]")]
    public async Task<ActionResult> CreateOrder(OrderForCreateDTO orderForCreate)
    {
        // Validación de existencia de la tabla Orders
        if (_context.Orders == null)
        {
            _logger.LogError("Error: Order table does not exist");
            return Problem("Entity set 'ApplicationDbContext.Orders' is null.");
        }

        // Validación del Cliente
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == orderForCreate.ClientEmail);
        if (customer == null)
        {
            _logger.LogError("Error: Customer with email does not exist");
            ModelState.AddModelError("ClientEmail", "Error! The email is not valid. Try again or register");
            return BadRequest(new ValidationProblemDetails(ModelState));
        }

        // Creación de la entidad Order
        var order = new Order(customer.Id, orderForCreate.ShippingAddress, orderForCreate.TotalPrice);

        // Procesar cada OrderItem
        foreach (var item in orderForCreate.OrderItems)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == item.ProductId);
            if (product == null)
            {
                ModelState.AddModelError("OrderItems", $"Error! Product with Id {item.ProductId} does not exist");
                continue;
            }

            if (product.Quantity < item.Quantity)
            {
                ModelState.AddModelError("OrderItems", $"Error! Product with Id {item.ProductId} only has {product.Quantity} units available but {item.Quantity} were selected");
                continue;
            }

            // Actualizar el inventario y agregar el OrderItem
            product.Quantity -= item.Quantity;
            order.OrderItem.Add(new OrderItem(order.Id, product.Id, item.Quantity, product.SellPrice));
        }

        if (ModelState.ErrorCount > 0)
        {
            return BadRequest(new ValidationProblemDetails(ModelState));
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        var orderDetail = new OrderDetailDTO
        {
            Id = order.Id,
            ShippingAddress = order.ShippingAddress,
            OrderItems = order.OrderItem.Select(oi => new OrderItemDTO
            {
                ProductId = oi.ProductId,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                TotalPrice = oi.TotalPrice,
                ProductName = _context.Products.FirstOrDefault(p => p.Id == oi.ProductId)?.Name
            }).ToList(),
            ClientEmail = customer.Email,
            ClientName = customer.Name,
            OrderDate = order.OrderDate
        };

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, orderDetail);
    }

    [HttpGet]
    [Route("[action]")]
    public async Task<ActionResult> GetOrder(int id)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItem)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            _logger.LogError($"Error: Order with id {id} does not exist");
            return NotFound();
        }

        var orderDetail = new OrderDetailDTO
        {
            Id = order.Id,
            ShippingAddress = order.ShippingAddress,
            OrderItems = order.OrderItem.Select(oi => new OrderItemDTO
            {
                ProductId = oi.ProductId,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                TotalPrice = oi.TotalPrice,
                ProductName = oi.Product.Name
            }).ToList(),
            ClientEmail = order.Customer.Email,
            ClientName = order.Customer.Name,
            
            OrderDate = order.OrderDate
        };

        return Ok(orderDetail);
    }
}