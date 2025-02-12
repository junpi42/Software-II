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
                new ProductToPromoteDTO(2,"Jeans", "Pantalones", "Female", 5, 25.99m, 39.99m),
                new ProductToPromoteDTO(1,"T-Shirt", "Camisetas", "Male", 10, 15.99m, 19.99m),
            };

            var productDTOsTC2 = new List<ProductToPromoteDTO>()
            {
                new ProductToPromoteDTO(1,"T-Shirt", "Camisetas", "Male", 10, 15.99m, 19.99m),
            };

            var allTests = new List<object[]>
            {
            new object[] { 5, null, productDTOsTC1 },
            new object[] { 5, "Camisetas", productDTOsTC2},
            new object[] { 0, null, null},
            new object[] { 5, "Zapatos", null },
            new object[] { 50, null, null }

            };



            return allTests;

        }

        [Theory]
        [MemberData(nameof(TestCasesFor_ProductsToPromote))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetProductToPromote_test(int stock, string? category,
            IList<ProductToPromoteDTO> expectedProducts)
        {
            //Arrange
            var controller = new PromotionController(_context, null);

            //Act
            var result = await controller.GetProductsToPromote(stock, category);

            //Assert
            if (expectedProducts != null)
            {
                var okResult = Assert.IsType<OkObjectResult>(result);
                var actualProducts = Assert.IsType<List<ProductToPromoteDTO>>(okResult.Value);
                Assert.Equal(expectedProducts, actualProducts);
            }
            else if (stock == 0)
            {
                Assert.IsType<BadRequestObjectResult>(result);
            }
            else
            {
                Assert.IsType<NotFoundObjectResult>(result);
            }
        }

        public static IEnumerable<object[]> TestCasesFor_GetProductsToPromote_BadRequest()
        {
            return new List<object[]>
            {
                new object[] { 0, null },
            };
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_GetProductsToPromote_BadRequest))]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetProductsToPromote_BadRequest_test(int stock, string? category)
        {
            //Arrange
            var controller = new PromotionController(_context, null);

            // Act
            var result = await controller.GetProductsToPromote(stock, category);

            //Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
