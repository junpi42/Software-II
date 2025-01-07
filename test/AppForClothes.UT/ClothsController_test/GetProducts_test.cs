using AppForClothes.API.Controllers.Products;
using AppForClothes.API.Models;
using AppForClothes.Shared.ProductDTOs;
using AppForClothes.UT;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Drawing;
using Xunit;

namespace AppForClothes.UT.ClothsController_test
{
    public class GetProducts_test : AppForClothes4SqliteUT
    {
        public GetProducts_test()
        {
            // Create test categories with required arguments
            var categories = new List<TypeofClothes>() {
            new TypeofClothes(1, "Camisetas", new List<Product>()), // Category "Clothing" with no initial products
            new TypeofClothes(2, "Pantalones", new List<Product>()), // Category "Accessories" with no initial products
            new TypeofClothes(3 , "Accesorios", new List<Product>()),
        };

            var products = new List<Product>() {
            new Product("T-Shirt", "Male", "M", 10, 15.99m, 19.99m, categories[0], null, null, null),
            new Product("Jeans", "Female", "L", 5, 25.99m, 39.99m, categories[1], null, null, null),
            new Product("Hat", "Unisex", "OneSize", 0, 5.99m, 9.99m, categories[2], null, null, null),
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

            ApplicationUser user = new ApplicationUser("1", "Juan", "Picazo", "junpi42");


            var order = new Order("Junpi42", "Juan Picazo", user, "Afueras Mediodia 4", DateTime.Today, new List<OrderItem>(), AppForClothes.Shared.PaymentMethodTypes.CreditCard);

            var orderItem = new OrderItem(products[products.Count - 1], 10, order);
            order.OrderItems.Add(orderItem);



            _context.Add(user);
            _context.AddRange(categories);
            _context.AddRange(products);
            _context.Add(order); //
            _context.SaveChanges();

        }

        public static IEnumerable<object[]> TestCasesFor_GetProductsForPurchase()
        {
            var productDTOs = new List<ProductForPurchaseDTO>()
    {
        new ProductForPurchaseDTO(1, "T-Shirt", "Camisetas", "Male", 15.99m, 10),
        new ProductForPurchaseDTO(2, "Jeans", "Pantalones", "Female", 25.99m, 5),
        new ProductForPurchaseDTO(3, "Hat", "Accesorios", "Unisex", 5.99m, 0) // Agrega este producto
    };

            var productDTOsTC1 = new List<ProductForPurchaseDTO>()
    {
        new ProductForPurchaseDTO(1, "T-Shirt", "Camisetas", "Male", 15.99m, 10),
        new ProductForPurchaseDTO(2, "Jeans", "Pantalones", "Female", 25.99m, 5)
    };

            var productDTOsTC2 = new List<ProductForPurchaseDTO>() { productDTOs[1] };
            var productDTOsTC3 = new List<ProductForPurchaseDTO>() { productDTOs[1] };

            var allTests = new List<object[]>
    {
        new object[] { null, null, productDTOsTC1 },
        new object[] { "Female", null, productDTOsTC2 },
        new object[] { null, "Pantalones", productDTOsTC3 },
    };

            return allTests;
        }


        [Theory]
        [MemberData(nameof(TestCasesFor_GetProductsForPurchase))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetProductForPurchase_test(string? genre, string? type,
            IList<ProductForPurchaseDTO> expectedClothes)
        {
            // Arrange: Crear el mock del logger y el controlador
            var mockLogger = new Mock<ILogger<ProductsController>>();
            var controller = new ProductsController(_context, mockLogger.Object);

            // Act: Llamar al método con los parámetros dados
            var result = await controller.GetProductsForPurchase(genre, type);

            // Assert: Verificar el tipo de respuesta y obtener la lista
            var okResult = Assert.IsType<OkObjectResult>(result);
            var productDTOsActual = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

            // Verificar que las listas esperada y actual sean iguales
            Assert.Equal(expectedClothes.OrderBy(p => p.Id), productDTOsActual.OrderBy(p => p.Id));
        }



        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetProductsForPurchase_NoFilters_ReturnsAllAvailableProducts()
        {
            // Arrange: Crear el mock del logger
            var mockLogger = new Mock<ILogger<ProductsController>>();
            var controller = new ProductsController(_context, mockLogger.Object);

            // Act: Llamar al método sin filtros
            var result = await controller.GetProductsForPurchase(null, null);

            // Assert: Verificar que el resultado es del tipo esperado
            var okResult = Assert.IsType<OkObjectResult>(result);
            var productDTOsActual = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

            // Verifica que todos los productos tienen cantidad > 0
            Assert.All(productDTOsActual, p => Assert.True(p.QuantityForPurchase > 0));

            // Verifica que el número de productos coincide con lo esperado
            Assert.Equal(2, productDTOsActual.Count);

            // Verifica que no se registraron advertencias
            mockLogger.VerifyNoOtherCalls();
        }


        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetProductsForPurchase_FilterByGenre()
        {

            var mockLogger = new Mock<ILogger<ProductsController>>();
            var controller = new ProductsController(_context, mockLogger.Object);


            var result = await controller.GetProductsForPurchase("Male", null);


            var okResult = Assert.IsType<OkObjectResult>(result);
            var productDTOsActual = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);


            Assert.All(productDTOsActual, p => Assert.Equal("Male", p.Gender));


            mockLogger.VerifyNoOtherCalls();
        }


        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetProductsForPurchase_FilterByType()
        {
            // Arrange: Crear el mock del logger
            var mockLogger = new Mock<ILogger<ProductsController>>();
            var controller = new ProductsController(_context, mockLogger.Object);

            // Act: Llamar al método con un filtro por tipo "Pantalones"
            var result = await controller.GetProductsForPurchase(null, "Pantalones");

            // Assert: Verificar el resultado
            var okResult = Assert.IsType<OkObjectResult>(result);
            var productDTOsActual = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

            // Verificar que todos los productos tienen el tipo "Pantalones"
            Assert.All(productDTOsActual, p => Assert.Equal("Pantalones", p.CategoryName));
        }



        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetProductsForPurchase_NoMatches_ReturnsEmptyList()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductsController>>();
            var controller = new ProductsController(_context, mockLogger.Object);

            // Act
            var result = await controller.GetProductsForPurchase("NonexistentGenre", "NonexistentType");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var productDTOsActual = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

            // Verifica que la lista está vacía
            Assert.Empty(productDTOsActual);

            // Verifica que se registró un mensaje de advertencia
            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("No products found")),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }


    }
}
