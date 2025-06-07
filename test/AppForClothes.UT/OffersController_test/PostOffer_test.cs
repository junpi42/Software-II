using AppForClothes.API.Controllers.Offers;
using AppForClothes.API.Models;
using AppForClothes.Shared.OfferDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AppForClothes.UT.OffersController_test
{
    public class CreateOfferTests : AppForClothes4SqliteUT
    {
        public CreateOfferTests()
        {
            // Create test categories with required arguments
            var categories = new List<TypeofClothes>() {
                new TypeofClothes(1, "Camisetas", new List<Product>()),
                new TypeofClothes(2, "Pantalones", new List<Product>()),
                new TypeofClothes(3, "Accesorios", new List<Product>()),
            };

            var products = new List<Product>() {
                new Product(1,"T-Shirt", "Male", "M", 10, 15.99m, 19.99m, categories[0], null, null, null),
                new Product(2,"Jeans", "Female", "L", 5, 25.99m, 39.99m, categories[1], null, null, null),
                new Product(3,"Hat", "Unisex", "OneSize", 0, 5.99m, 9.99m, categories[2], null, null, null),
            };

            var brands = new List<Brand>
            {
                new Brand { Id = 1, Name = "Nike" },
                new Brand { Id = 2, Name = "Adidas" },
                new Brand { Id = 3, Name = "Puma" }
            };

            // Asignar marcas a los productos
            products[0].Brand = brands[0];
            products[1].Brand = brands[1];
            products[2].Brand = brands[2];


            ApplicationUser user = new ApplicationUser("Juan", "Picazo", "juan.picazo@alu.uclm.es", "Segovia,16");



            _context.Add(user);
            _context.AddRange(categories);
            _context.AddRange(products);

            _context.SaveChanges();
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task CreateOffer_Success_Test()
        {
            var validOffer = new OfferForCreateDTO
            {
                Name = "Spring Sale",
                DiscountPercentage = 20,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(7),
                ProductIds = new List<int> { 1, 2 }
            };

            var mockLogger = new Mock<ILogger<OffersController>>();
            var controller = new OffersController(_context, mockLogger.Object);

            var result = await controller.CreateOffer(validOffer);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var message = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Offer created successfully", message);

            // Verificar que la oferta está en la BD
            var offerInDb = _context.Offers
                .Include(o => o.PromotedProducts)
                .ThenInclude(p => p.Product)
                .FirstOrDefault(o => o.Name == validOffer.Name);

            Assert.NotNull(offerInDb);
            Assert.Equal(2, offerInDb.PromotedProducts.Count);
            Assert.Contains(offerInDb.PromotedProducts, p => p.ProductId == 1);
            Assert.Contains(offerInDb.PromotedProducts, p => p.ProductId == 2);
        }

        // ---- TEST ERRORES ----
        public static IEnumerable<object[]> TestCasesFor_CreateOffer_Error()
        {
            return new List<object[]>
            {
                // Caso 1: Sin productos
                new object[]
                {
                    new OfferForCreateDTO
                    {
                        Name = "Empty Offer",
                        DiscountPercentage = 10,
                        StartDate = DateTime.Today,
                        EndDate = DateTime.Today.AddDays(5),
                        ProductIds = new List<int>() // Sin productos
                    },
                    "Error! You must include at least one product in the offer."
                },

                // Caso 2: Producto inexistente
                new object[]
                {
                    new OfferForCreateDTO
                    {
                        Name = "Nonexistent Product Offer",
                        DiscountPercentage = 10,
                        StartDate = DateTime.Today,
                        EndDate = DateTime.Today.AddDays(5),
                        ProductIds = new List<int> { 999 } // Producto inexistente
                    },
                    "Error! Product with ID 999 does not exist."
                },

                // Caso 3: Fechas incorrectas (start > end)
                new object[]
                {
                    new OfferForCreateDTO
                    {
                        Name = "Invalid Dates Offer",
                        DiscountPercentage = 15,
                        StartDate = DateTime.Today.AddDays(7), // Fecha inicio mayor que fecha fin
                        EndDate = DateTime.Today,
                        ProductIds = new List<int> { 1 }
                    },
                    "The start date cannot be later than the end date."
                }
            };
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_CreateOffer_Error))]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task CreateOffer_Error_Test(OfferForCreateDTO offerForCreate, string expectedError)
        {
            var mockLogger = new Mock<ILogger<OffersController>>();
            var controller = new OffersController(_context, mockLogger.Object);

            var result = await controller.CreateOffer(offerForCreate);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            var allErrors = problemDetails.Errors.SelectMany(e => e.Value).ToList();
            Assert.Contains(expectedError, allErrors);
        }
    }
}
