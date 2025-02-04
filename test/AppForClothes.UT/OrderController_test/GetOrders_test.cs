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
            // Inicialización de categorías
            var categories = new List<TypeofClothes>
            {
                new TypeofClothes(1, "Camisetas", new List<Product>()),
                new TypeofClothes(2, "Pantalones", new List<Product>()),
                new TypeofClothes(3, "Accesorios", new List<Product>()),
            };

            // Inicialización de productos
            var products = new List<Product>
            {
                new Product("T-Shirt", "Male", "M", 10, 15.99m, 19.99m, categories[0], null, null, null),
                new Product("Jeans", "Female", "L", 5, 25.99m, 39.99m, categories[1], null, null, null),
                new Product("Hat", "Unisex", "OneSize", 0, 5.99m, 9.99m, categories[2], null, null, null),
            };

            // Inicialización de marcas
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

            // Inicialización de usuario y orden
            var user = new ApplicationUser("1", "Juan", "Picazo", "junpi42");
            var order = new Order("Junpi42", "Juan Picazo", user, "Afueras Mediodia 4", DateTime.Today, new List<OrderItem>(), AppForClothes.Shared.PaymentMethodTypes.CreditCard);
            var orderItem = new OrderItem(products.Last(), 10, order);
            order.OrderItems.Add(orderItem);

            // Agregar entidades al contexto
            _context.Add(user);
            _context.AddRange(categories);
            _context.AddRange(products);
            _context.Add(order);
            _context.SaveChanges();
        }

        
        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [InlineData(0, typeof(NotFoundResult))]
        [InlineData(999, typeof(NotFoundResult))]
        [InlineData(1, typeof(OkObjectResult))]
        public async Task GetPurchase_VariousCases_Test(int id, Type expectedResponseType)
        {
            // Arrange
            var controller = CreateController();

            // Act
            var result = await controller.GetPurchase(username: null, id);

            // Assert
            Assert.IsType(expectedResponseType, result);

            if (result is OkObjectResult okResult && id == 1)
            {
                var purchaseDTO = Assert.IsType<OrderDetailDTO>(okResult.Value);
                Assert.Single(purchaseDTO.OrderItems);
            }
        }

     
        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetPurchase_NoIdProvided_ReturnsAllOrders_Test()
        {
            
            var controller = CreateController();

            
            var result = await controller.GetPurchase(null);

           
            var okResult = Assert.IsType<OkObjectResult>(result);
            var orders = Assert.IsAssignableFrom<IEnumerable<OrderDetailDTO>>(okResult.Value);

            Assert.NotEmpty(orders);
        }

        
        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetPurchase_WhenNoOrdersExist_ReturnsNotfound()
        {
            
            var mockLogger = new Mock<ILogger<OrdersController>>();
            var controller = new OrdersController(_context, mockLogger.Object);

           
            var allOrders = _context.Orders.ToList();
            _context.Orders.RemoveRange(allOrders);
            _context.SaveChanges();

           
            var result = await controller.GetPurchase(null);

           
            var notFoundResult = Assert.IsType<NotFoundResult>(result);

            
            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString() == "Error: No orders found"),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()
                ),
                Times.Once
            );
        }

        private OrdersController CreateController()
        {
            var mockLogger = new Mock<ILogger<OrdersController>>();
            return new OrdersController(_context, mockLogger.Object);
        }
    }
}