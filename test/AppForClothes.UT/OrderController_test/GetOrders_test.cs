using AppForClothes.API.Models;
using AppForClothes.API.Data;
using AppForClothes.Shared.OrderDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using AppForClothes.API.Controllers.Orders;

namespace AppForClothes.UT.OrderController_test
{
    public class GetOrders_test : AppForClothes4SqliteUT
    {
        public GetOrders_test()
        {
            var categories = new List<TypeofClothes>
            {
                new TypeofClothes(1, "Camisetas", new List<Product>()),
                new TypeofClothes(2, "Pantalones", new List<Product>()),
                new TypeofClothes(3, "Accesorios", new List<Product>()),
            };

            var products = new List<Product>
            {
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

            products[0].Brand = brands[0];
            products[1].Brand = brands[1];
            products[2].Brand = brands[2];

            var user = new ApplicationUser("1", "Juan", "Picazo", "junpi42");
            var order = new Order(
                "Junpi42",
                "Juan Picazo",
                user,
                "Afueras Mediodia 4",
                DateTime.Today,
                new List<OrderItem>(),
                AppForClothes.Shared.PaymentMethodTypes.CreditCard
            );
            var orderItem = new OrderItem(products.Last(), 10, order);
            order.OrderItems.Add(orderItem);

            _context.Add(user);
            _context.AddRange(categories);
            _context.AddRange(products);
            _context.Add(order);
            _context.SaveChanges();
        }

        public static IEnumerable<object[]> GetPurchaseTestCases
        {
            get
            {
                // AF1: ID no encontrado
                yield return new object[] { 0, typeof(NotFoundResult) };
                yield return new object[] { 999, typeof(NotFoundResult) };
                // BF: ID válido devuelve resultado
                yield return new object[] { 1, typeof(OkObjectResult) };
            }
        }

        [Theory(DisplayName = "UC1_AF1_BF ")]
        [Trait("UseCase", "UC1_AF1_BF")]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(GetPurchaseTestCases))]
        public async Task UC1_AF1_BF_GetPurchase_Test(int id, Type expectedResponseType)
        {
            // Arrange
            var controller = CreateController();

            // Act
            var result = await controller.GetPurchase("Junpi42", id);

            // Assert
            Assert.IsType(expectedResponseType, result);

            if (id == 1 && result is OkObjectResult okResult)
            {
                var purchaseDTOs = Assert.IsType<List<OrderDetailDTO>>(okResult.Value);
                Assert.Single(purchaseDTOs);
            }
        }

        [Fact(DisplayName = "UC1_BF ")]
        [Trait("UseCase", "UC1_BF")]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task UC1_BF_GetPurchase_NoIdProvided()
        {
            // Arrange
            var controller = CreateController();

            // Act
            var result = await controller.GetPurchase("Junpi42");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var orders = Assert.IsAssignableFrom<IEnumerable<OrderDetailDTO>>(okResult.Value);
            Assert.NotEmpty(orders);
        }

        private OrdersController CreateController()
        {
            var mockLogger = new Mock<ILogger<OrdersController>>();
            return new OrdersController(_context, mockLogger.Object);
        }
    }
}
