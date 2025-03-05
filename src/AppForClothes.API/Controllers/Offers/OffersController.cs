using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AppForClothes.Shared.OfferDTOs;

namespace AppForClothes.API.Controllers.Offers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OffersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OffersController> _logger;

        public OffersController(ApplicationDbContext context, ILogger<OffersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Promotions/GetProductsToPromote
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ProductToOfferDTO>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetProductsToPromote(int? minimumStock, string? category = null)
        {
            if (minimumStock == null || minimumStock <= 0)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Stock Value",
                    Detail = "The minimumStock parameter must be greater than zero.",
                    Status = (int)HttpStatusCode.BadRequest
                });
            }

            if (!string.IsNullOrEmpty(category))
            {
                bool categoryExists = await _context.TypeofClothes.AnyAsync(c => c.Name.Equals(category));
                if (!categoryExists)
                {
                    return NotFound(new ProblemDetails
                    {
                        Title = "Category Not Found",
                        Detail = $"The category '{category}' does not exist.",
                        Status = (int)HttpStatusCode.NotFound
                    });
                }
            }

            IList<ProductToOfferDTO> selectedProducts = await _context.Products
                .Include(m => m.Category)
                .Where(product => product.Quantity >= minimumStock
                    && (string.IsNullOrEmpty(category) || product.Category.Name.Equals(category)))
                .OrderBy(m => m.Name)
                .Select(m => new ProductToOfferDTO(
                    m.Id,
                    m.Name,
                    m.Category.Name,
                    m.Gender,
                    m.Quantity,
                    m.PurchasePrice,
                    m.SellPrice
                ))
                .ToListAsync();

            if (!selectedProducts.Any())
            {
                return NotFound(new ProblemDetails
                {
                    Title = "No Products Found",
                    Detail = "No products match the given promotion filters.",
                    Status = (int)HttpStatusCode.NotFound
                });
            }

            return Ok(selectedProducts);
        }


        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.Conflict)]
        public async Task<ActionResult> CreateOffer(OfferForCreateDTO offerForCreate)
        {
            if (offerForCreate.ProductIds.Count == 0)
            {
                ModelState.AddModelError("ProductIds", "Error! You must include at least one product in the offer.");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            if (offerForCreate.StartDate.HasValue && offerForCreate.EndDate.HasValue &&
                offerForCreate.StartDate > offerForCreate.EndDate)
            {
                ModelState.AddModelError("DateRange", "The start date cannot be later than the end date.");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            var products = new List<Product>();

            foreach (var productId in offerForCreate.ProductIds)
            {
                var product = await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == productId);

                if (product == null)
                {
                    ModelState.AddModelError("ProductIds", $"Error! Product with ID {productId} does not exist.");
                    continue;
                }

                products.Add(product);
            }

            if (ModelState.ErrorCount > 0)
            {
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            var offeredProducts = products.Select(product => new OfferedProduct
            {
                ProductId = product.Id,
                Product = product,
                DiscountPercentage = offerForCreate.DiscountPercentage,
                PriceWithDiscount = product.SellPrice - (product.SellPrice * offerForCreate.DiscountPercentage / 100)
            }).ToList();

            var offer = new Offer(
                offerForCreate.Name,
                offerForCreate.DiscountPercentage,
                offerForCreate.StartDate,
                offerForCreate.EndDate,
                offeredProducts,
                null
            );

            _context.Offers.Add(offer);
            await _context.SaveChangesAsync();

            try
            {
                return Ok("Offer created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating offer: {ex.Message}");
                return StatusCode(500, "Internal Server Error");
            }
        }

    }
}
