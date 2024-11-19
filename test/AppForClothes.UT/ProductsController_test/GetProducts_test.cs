using Xunit;
using AppForClothes.API.Controllers;
using AppForClothes.API.Models;
using AppForClothes.Shared.ProductsDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AppForClothes.UT.ProductsController_test
{
    public class GetProducts_test : AppForClothes4SqliteUT
    {
        public GetProducts_test()
        {
            var categories = new List<Category>
            {
                new Category("Clothes"),
                new Category("Footwear")
            };

            var products = new List<Product>
            {
                new Product("Shirt", 10, 15.0m, 20.0m, categories[0], "Unisex", "M", "Shirt", new List<PromotedProduct>(), new List<ProductSupplied>()),
                new Product("Pants", 5, 25.0m, 50.0m, categories[0], "Unisex", "L", "Pants", new List<PromotedProduct>(), new List<ProductSupplied>()),
                new Product("Shoes", 0, 40.0m, 70.0m, categories[1], "Unisex", "42", "Shoes", new List<PromotedProduct>(), new List<ProductSupplied>()) // Quantity = 0, should not appear in results
            };

            var promotions = new List<Promotion>
            {
                new Promotion("Winter Sale", 15.0m, null, null, new List<PromotedProduct>(), null)
            };

            // Agregar datos al contexto
            _context.AddRange(categories);
            _context.AddRange(products);
            _context.AddRange(promotions);
            _context.SaveChanges();
        }

        public static IEnumerable<object[]> TestCasesFor_GetProductsToPromote()
        {
            var productDTOs = new List<ProductToPromoteDTO>
            {
                new ProductToPromoteDTO(1, "Shirt", 20.0m, "Clothes"),
                new ProductToPromoteDTO(2, "Pants", 50.0m, "Clothes")
            };

            var tc1 = new List<ProductToPromoteDTO> { productDTOs[0], productDTOs[1] }
                .OrderBy(p => p.Name).ToList();

            var tc2 = new List<ProductToPromoteDTO> { productDTOs[0] };

            var tc3 = new List<ProductToPromoteDTO> { productDTOs[1] };

            return new List<object[]>
            {
                new object[] { null, null, tc1 },
                new object[] { "Shirt", null, tc2 },
                new object[] { null, "Clothes", tc1 },
                new object[] { "Pants", "Clothes", tc3 }
            };
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_GetProductsToPromote))]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetProductsToPromote_test(string? name, string? category, IList<ProductToPromoteDTO> expectedProducts)
        {
            // Arrange
            var controller = new ProductsController(_context, null);

            // Act
            var result = await controller.GetProductsToPromote(name, category);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var actualProducts = Assert.IsType<List<ProductToPromoteDTO>>(okResult.Value);
            Assert.Equal(expectedProducts, actualProducts);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetProductsToPromote_NotFound_test()
        {
            // Arrange
            var controller = new ProductsController(_context, null);

            // Act
            var result = await controller.GetProductsToPromote("NonExistingProduct", null);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("No products found", notFoundResult.Value);
        }
    }
}
