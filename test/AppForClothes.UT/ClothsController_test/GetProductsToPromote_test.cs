using AppForClothes.API.Controllers;
using AppForClothes.API.Models;
using AppForClothes.Shared.ProductDTOs;
using AppForClothes.UT;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Drawing;
using Xunit;

namespace AppForClothes.UT.ClothsController_test
{  
    public class GetProductsToPromote_test : AppForClothes4SqliteUT
    {
        public GetProductsToPromote_test()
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


            var order = new Order("Junpi42", "Juan Picazo", user, "Afueras Mediodia 4", DateTime.Today, new List<OrderItem>(), AppForClothes.Shared.PaymentMethodTypes.CreditCard);

            var orderItem = new OrderItem(products[products.Count - 1], 10, order);
            order.OrderItems.Add(orderItem);



            _context.Add(user);
            _context.AddRange(categories);
            _context.AddRange(products);
            _context.Add(order); //
            _context.SaveChanges();

        }

        public static IEnumerable<object[]> TestCasesFor_ProductsToPromote()
        {

            var productDTOs = new List<ProductToPromoteDTO>()
            {
                new ProductToPromoteDTO(1,"T-Shirt", "Camisetas", "Male", 10, 15.99m, 19.99m),
                new ProductToPromoteDTO(2,"Jeans", "Pantalones", "Female", 5, 25.99m, 39.99m),
                new ProductToPromoteDTO(3,"Hat", "Accesorios", "Unisex", 0, 5.99m, 9.99m),

            };

            var productDTOsTC1 = new List<ProductToPromoteDTO>()
            {
                new ProductToPromoteDTO(1,"T-Shirt", "Camisetas", "Male", 10, 15.99m, 19.99m),
                new ProductToPromoteDTO(2,"Jeans", "Pantalones", "Female", 5, 25.99m, 39.99m),
            };

            var allTests = new List<object[]>
            {
            new object[] { null, null, productDTOsTC1 },
            };



            return allTests;

        }

        [Theory]
        [MemberData(nameof(TestCasesFor_ProductsToPromote))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetProductToPromote_test(int stock, string? category,
            IList<ProductToPromoteDTO> expectedClothes)
        {

            var mockLogger = new Mock<ILogger<PromotionController>>();
            var controller = new PromotionController(_context, mockLogger.Object);


            var result = await controller.GetProductsToPromote(stock, category);


            var okResult = Assert.IsType<OkObjectResult>(result);
            var productDTOsActual = Assert.IsType<List<ProductToPromoteDTO>>(okResult.Value);


            Assert.Equal(expectedClothes.OrderBy(p => p.Id), productDTOsActual.OrderBy(p => p.Id));

            if (!expectedClothes.Any())
            {
                mockLogger.Verify(
                    x => x.Log(
                        LogLevel.Warning,
                        It.IsAny<EventId>(),
                        It.Is<It.IsAnyType>((v, t) => v.ToString() == "No products found matching the given filters."),
                        It.IsAny<Exception>(),
                        It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                    Times.Once);
            }
        }
    }
}
