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


            ApplicationUser user = new ApplicationUser("Juan","Picazo","juan.picazo@alu.uclm.es","Segovia,16");

            var order = new Order(
                "Junpi42",
                "Juan Picazo",
                user,
                "Afueras Mediodia 4",
                DateTime.Today,
                new List<OrderItem>(),
                PaymentMethodTypes.CreditCard
            );

            var order = new Order("Junpi42", "Juan Picazo", user, "Afueras Mediodia , 4", DateTime.Today, new List<OrderItem>(), PaymentMethodTypes.CreditCard);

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


            // Caso 5: Dirección sin coma
            var purchaseInvalidAddress = new OrderForCreateDTO
            {
                DeliveryAddress = "Calle Falsa 123", // ❌ No contiene una coma, debería fallar
                OrderItems = new List<OrderItemDTO>(),
                UserName = "junpi42",
                CustomerFullName = "Juan Picazo"
            };
            purchaseInvalidAddress.OrderItems.Add(new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 1));



            var allTests = new List<object[]>
            {
            new object[] { purchaseNoOrderItem, "Error! You must include at least one product in the order." },
            new object[] { purchaseProductNoExist, $"Error! {purchaseProductNoExist.OrderItems[0].Name} with ID {purchaseProductNoExist.OrderItems[0].ProductID} does not exist in the database." },
            new object[] { purchaseQuantityTooHigh, $"Error! Product T-Shirt only has 10 units available, but {purchaseQuantityTooHigh.OrderItems[0].Quantity} were selected." },
            new object[] { purchaseUserDoesNotExist, "Error! User does not exist." }, // Ajustado a la lógica actual
            new object[] { purchaseQuantityZero, "Error! Product T-Shirt must have a quantity greater than 0." },
            new object[] { purchaseQuantityNegative, "Error! Product T-Shirt must have a quantity greater than 0." },
            new object[] { purchaseInvalidAddress, "Address must be split by ','" } // ✅ Nuevo caso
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
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task CreateOrder_Success_Test()
        {
            
            // Arrange: Se construye un OrderForCreateDTO válido.
            var validOrder = new OrderForCreateDTO
            {
                // La dirección debe incluir la coma requerida
                DeliveryAddress = "Segovia,16",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "juan.picazo@alu.uclm.es", // Usuario que se espera exista en el contexto
                CustomerFullName = "Juan Picazo",
                // Si tu DTO tiene email, asegúrate de asignarlo (verifica que el controlador lo use si es necesario)
                Email = "juan.picazo@alu.uclm.es"
            };

            // Se añade un producto válido:
            // Se asume que el producto "T-Shirt" existe en la BD con ID = 1, stock suficiente y categoría "Camisetas".
            validOrder.OrderItems.Add(new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 2));

            var mockLogger = new Mock<ILogger<OrdersController>>();
            var controller = new OrdersController(_context, mockLogger.Object);

            // Act: Se invoca el método CreateOrder.
            var result = await controller.CreateOrder(validOrder);


            // Assert: Se espera que la respuesta sea un OkObjectResult con un OrderDetailDTO.
            var okResult = Assert.IsType<OkObjectResult>(result);
            var orderDetailDTO = Assert.IsType<OrderDetailDTO>(okResult.Value);

            // Comprobamos que los datos del pedido sean los correctos.
            Assert.Equal("Segovia,16", orderDetailDTO.DeliveryAddress);
            Assert.Equal("juan.picazo@alu.uclm.es", orderDetailDTO.UserName);
            Assert.Equal("Juan Picazo", orderDetailDTO.CustomerFullName);
            Assert.Single(orderDetailDTO.OrderItems);

            var createdOrderItem = orderDetailDTO.OrderItems.First();
            Assert.Equal(2, createdOrderItem.Quantity);
            Assert.Equal("T-Shirt", createdOrderItem.Name);
            Assert.Equal("Camisetas", createdOrderItem.Type);
            Assert.Equal(15.99m, createdOrderItem.PriceForPurchase);

            
            var product = _context.Products.First(p => p.Id == 1);
            
            Assert.Equal(8, product.Quantity);
        }






    }
}
