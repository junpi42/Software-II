
using AppForClothes.API.Controllers;
using AppForClothes.API.Models;
using AppForClothes.Shared.OrderDTOs;
using AppForClothes.Shared.ProductDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace AppForClothes.UT.OrderController_test
{
    public class PostPurchases_test: AppForClothes4SqliteUT
    {

        public PostPurchases_test()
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


        public static IEnumerable<object[]> TestCasesFor_CreateOrder()
        {
            // Caso 1: Pedido sin productos
            var purchaseNoOrderItem = new OrderForCreateDTO
            {
                DeliveryAddress = "Avda. España s/n, Albacete",
                OrderItems = new List<OrderItemDTO>(), // Sin productos
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };

            // Caso 2: Producto no existente
            var purchaseProductNoExist = new OrderForCreateDTO
            {
                DeliveryAddress = "Avda. España s/n, Albacete",
                OrderItems = new List<OrderItemDTO>(), // Producto que no existe
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };
            purchaseProductNoExist.OrderItems.Add(new OrderItemDTO(0, "Nonexistent Product", 10m, "Drama", 10));

            // Caso 3: Cantidad demasiado alta
            var purchaseQuantityTooHigh = new OrderForCreateDTO
            {
                DeliveryAddress = "Avda. España s/n, Albacete",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };
            purchaseQuantityTooHigh.OrderItems.Add(new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 10000)); // Más de lo disponible

            // Caso 4: Usuario no existente
            var purchaseUserDoesNotExist = new OrderForCreateDTO
            {
                DeliveryAddress = "Avda. España s/n, Albacete",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "hola111", // Usuario inexistente
                CustomerFullName = "Eugenio"
            };
            purchaseUserDoesNotExist.OrderItems.Add(new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 1));


            var purchaseQuantityZero = new OrderForCreateDTO
            {
                DeliveryAddress = "Avda. España s/n, Albacete",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };
            purchaseQuantityZero.OrderItems.Add(new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 0)); // Cantidad igual a 0

            // Caso: Cantidad menor a 0
            var purchaseQuantityNegative = new OrderForCreateDTO
            {
                DeliveryAddress = "Avda. España s/n, Albacete",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };
            purchaseQuantityNegative.OrderItems.Add(new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", -5)); // Cantidad negativa


            var allTests = new List<object[]>
            {
                // Cada caso incluye el objeto de entrada y el error esperado
                new object[] { purchaseNoOrderItem, "Error! You must include at least one product in the order." },
                new object[] { purchaseProductNoExist, $"Error!  {purchaseProductNoExist.OrderItems[0].Name} with ID {purchaseProductNoExist.OrderItems[0].ProductID} does not exist in the database." },
                new object[] { purchaseQuantityTooHigh, $"Error! Product T-Shirt only has 10 units available, but {purchaseQuantityTooHigh.OrderItems[0].Quantity} were selected." },
                new object[] { purchaseUserDoesNotExist, "Error! User does not exist." }, // Ajustado a la lógica actual
                new object[] { purchaseQuantityZero, "Error! Product T-Shirt must have a quantity greater than 0." },
                new object[] { purchaseQuantityNegative, "Error! Product T-Shirt must have a quantity greater than 0." },
            };


            return allTests;
        }




        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_CreateOrder))]
        public async Task CreateOrder_Error_Test(OrderForCreateDTO orderForCreate, string errorExpected)
        {
            // Arrange
            var mockLogger = new Mock<ILogger<OrdersController>>();
            ILogger<OrdersController> logger = mockLogger.Object;

            var controller = new OrdersController(_context, logger);

            // Act
            var result = await controller.CreateOrder(orderForCreate);

            // Assert
            // Verificamos que el tipo de respuesta sea BadRequest y obtenemos el error devuelto
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Comparamos el mensaje de error esperado con el real
            Assert.Equal(errorExpected, problemDetails.Errors.First().Value[0]);
        }

        [Fact]
        public async Task CreateOrder_NoProducts_ReturnsBadRequest()
        {
            // Arrange
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);
            var order = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };

            // Act
            var result = await controller.CreateOrder(order);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.Contains("You must include at least one product", problemDetails.Errors.First().Value[0]);
        }


        [Fact]
        public async Task CreateOrder_UserDoesNotExist_ReturnsBadRequest()
        {
            // Arrange
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);
            var order = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>
        {
            new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 1)
        },
                UserName = "nonexistentuser",
                CustomerFullName = "Nonexistent User"
            };

            // Act
            var result = await controller.CreateOrder(order);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.Contains("User does not exist", problemDetails.Errors.First().Value[0]);
        }

        [Fact]
        public async Task CreateOrder_ProductDoesNotExist_ReturnsBadRequest()
        {
            // Arrange
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);
            var order = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>
        {
            new OrderItemDTO(999, "Nonexistent Product", 10m, "Category", 1)
        },
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };

            // Act
            var result = await controller.CreateOrder(order);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.Contains("does not exist in the database", problemDetails.Errors.First().Value[0]);
        }







        [Fact]
        public async Task CreateOrder_InvalidQuantity_ReturnsBadRequest()
        {
            // Arrange
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);
            var order = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>
        {
            new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 0)
        },
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };

            // Act
            var result = await controller.CreateOrder(order);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.Contains("must have a quantity greater than 0", problemDetails.Errors.First().Value[0]);
        }













        [Fact]
        public async Task CreateOrder_QuantityTooHigh_ReturnsBadRequest()
        {
            // Arrange
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);
            var order = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>
        {
            new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 1000)
        },
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };

            // Act
            var result = await controller.CreateOrder(order);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.Contains("only has", problemDetails.Errors.First().Value[0]);
        }








       



    }









}


        

