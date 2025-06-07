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
            // Datos iniciales para pruebas
            var categories = new List<TypeofClothes>
            {
                new TypeofClothes(1, "Camisetas", new List<Product>()),
                new TypeofClothes(2, "Pantalones", new List<Product>()),
                new TypeofClothes(3, "Accesorios", new List<Product>()),
            };

            var products = new List<Product>
            {
                new Product(1, "T-Shirt", "Male", "M", 10, 15.99m, 19.99m, categories[0], null, null, null),
                new Product(2, "Jeans", "Female", "L", 5, 25.99m, 39.99m, categories[1], null, null, null),
                new Product(3, "Hat", "Unisex", "OneSize", 0, 5.99m, 9.99m, categories[2], null, null, null),
            };

            var brands = new List<Brand>
            {
                new Brand { Id = 1, Name = "Nike" },
                new Brand { Id = 2, Name = "Adidas" },
                new Brand { Id = 3, Name = "Puma" }
            };

            // Asignar marcas
            products[0].Brand = brands[0];
            products[1].Brand = brands[1];
            products[2].Brand = brands[2];

            var user = new ApplicationUser("Juan", "Picazo", "juan.picazo@alu.uclm.es", "Segovia,16");

            _context.Add(user);
            _context.AddRange(categories);
            _context.AddRange(products);
            _context.SaveChanges();
        }

        public static IEnumerable<object[]> TestCasesFor_CreateOrder()
        {
            // UC1_AF2: carrito vacío
            var noItems = new OrderForCreateDTO
            {
                DeliveryAddress = "Segovia,16",
                OrderItems = new List<OrderItemDTO>(),
                UserName = "juan.picazo@alu.uclm.es",
                CustomerFullName = "Juan Picazo"
            };
            // UC1_AF1: producto no existe
            var noProduct = new OrderForCreateDTO
            {
                DeliveryAddress = "Segovia,16",
                OrderItems = new List<OrderItemDTO>
                {
                    new OrderItemDTO(0, "Nonexistent", 10m, "Drama", 1, "")
                },
                UserName = "juan.picazo@alu.uclm.es",
                CustomerFullName = "Juan Picazo"
            };
            // UC1_AF2 (stock insuficiente)
            var tooMany = new OrderForCreateDTO
            {
                DeliveryAddress = "Segovia,16",
                OrderItems = new List<OrderItemDTO>
                {
                    new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 10000, "")
                },
                UserName = "juan.picazo@alu.uclm.es",
                CustomerFullName = "Juan Picazo"
            };
            // UC1_EXTRA: usuario no existe
            var badUser = new OrderForCreateDTO
            {
                DeliveryAddress = "Segovia,16",
                OrderItems = new List<OrderItemDTO>
                {
                    new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 1, "")
                },
                UserName = "unknown",
                CustomerFullName = "Nobody"
            };
            // UC1_AF5: dirección inválida
            var badAddress = new OrderForCreateDTO
            {
                DeliveryAddress = "Calle Falsa 123",
                OrderItems = new List<OrderItemDTO>
                {
                    new OrderItemDTO(1, "T-Shirt", 15.99m, "Camisetas", 1, "M")
                },
                UserName = "juan.picazo@alu.uclm.es",
                CustomerFullName = "Juan Picazo"
            };

            return new List<object[]>
            {
                new object[] { noItems,   "Error! You must include at least one product in the order.","UC1_AF2" },
                new object[] { noProduct, "Error! Nonexistentdoes not exist in the database.", "UC1_AF1" },
                new object[] { tooMany,  "Error! Product T-Shirt only has 10 units available, but 10000 were selected.","UC1_AF2" },
                new object[] { badUser,  "Error! User does not exist.", "UC1_EXTRA" },
                new object[] { badAddress,"Address must be split by ','","UC1_AF5" }
            };
        }

        [Theory(DisplayName = "UC1_AF1-2-5 – errores CreateOrder AF1,2,5")]
        [Trait("UseCase", "UC1_AF1-2-5")]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_CreateOrder))]
        public async Task UC1_AF1_2_5_CreateOrder_Error_Test(
            OrderForCreateDTO dto,
            string expectedMsg,
            string flowId)
        {
            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);

            var result = await controller.CreateOrder(dto);
            var badReq = Assert.IsType<BadRequestObjectResult>(result);
            var details = Assert.IsType<ValidationProblemDetails>(badReq.Value);
            var messages = details.Errors.SelectMany(e => e.Value).ToList();

            Assert.Contains(expectedMsg, messages);
        }

        [Fact(DisplayName = "UC1_BF – CreateOrder éxito flujo principal")]
        [Trait("UseCase", "UC1_BF")]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task UC1_BF_CreateOrder_Success_Test()
        {
            var valid = new OrderForCreateDTO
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

            var controller = new OrdersController(_context, new Mock<ILogger<OrdersController>>().Object);
            var result = await controller.CreateOrder(valid);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var dto = Assert.IsType<OrderDetailDTO>(created.Value);

            Assert.Equal("Segovia,16", dto.DeliveryAddress);
            Assert.Equal("juan.picazo@alu.uclm.es", dto.UserName);
            Assert.Equal("Juan Picazo", dto.CustomerFullName);
            Assert.Single(dto.OrderItems);

            var item = dto.OrderItems.First();
            Assert.Equal(2, item.Quantity);
            Assert.Equal("T-Shirt", item.Name);
            Assert.Equal("Camisetas", item.Type);
            Assert.Equal(15.99m, item.PriceForPurchase);

            var stock = _context.Products.First(p => p.Id == 1).Quantity;
            Assert.Equal(8, stock);
        }
    }
}