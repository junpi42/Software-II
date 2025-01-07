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
            // Configuración inicial de datos
            InitializeTestData();
        }

        private void InitializeTestData()
        {
            // Crear categorías de prueba
            var categories = new List<TypeofClothes>
            {
                new TypeofClothes(1, "Camisetas", new List<Product>()),
                new TypeofClothes(2, "Pantalones", new List<Product>()),
                new TypeofClothes(3, "Accesorios", new List<Product>()),
            };

            // Crear productos de prueba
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

            // Asignar marcas a los productos
            products[0].Brand = brands[0];
            products[1].Brand = brands[1];
            products[2].Brand = brands[2];

            // Crear usuario y pedido
            var user = new ApplicationUser("1", "Juan", "Picazo", "junpi42");
            var order = new Order("Junpi42", "Juan Picazo", user, "Afueras Mediodia 4", DateTime.Today, new List<OrderItem>(), AppForClothes.Shared.PaymentMethodTypes.CreditCard);
            var orderItem = new OrderItem(products.Last(), 10, order);
            order.OrderItems.Add(orderItem);

            // Guardar en el contexto
            _context.Add(user);
            _context.AddRange(categories);
            _context.AddRange(products);
            _context.Add(order);
            _context.SaveChanges();
        }

        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [InlineData(0, typeof(NotFoundResult))] // Caso: ID inválido
        [InlineData(999, typeof(NotFoundResult))] // Caso: Orden no existe
        [InlineData(1, typeof(OkObjectResult))] // Caso: Orden existe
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
                Assert.Single(purchaseDTO.OrderItems); // Valida un solo OrderItem
            }
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetPurchase_NoIdProvided_ReturnsAllOrders_Test()
        {
            // Arrange
            var controller = CreateController();

            // Act
            var result = await controller.GetPurchase(null);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var orders = Assert.IsAssignableFrom<IEnumerable<OrderDetailDTO>>(okResult.Value);

            // Puedes añadir más asertos, por ejemplo validar que se devuelven pedidos
            Assert.NotEmpty(orders);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetPurchase_OrderWithoutOrderItems_ReturnsValidDTO()
        {
            // Arrange
            var controller = CreateController();

            // Crear un pedido vacío (sin OrderItems)
            var emptyOrder = new Order("EmptyUser", "Empty Name", null, "Empty Address", DateTime.Today, new List<OrderItem>(), AppForClothes.Shared.PaymentMethodTypes.Cash);
            _context.Add(emptyOrder);
            _context.SaveChanges();

            // Act
            var result = await controller.GetPurchase(username: null, emptyOrder.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var purchaseDTO = Assert.IsType<OrderDetailDTO>(okResult.Value);

            // Verifica que la lista de OrderItems esté vacía
            Assert.Empty(purchaseDTO.OrderItems);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetPurchase_OrderWithMultipleOrderItems_ReturnsValidDTO()
        {
            // Arrange
            var controller = CreateController();

            // Crear un pedido con múltiples OrderItems
            var order = new Order("MultiUser", "Multi Name", null, "Multi Address", DateTime.Today, new List<OrderItem>(), AppForClothes.Shared.PaymentMethodTypes.Cash);
            var orderItem1 = new OrderItem(_context.Products.First(), 2, order);
            var orderItem2 = new OrderItem(_context.Products.Skip(1).First(), 3, order);
            order.OrderItems.Add(orderItem1);
            order.OrderItems.Add(orderItem2);

            _context.Add(order);
            _context.SaveChanges();

            // Act
            var result = await controller.GetPurchase(username: null, order.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var purchaseDTO = Assert.IsType<OrderDetailDTO>(okResult.Value);

            // Verifica que la lista de OrderItems tenga dos elementos
            Assert.Equal(2, purchaseDTO.OrderItems.Count);
        }

       

        // Método auxiliar para crear el controlador
        private OrdersController CreateController()
        {
            var mockLogger = new Mock<ILogger<OrdersController>>();
            return new OrdersController(_context, mockLogger.Object);
        }
    }
}
