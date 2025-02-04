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
                new Product(1,"T-Shirt", "Male", "M", 10, 15.99m, 19.99m, categories[0], null, null, null),
                new Product(2,"Jeans", "Female", "L", 5, 25.99m, 39.99m, categories[1], null, null, null),
                new Product(3,"Hat", "Unisex", "OneSize", 0, 5.99m, 9.99m, categories[2], null, null, null),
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


            ApplicationUser user = new ApplicationUser("Juan", "Picazo", "juan.picazo@alu.uclm.es", "Segovia,16");

            



            

            _context.Add(user);
            _context.AddRange(categories);
            _context.AddRange(products);
            
            _context.SaveChanges();
        }


        public static IEnumerable<object[]> TestCasesFor_CreateOrder()
        {
            // Caso 1: Pedido sin productos
            var purchaseNoOrderItem = new OrderForCreateDTO
            {
                DeliveryAddress = "Segovia,16",
                OrderItems = new List<OrderItemDTO>(), // Sin productos
                UserName = "juan.picazo@alu.uclm.es",
                CustomerFullName = "Juan Picazo"
            };

            // Caso 2: Producto no existente 
            var purchaseProductNoExist = new OrderForCreateDTO
            {
                DeliveryAddress = "Segovia,16",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "juan.picazo@alu.uclm.es",
                CustomerFullName = "Juan Picazo"
            };
            // Aquí deliberadamente usamos ID=0 para forzar "producto no existe"
            purchaseProductNoExist.OrderItems.Add(
                new OrderItemDTO(0, "Nonexistent Product", 10m, "Drama", 10, "")
            );

            // Caso 3: Cantidad demasiado alta 
            var purchaseQuantityTooHigh = new OrderForCreateDTO
            {
                DeliveryAddress = "Segovia,16",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "juan.picazo@alu.uclm.es",
                CustomerFullName = "Juan Picazo"
            };
            // NOTA: ID=1 para que sí encuentre la camiseta en la DB
            purchaseQuantityTooHigh.OrderItems.Add(
                new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 10000, "")
            );

            // Caso 4: Usuario no existente 
            var purchaseUserDoesNotExist = new OrderForCreateDTO
            {
                DeliveryAddress = "Segovia,16",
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
                DeliveryAddress = "Segovia,16",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "juan.picazo@alu.uclm.es",
                CustomerFullName = "Juan Picazo"
            };
            purchaseQuantityZero.OrderItems.Add(
                new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 0, "")
            );

            // Caso 6: Cantidad menor a 0
            var purchaseQuantityNegative = new OrderForCreateDTO
            {
                DeliveryAddress = "Segovia,16",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "juan.picazo@alu.uclm.es",
                CustomerFullName = "Juan Picazo"
            };
            purchaseQuantityNegative.OrderItems.Add(
                new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", -5, "")
            );


            // Caso 7: Dirección sin coma
            var purchaseInvalidAddress = new OrderForCreateDTO
            {
                DeliveryAddress = "Calle Falsa 123", 
                OrderItems = new List<OrderItemDTO>(),
                UserName = "juan.picazo@alu.uclm.es",
                CustomerFullName = "Juan Picazo"
            };
            purchaseInvalidAddress.OrderItems.Add(new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 1, "M"));



            var allTests = new List<object[]>
            {
            new object[] { purchaseNoOrderItem, "Error! You must include at least one product in the order." },
            new object[] { purchaseProductNoExist, $"Error! {purchaseProductNoExist.OrderItems[0].Name} with ID {purchaseProductNoExist.OrderItems[0].ProductID} does not exist in the database." },
            new object[] { purchaseQuantityTooHigh, $"Error! Product T-Shirt only has 10 units available, but {purchaseQuantityTooHigh.OrderItems[0].Quantity} were selected." },
            new object[] { purchaseUserDoesNotExist, "Error! User does not exist." }, // Ajustado a la lógica actual
            new object[] { purchaseQuantityZero, "Error! Product T-Shirt must have a quantity greater than 0." },
            new object[] { purchaseQuantityNegative, "Error! Product T-Shirt must have a quantity greater than 0." },
            new object[] { purchaseInvalidAddress, "Address must be split by ','" } 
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
            var controller = new OrdersController(_context, mockLogger.Object);

            
            var result = await controller.CreateOrder(orderForCreate);

            
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Reúne todos los mensajes de error para comprobar si el que buscamos esta dentro
            var allErrorMessages = problemDetails.Errors
                                                 .SelectMany(kvp => kvp.Value)  
                                                 .ToList();

            
            Assert.Contains(errorExpected, allErrorMessages);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task CreateOrder_Success_Test()
        {
            
            var validOrder = new OrderForCreateDTO
            {
                DeliveryAddress = "Segovia,16",
                OrderItems = new List<OrderItemDTO>
        {
            new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 2, "M")
        },
                UserName = "juan.picazo@alu.uclm.es",
                CustomerFullName = "Juan Picazo",
                Email = "juan.picazo@alu.uclm.es"
            };

            var mockLogger = new Mock<ILogger<OrdersController>>();
            var controller = new OrdersController(_context, mockLogger.Object);

            
            var result = await controller.CreateOrder(validOrder);

            
            var createdAtResult = Assert.IsType<CreatedAtActionResult>(result);

            
            var orderDetailDTO = Assert.IsType<OrderDetailDTO>(createdAtResult.Value);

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
