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
            if (_context.Purchases == null)
            {
                _logger.LogError("Error: Purchases table does not exist");
                return NotFound();
            }

            var purchasedto = await _context.Purchases
             .Where(purchase => purchase.Id == id)
                 .Include(purchase => purchase.PurchaseItems) //join table PurchaseItems
                    .ThenInclude(purchaseItem => purchaseItem.Movie) //then join table Movies
                        .ThenInclude(movie => movie.Genre) //then join table Genre
             .Select(purchase => new PurchaseDetailDTO(purchase.Id, purchase.DeliveryAddress,
                    purchase.PurchaseItems
                        .Select(pi => new PurchaseItemDTO(pi.Movie.Id,
                                pi.Movie.Title, pi.Movie.PriceForPurchase,
                                pi.Movie.Genre.Name, pi.Quantity)).ToList<PurchaseItemDTO>(),
                    purchase.CustomerUserName, purchase.CustomerNameSurname,
                    (Shared.PaymentMethodTypes)purchase.PaymentMethod, purchase.PurchaseDate))
             .FirstOrDefaultAsync();


            if (purchasedto == null)
            {
                _logger.LogError($"Error: Purchase with id {id} does not exist");
                return NotFound();
            }

            return Ok(purchasedto);
        }
    }
}
