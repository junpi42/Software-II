using AppForClothes.API.Controllers;
using AppForClothes.API.Models;
using AppForClothes.Shared.OrderDTOs;
using Humanizer.Localisation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace AppForClothes.UT.OrderController_test
{
    public class GetOrders_test : AppForClothes4SqliteUT
    {

        public GetOrders_test()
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


            ApplicationUser user = new ApplicationUser("1", "Juan", "Picazo", "junpi42");


            var order = new Order("Junpi42", "Juan Picazo", user, "Afueras Mediodia 4", DateTime.Today, new List<OrderItem>(), PaymentMethodTypes.CreditCard);

            var orderItem = new OrderItem(products[products.Count - 1], 10, order);
            order.OrderItems.Add(orderItem);



            _context.Add(user);
            _context.AddRange(categories);
            _context.AddRange(products);
            _context.Add(order); //
            _context.SaveChanges();
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetPurchase_NotFound_test()
        {
            // Arrange
            var mock = new Mock<ILogger<OrdersController>>();
            ILogger<OrdersController> logger = mock.Object;

            var controller = new OrdersController(_context, logger);

            // Act
            var result = await controller.GetPurchase(0);

            //Assert
            //we check that the response type is OK and obtain the list of movies
            Assert.IsType<NotFoundResult>(result);

        }



        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetPurchase_Found_test()
        {
            // Arrange
            var mock = new Mock<ILogger<OrdersController>>();
            ILogger<OrdersController> logger = mock.Object;
            var controller = new OrdersController(_context, logger);

            // Crea el DTO esperado en función de los datos de prueba
            var expectedPurchase = new OrderDetailDTO(
                id: 1,
                deliveryAddress: "Afueras Mediodia 4",
                orderItems: new List<OrderItemDTO>(),
                userName: "Junpi42",
                customerFullName: "Juan Picazo",
                orderDate: DateTime.Today
            );

            // El pedido creado en el constructor tiene un OrderItem con el producto Hat (el último de la lista)
            // El producto Hat tiene un PurchasePrice de 5.99m y categoría "Accesorios".
            // Cantidad del orderItem: 10
            expectedPurchase.OrderItems.Add(new OrderItemDTO(3, "Hat", 5.99m, "Accesorios", 10));

            // Act
            var result = await controller.GetPurchase(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var purchaseDTOActual = Assert.IsType<OrderDetailDTO>(okResult.Value);

            Assert.Equal(expectedPurchase, purchaseDTOActual);
        }




    }
}