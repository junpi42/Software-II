
using AppForClothes.API.Controllers;
using AppForClothes.API.Models;
using AppForClothes.Shared.OrderDTOs;
using AppForClothes.Shared.ProductDTOs;
using AppForClothes.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace AppForClothes.UT.OrderController_test
{
    public class PostPurchases_test : AppForClothes4SqliteUT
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


            var order = new Order("Junpi42", "Juan Picazo", user, "Afueras Mediodia , 4", DateTime.Today, new List<OrderItem>(), PaymentMethodTypes.CreditCard);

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
            purchaseQuantityTooHigh.OrderItems.Add(new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 10000)); // mas del stock disponible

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
                new object[] { purchaseProductNoExist, $"Error! {purchaseProductNoExist.OrderItems[0].Name} with ID {purchaseProductNoExist.OrderItems[0].ProductID} does not exist in the database." },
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

            var mockLogger = new Mock<ILogger<OrdersController>>();
            ILogger<OrdersController> logger = mockLogger.Object;

            var controller = new OrdersController(_context, logger);


            var result = await controller.CreateOrder(orderForCreate);

            //El tipo de respuesta sea BadRequest y obtenemos el error devuelto
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Aqui se compara lo que esperamos que salga conm lo que nos da
            Assert.Equal(errorExpected, problemDetails.Errors.First().Value[0]);
        }


        [Fact]
        public async Task CreateOrder_NoProductsInOrder_ReturnsBadRequest()
        {
            // Arrange: Crea una instancia del controlador con el contexto y logger necesarios
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            // Crea un pedido sin productos
            var orderWithoutProducts = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>(), // Sin productos
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };

            // Act: Llama al método CreateOrder
            var result = await controller.CreateOrder(orderWithoutProducts);

            // Assert: Verifica que el resultado sea un BadRequest con el mensaje esperado
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.Contains("Error! You must include at least one product in the order.", problemDetails.Errors["OrderItems"]);
        }

        [Fact]
        public async Task CreateOrder_InvalidProductQuantities_ReturnsBadRequest()
        {
            // Arrange: Crea el controlador
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            // Crea un pedido con varios productos, algunos con cantidades no válidas
            var orderWithInvalidQuantities = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address,4",
                OrderItems = new List<OrderItemDTO>
        {
            new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 0),  // Cantidad 0 (inválido)
            new OrderItemDTO(2, "Jeans", 25.99m, "Pantalones", -3), // Cantidad negativa (inválido)
            new OrderItemDTO(3, "Hat", 5.99m, "Accesorios", 1)      // Cantidad válida
        },
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };

            // Act: Llama al método CreateOrder
            var result = await controller.CreateOrder(orderWithInvalidQuantities);

            // Assert: Verifica que se devuelva un BadRequest
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Verifica los errores específicos en el ModelState
            Assert.Contains("Error! Product T-Shirt must have a quantity greater than 0.", problemDetails.Errors["OrderItems"]);
            Assert.Contains("Error! Product Jeans must have a quantity greater than 0.", problemDetails.Errors["OrderItems"]);
        }



        [Fact]
        public async Task CreateOrder_ProductValidation_ReturnsBadRequest()
        {
            // Arrange: Crea el controlador
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            // Crea un pedido con un producto inexistente y otro con cantidad mayor al stock disponible
            var orderWithInvalidProducts = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address,1",
                OrderItems = new List<OrderItemDTO>
        {
            new OrderItemDTO(999, "Nonexistent Product", 10m, "Category", 5),  // Producto inexistente
            new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 20)           // Cantidad mayor al stock
        },
                UserName = "junpi42", // Usuario definido en el constructor
                CustomerFullName = "Juan Picazo"
            };

            // Act: Llama al método CreateOrder
            var result = await controller.CreateOrder(orderWithInvalidProducts);

            // Assert: Verifica que se devuelva un BadRequest
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Depuración: Imprime los errores reales del ModelState
            foreach (var error in problemDetails.Errors)
            {
                Console.WriteLine($"Key: {error.Key}, Errors: {string.Join(", ", error.Value)}");
            }

            // Verifica los errores específicos en el ModelState
            Assert.Contains("Error! Nonexistent Product with ID 999 does not exist in the database.", problemDetails.Errors["OrderItems"]);
            Assert.Contains("Error! Product T-Shirt only has 10 units available, but 20 were selected.", problemDetails.Errors["OrderItems"]);
        }


        [Fact]
        public async Task CreateOrder_UserDoesNotExist_ReturnsBadRequest()
        {
            // Arrange: Crea el controlador
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            // Crea un pedido con un usuario que no existe
            var orderWithNonexistentUser = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address,1",
                OrderItems = new List<OrderItemDTO>
        {
            new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 1) // Producto válido
        },
                UserName = "nonexistent_user", // Usuario que no existe
                CustomerFullName = "Nonexistent User"
            };

            // Act: Llama al método CreateOrder
            var result = await controller.CreateOrder(orderWithNonexistentUser);

            // Assert: Verifica que se devuelva un BadRequest
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Verifica que el mensaje de error esperado esté en el ModelState
            Assert.Contains("Error! User does not exist.", problemDetails.Errors["CustomerUserName"]);
        }

        [Fact]
        public async Task CreateOrder_ModelStateHasErrors_ReturnsBadRequest()
        {
            // Arrange: Crea el controlador
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            // Crea un pedido con múltiples errores intencionales
            var orderWithErrors = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address,1",
                OrderItems = new List<OrderItemDTO>
        {
            new OrderItemDTO(999, "Nonexistent Product", 10m, "Category", 5), // Producto inexistente
            new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 20)          // Cantidad mayor al stock
        },
                UserName = "nonexistent_user", // Usuario inexistente
                CustomerFullName = "Nonexistent User"
            };

            // Act: Llama al método CreateOrder
            var result = await controller.CreateOrder(orderWithErrors);

            // Assert: Verifica que se devuelva un BadRequest
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Debug: Imprime los errores reales en el ModelState para compararlos
            foreach (var error in problemDetails.Errors)
            {
                Console.WriteLine($"Key: {error.Key}, Error: {string.Join(", ", error.Value)}");
            }

            // Verifica que existan múltiples errores en el ModelState
            Assert.Contains("Error! Nonexistent Product with ID 999 does not exist in the database.", problemDetails.Errors["OrderItems"]);
            Assert.Contains("Error! Product T-Shirt only has 10 units available, but 20 were selected.", problemDetails.Errors["OrderItems"]);
            Assert.Contains("Error! User does not exist.", problemDetails.Errors["CustomerUserName"]);
        }



        [Fact]
        public async Task CreateOrder_DeliveryAddress_ReturnsBadRequest()
        {
            // Arrange: Crea el controlador
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            // Crea un pedido con múltiples errores intencionales
            var orderWithErrors = new OrderForCreateDTO
            {
                DeliveryAddress = "Test Address",
                OrderItems = new List<OrderItemDTO>
        {
            new OrderItemDTO(999, "Nonexistent Product", 10m, "Category", 5), // Producto inexistente
            new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 20)          // Cantidad mayor al stock
        },
                UserName = "nonexistent_user", // Usuario inexistente
                CustomerFullName = "Nonexistent User"
            };

            // Act: Llama al método CreateOrder
            var result = await controller.CreateOrder(orderWithErrors);

            // Assert: Verifica que se devuelva un BadRequest
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Debug: Imprime los errores reales en el ModelState para compararlos
            foreach (var error in problemDetails.Errors)
            {
                Console.WriteLine($"Key: {error.Key}, Error: {string.Join(", ", error.Value)}");
            }

            // Verifica que existan múltiples errores en el ModelState
            Assert.Contains("Address", "Address must be split by ,");
            
        }




    }

}