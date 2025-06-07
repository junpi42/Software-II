using AppForClothes.API.Controllers.Products;
using AppForClothes.API.Models;
using AppForClothes.Shared.ProductDTOs;
using AppForClothes.UT;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

            var brands = new List<Brand>
            {
                new Brand { Id = 1, Name = "Nike" },
                new Brand { Id = 2, Name = "Adidas" },
                new Brand { Id = 3, Name = "Puma" }
            };

            var suppliers = new List<Supplier>
            {
                new Supplier { Id = 1, Name = "Puma", Email = "puma@sport.com", TelephoneNumber = "111222333" }
            };

            var products = new List<Product>
            {
                new Product("T-Shirt", "Male", "M", 10, 15.99m, 19.99m, categories[0], null, new List<ProductSupplied>(), null)
                {
                    Brand = brands[0]
                },
                new Product("Jeans", "Female", "L", 5, 25.99m, 39.99m, categories[1], null, new List<ProductSupplied>(), null)
                {
                    Brand = brands[1]
                },
                new Product("Hat", "Unisex", "OneSize", 0, 5.99m, 9.99m, categories[2], null, new List<ProductSupplied>(), null)
                {
                    Brand = brands[2]
                }
            };

            var productSupplied = new List<ProductSupplied>
            {
                new ProductSupplied
                {
                    Product = products[2], // Hat
                    Supplier = suppliers[0],
                    BuyPrice = 5.99
                }
            };
            products[2].ProductsSupplied.Add(productSupplied[0]);

            _context.AddRange(categories);
            _context.AddRange(brands);
            _context.AddRange(suppliers);
            _context.AddRange(products);
            _context.AddRange(productSupplied);
            _context.SaveChanges();
        }

        public static IEnumerable<object[]> TestCasesFor_GetProductsForPurchase()
        {
            var expectedAll = new List<ProductForPurchaseDTO>
            {
                new ProductForPurchaseDTO(1, "T-Shirt", "Camisetas", "Male", 15.99m, 10),
                new ProductForPurchaseDTO(2, "Jeans", "Pantalones", "Female", 25.99m, 5)
            };

            var expectFemale = new List<ProductForPurchaseDTO>
            {
                new ProductForPurchaseDTO(2, "Jeans", "Pantalones", "Female", 25.99m, 5)
            };

            var expectPantalones = expectFemale;

            var expectNone = new List<ProductForPurchaseDTO>();

            return new List<object[]>
            {
                new object[] { null, null, expectedAll },
                new object[] { "Female", null, expectFemale },
                new object[] { null, "Pantalones", expectPantalones},
                new object[] { "X", "Y", expectNone }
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
            var mockLogger = new Mock<ILogger<ProductsController>>();
            var controller = new ProductsController(_context, mockLogger.Object);

            var result = await controller.GetProductsForPurchase(genre, type);

            var ok = Assert.IsType<OkObjectResult>(result);
            var actual = Assert.IsType<List<ProductForPurchaseDTO>>(ok.Value);

            Assert.Equal(
                expected.OrderBy(p => p.Id),
                actual.OrderBy(p => p.Id));

            if (!expected.Any())
            {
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

        public static IEnumerable<object[]> TestCasesFor_GetProductsForRestock()
        {
            var onlyHat = new List<ProductForRestockDTO>
            {
                new ProductForRestockDTO
                {
                    Id = 3,
                    Name = "Hat",
                    Brand = "Puma",
                    QuantityAvailable = 0,
                    Price = 5.99m
                }
            };

            return new List<object[]>
            {
                new object[] { null, 5, onlyHat },
                new object[] { "Puma", 5, onlyHat },
                new object[] { "NoExiste", 5, new List<ProductForRestockDTO>() }
            };
        }

        [Theory(DisplayName = "UC2_BF_AF0_AF1 – GetProductsForRestock flujo base y alternativos")]
        [Trait("UseCase", "UC2_BF_AF0_AF1")]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_GetProductsForRestock))]
        public async Task UC2_BF_AF0_AF1_GetProductsForRestock_Test(
            string? supplier,
            int? quantityLimit,
            IList<ProductForRestockDTO> expected)
        {
            var mockLogger = new Mock<ILogger<ProductsController>>();
            var controller = new ProductsController(_context, mockLogger.Object);

            var result = await controller.GetProductsForRestock(supplier, quantityLimit);

            if (expected.Any())
            {
                var ok = Assert.IsType<OkObjectResult>(result);
                var actual = Assert.IsType<List<ProductForRestockDTO>>(ok.Value);
                Assert.Equal(
                    expected.OrderBy(p => p.Id),
                    actual.OrderBy(p => p.Id));
            }
            else
            {
                var notFound = Assert.IsType<NotFoundObjectResult>(result);
                mockLogger.Verify(
                    x => x.Log(
                        LogLevel.Information,
                        It.IsAny<EventId>(),
                        It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("No low-stock products")),
                        It.IsAny<Exception>(),
                        It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                    Times.Once);
            }
        }
    }
}
