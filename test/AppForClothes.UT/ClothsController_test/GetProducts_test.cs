using AppForClothes.API.Controllers.Products;
using AppForClothes.API.Models;
using AppForClothes.Shared.ProductDTOs;
using AppForClothes.UT;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AppForClothes.UT.ClothsController_test
{
    public class GetProducts_test : AppForClothes4SqliteUT
    {
        public GetProducts_test()
        {
            // Data seed
            var categories = new List<TypeofClothes>
            {
                new TypeofClothes(1, "Camisetas", new List<Product>()),
                new TypeofClothes(2, "Pantalones", new List<Product>()),
                new TypeofClothes(3, "Accesorios", new List<Product>())
            };

            var products = new List<Product>
            {
                new Product("T-Shirt", "Male", "M", 10, 15.99m, 19.99m, categories[0], null, null, null),
                new Product("Jeans", "Female", "L", 5, 25.99m, 39.99m, categories[1], null, null, null),
                new Product("Hat", "Unisex", "OneSize", 0, 5.99m, 9.99m, categories[2], null, null, null)
            };

            var brands = new List<Brand>
            {
                new Brand { Id = 1, Name = "Nike" },
                new Brand { Id = 2, Name = "Adidas" },
                new Brand { Id = 3, Name = "Puma" }
            };

            // Assign brands
            products[0].Brand = brands[0];
            products[1].Brand = brands[1];
            products[2].Brand = brands[2];

            _context.AddRange(categories);
            _context.AddRange(products);
            _context.SaveChanges();
        }

        public static IEnumerable<object[]> TestCasesFor_GetProductsForPurchase()
        {
            // Basic Flow: no filters
            var expectedAll = new List<ProductForPurchaseDTO>
            {
                new ProductForPurchaseDTO(1, "T-Shirt", "Camisetas", "Male", 15.99m, 10),
                new ProductForPurchaseDTO(2, "Jeans", "Pantalones", "Female", 25.99m, 5)
            };
            // AF0: filter by genre
            var expectFemale = new List<ProductForPurchaseDTO>
            {
                new ProductForPurchaseDTO(2, "Jeans", "Pantalones", "Female", 25.99m, 5)
            };
            // AF0: filter by type
            var expectPantalones = expectFemale;
            // AF1: no products matching
            var expectNone = new List<ProductForPurchaseDTO>();

            return new List<object[]>
            {
                new object[] { null,      null,           expectedAll },          // UC1_BF
                new object[] { "Female", null,           expectFemale },         // UC1_AF0
                new object[] { null,      "Pantalones",  expectPantalones},      // UC1_AF0
                new object[] { "X",      "Y",           expectNone }           // UC1_AF1
            };
        }

        [Theory(DisplayName = "UC1_BF_AF0_AF1 – GetProductsForPurchase filtros y flujo básico")]
        [Trait("UseCase", "UC1_BF_AF0_AF1")]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_GetProductsForPurchase))]
        public async Task UC1_BF_AF0_AF1_GetProductsForPurchase_Test(
            string? genre,
            string? type,
            IList<ProductForPurchaseDTO> expected)
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductsController>>();
            var controller = new ProductsController(_context, mockLogger.Object);

            // Act
            var result = await controller.GetProductsForPurchase(genre, type);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var actual = Assert.IsType<List<ProductForPurchaseDTO>>(ok.Value);

            Assert.Equal(
                expected.OrderBy(p => p.Id),
                actual.OrderBy(p => p.Id));

            if (!expected.Any())
            {
                // Verificar que el logger recibió un warning
                mockLogger.Verify(
                    x => x.Log(
                        LogLevel.Warning,
                        It.IsAny<EventId>(),
                        It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("No products found matching the given filters.")),
                        It.IsAny<Exception>(),
                        It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                    Times.Once);
            }
        }
    }
}
