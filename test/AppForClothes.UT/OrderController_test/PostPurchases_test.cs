using AppForClothes.API.Models;
using AppForClothes.Shared.OrderDTOs;
using AppForClothes.Shared.ProductDTOs;
using AppForClothes.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using AppForClothes.API.Controllers.Orders;

namespace AppForClothes.UT.OrderController_test
{
    public class PostPurchases_test : AppForClothes4SqliteUT
    {

        public PostPurchases_test()
        {
            // Create test categories with required arguments
            var categories = new List<TypeofClothes>() {
                new TypeofClothes(1, "Camisetas", new List<Product>()),
                new TypeofClothes(2, "Pantalones", new List<Product>()),
                new TypeofClothes(3, "Accesorios", new List<Product>()),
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

            var order = new Order(
                "Junpi42",
                "Juan Picazo",
                user,
                "Afueras Mediodia 4",
                DateTime.Today,
                new List<OrderItem>(),
                PaymentMethodTypes.CreditCard
            );

            var orderItem = new OrderItem(products[products.Count - 1], 10, order);
            order.OrderItems.Add(orderItem);

            _context.Add(user);
            _context.AddRange(categories);
            _context.AddRange(products);
            _context.Add(order);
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

            // Caso 2: Producto no existente (con ID=0 y nombre "Nonexistent Product")
            var purchaseProductNoExist = new OrderForCreateDTO
            {
                DeliveryAddress = "Avda. España s/n, Albacete",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };
            // Aquí deliberadamente usamos ID=0 para forzar "producto no existe"
            purchaseProductNoExist.OrderItems.Add(
                new OrderItemDTO(0, "Nonexistent Product", 10m, "Drama", 10, "")
            );

            // Caso 3: Cantidad demasiado alta (T-Shirt existe con ID=1)
            var purchaseQuantityTooHigh = new OrderForCreateDTO
            {
                DeliveryAddress = "Avda. España s/n, Albacete",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };
            // NOTA: ID=1 para que sí encuentre la camiseta en la DB
            purchaseQuantityTooHigh.OrderItems.Add(
                new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 10000, "")
            );

            // Caso 4: Usuario no existente (usa ID=1 para que el producto se encuentre)
            var purchaseUserDoesNotExist = new OrderForCreateDTO
            {
                DeliveryAddress = "Avda. España s/n, Albacete",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "hola111", // Usuario inexistente
                CustomerFullName = "Eugenio"
            };
            purchaseUserDoesNotExist.OrderItems.Add(
                new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 1, "")
            );

            // Caso 5: Cantidad igual a 0
            var purchaseQuantityZero = new OrderForCreateDTO
            {
                DeliveryAddress = "Avda. España s/n, Albacete",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };
            purchaseQuantityZero.OrderItems.Add(
                new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 0, "")
            );

            // Caso 6: Cantidad menor a 0
            var purchaseQuantityNegative = new OrderForCreateDTO
            {
                DeliveryAddress = "Avda. España s/n, Albacete",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };
            purchaseQuantityNegative.OrderItems.Add(
                new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", -5, "")
            );

            var allTests = new List<object[]>
            {
                // Cada caso incluye el objeto de entrada y el error esperado
                new object[]
                {
                    purchaseNoOrderItem,
                    "Error! You must include at least one product in the order."
                },
                new object[]
                {
                    purchaseProductNoExist,
                    $"Error! {purchaseProductNoExist.OrderItems[0].Name} with ID {purchaseProductNoExist.OrderItems[0].ProductID} does not exist in the database."
                },
                new object[]
                {
                    purchaseQuantityTooHigh,
                    $"Error! Product T-Shirt only has 10 units available, but {purchaseQuantityTooHigh.OrderItems[0].Quantity} were selected."
                },
                new object[]
                {
                    purchaseUserDoesNotExist,
                    "Error! User does not exist."
                },
                new object[]
                {
                    purchaseQuantityZero,
                    "Error! Product T-Shirt must have a quantity greater than 0."
                },
                new object[]
                {
                    purchaseQuantityNegative,
                    "Error! Product T-Shirt must have a quantity greater than 0."
                },
            };

            return allTests;
        }


        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_CreateOrder))]
        public async Task CreateOrder_Error_Test(OrderForCreateDTO orderForCreate, string errorExpected)
        {
            var mockLogger = new Mock<ILogger<OrdersController>>();
            ILogger<OrdersController> logger = mockLogger.Object;

            var controller = new OrdersController(_context, logger);

            var result = await controller.CreateOrder(orderForCreate);

            // Verificamos que sea BadRequest
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Comparamos el error esperado con el obtenido
            Assert.Equal(errorExpected, problemDetails.Errors.First().Value[1]);
        }

        [Fact]
        public async Task CreateOrder_NoProductsInOrder_ReturnsBadRequest()
        {
            // Arrange
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            // Pedido sin productos
            var orderWithoutProducts = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>(), // Sin productos
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };

            // Act
            var result = await controller.CreateOrder(orderWithoutProducts);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.Contains("Error! You must include at least one product in the order.",
                            problemDetails.Errors["OrderItems"]);
        }

        [Fact]
        public async Task CreateOrder_InvalidProductQuantities_ReturnsBadRequest()
        {
            // Arrange
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            // Pedido con varios productos, algunos con cantidades inválidas
            var orderWithInvalidQuantities = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>
                {
                    new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 0, ""),  // Cantidad 0
                    new OrderItemDTO(2, "Jeans", 25.99m, "Pantalones", -3, ""), // Cantidad negativa
                    new OrderItemDTO(3, "Hat", 5.99m, "Accesorios", 1, "")      // Cantidad válida
                },
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };

            // Act
            var result = await controller.CreateOrder(orderWithInvalidQuantities);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            Assert.Contains("Error! Product T-Shirt must have a quantity greater than 0.",
                            problemDetails.Errors["OrderItems"]);
            Assert.Contains("Error! Product Jeans must have a quantity greater than 0.",
                            problemDetails.Errors["OrderItems"]);
        }

        [Fact]
        public async Task CreateOrder_ProductValidation_ReturnsBadRequest()
        {
            // Arrange
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            // Pedido con un producto inexistente y otro con cantidad mayor al stock
            var orderWithInvalidProducts = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>
                {
                    new OrderItemDTO(999, "Nonexistent Product", 10m, "Category", 5, ""),  // No existe
                    new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 20, "")           // Stock excedido
                },
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };

            // Act
            var result = await controller.CreateOrder(orderWithInvalidProducts);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Opcional: imprimir errores para depurar
            foreach (var error in problemDetails.Errors)
            {
                Console.WriteLine($"Key: {error.Key}, Errors: {string.Join(", ", error.Value)}");
            }

            Assert.Contains("Error! Nonexistent Product with ID 999 does not exist in the database.",
                            problemDetails.Errors["OrderItems"]);
            Assert.Contains("Error! Product T-Shirt only has 10 units available, but 20 were selected.",
                            problemDetails.Errors["OrderItems"]);
        }

        [Fact]
        public async Task CreateOrder_UserDoesNotExist_ReturnsBadRequest()
        {
            // Arrange
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            // Pedido con un usuario que no existe
            var orderWithNonexistentUser = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>
                {
                    new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 1, "") // Producto válido
                },
                UserName = "nonexistent_user", // Usuario inexistente
                CustomerFullName = "Nonexistent User"
            };

            // Act
            var result = await controller.CreateOrder(orderWithNonexistentUser);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            Assert.Contains("Error! User does not exist.", problemDetails.Errors["CustomerUserName"]);
        }

        [Fact]
        public async Task CreateOrder_ModelStateHasErrors_ReturnsBadRequest()
        {
            // Arrange
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            // Pedido con múltiples errores (producto inexistente, stock excedido, usuario inexistente)
            var orderWithErrors = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>
                {
                    new OrderItemDTO(999, "Nonexistent Product", 10m, "Category", 5, ""), // No existe
                    new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 20, "")          // Excede stock
                },
                UserName = "nonexistent_user", // Usuario que no existe
                CustomerFullName = "Nonexistent User"
            };

            // Act
            var result = await controller.CreateOrder(orderWithErrors);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Depurar: imprimir errores
            foreach (var error in problemDetails.Errors)
            {
                Console.WriteLine($"Key: {error.Key}, Error: {string.Join(", ", error.Value)}");
            }

            // Verifica múltiples errores
            Assert.Contains("Error! Nonexistent Product with ID 999 does not exist in the database.",
                            problemDetails.Errors["OrderItems"]);
            Assert.Contains("Error! Product T-Shirt only has 10 units available, but 20 were selected.",
                            problemDetails.Errors["OrderItems"]);
            Assert.Contains("Error! User does not exist.",
                            problemDetails.Errors["CustomerUserName"]);
        }








    }
}
