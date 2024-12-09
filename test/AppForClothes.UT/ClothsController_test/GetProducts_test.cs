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


public class GetProducts_test : AppForClothes4SqliteUT
{
    public GetProducts_test()
    {
        // Create test categories with required arguments
        var categories = new List<TypeofClothes>() {
            new TypeofClothes(1, "Clothing", new List<Product>()), // Category "Clothing" with no initial products
            new TypeofClothes(2, "Accessories", new List<Product>()), // Category "Accessories" with no initial products
            new TypeofClothes(3 , "Kids", new List<Product>()), 
        };

        // Create test products and associate them with categories
        var products = new List<Product>() {
            new Product("T-Shirt", "Male", "M", "Shirt", 10, 15.99m, 19.99m, categories[0], null, null, null),
            new Product("Jeans", "Female", "L", "Pants", 5, 25.99m, 39.99m, categories[0], null, null, null),
            // This product will not be available because its quantity is 0
            new Product("RHAT", "Unisex", "OneSize", "Hat", 0, 5.99m, 9.99m, categories[1], null, null, null),
        };

        ApplicationUser user = new ApplicationUser("1", "Juan", "Picazo", "junpi42");


        var order = new Order("Junpi42","Juan Picazo", user,"Afueras Mediodia 4", DateTime.Today, new List<OrderItem>(), PaymentMethodTypes.CreditCard);

        var orderItem = new OrderItem(products[products.Count - 1], 10, order);
        order.OrderItems.Add(orderItem);



        _context.Add(user);
        _context.AddRange(categories);
        _context.AddRange(products);
        _context.Add(order); //
        _context.SaveChanges();

    }

    public static IEnumerable<object[]> TestCasesFor_GetProductsForPurchase()
    {


        var productDTOs = new List<ProductForPurchaseDTO>()
        {
            new ProductForPurchaseDTO(1,"T-Shirt","Shirt","Male",15.99m,10),
            new ProductForPurchaseDTO(2,"Jeans","Pants","Woman",25.99m,5),
            new ProductForPurchaseDTO(3,"RHAT","Hat","Unisex",5.99m,0)
        };
        var productDTOsTC1 = new List<ProductForPurchaseDTO>() { productDTOs[0], productDTOs[1], productDTOs[2] }
                   //the GetMoviesForPurchase method returns the movies ordered by title
                   .OrderBy(m => m.Name).ToList();


        var productDTOsTC2 = new List<ProductForPurchaseDTO>() { productDTOs[0] };
        var productDTOsTC3 = new List<ProductForPurchaseDTO>() { productDTOs[2] };


        var allTests = new List<object[]>
            {             //filters to apply - expected movies
                new object[] { null, null, productDTOsTC1,  },
                new object[] { "", null, productDTOsTC2, },
                new object[] { null, "Pants", productDTOsTC3, },
            };

        return allTests;


    }

    [Theory]
    [MemberData(nameof(TestCasesFor_GetProductsForPurchase))]
    [Trait("Database", "WithoutFixture")]
    [Trait("LevelTesting", "Unit Testing")]
    public async Task GetProductForPurchase_test(string? genre,string? type,
            IList<ProductForPurchaseDTO> expectedClothes)
    {
        // Arrange
        var controller = new ProductsController(_context, null);

        // Act
        var result = await controller.GetProductsForPurchase(type, genre);

        //Assert
        //we check that the response type is OK and obtain the list 
        var okResult = Assert.IsType<OkObjectResult>(result);
        var productDTOsActual = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

        //we check that the expected and actual are the same
        Assert.Equal(expectedClothes, productDTOsActual);

    }


    [Fact]
    [Trait("Database", "WithoutFixture")]
    [Trait("LevelTesting", "Unit Testing")]
    public async Task GetProductsForPurchase_NoFilters_ReturnsAllAvailableProducts()
    {
        // Arrange: Crear el mock del logger
        var mockLogger = new Mock<ILogger<ProductsController>>();
        var controller = new ProductsController(_context, mockLogger.Object);

        // Act: Llamar al método sin filtros
        var result = await controller.GetProductsForPurchase(null, null);

        // Assert: Verificar que el resultado es del tipo esperado
        var okResult = Assert.IsType<OkObjectResult>(result);
        var productDTOsActual = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

        // Verifica que todos los productos tienen cantidad > 0
        Assert.All(productDTOsActual, p => Assert.True(p.QuantityForPurchase > 0));

        // Verifica que el número de productos coincide con lo esperado
        Assert.Equal(2, productDTOsActual.Count);

        // Verifica que no se registraron advertencias
        mockLogger.VerifyNoOtherCalls();
    }


    [Fact]
    [Trait("Database", "WithoutFixture")]
    [Trait("LevelTesting", "Unit Testing")]
    public async Task GetProductsForPurchase_FilterByGenre()
    {
        
        var mockLogger = new Mock<ILogger<ProductsController>>();
        var controller = new ProductsController(_context, mockLogger.Object);

        
        var result = await controller.GetProductsForPurchase("Male", null);

        
        var okResult = Assert.IsType<OkObjectResult>(result);
        var productDTOsActual = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

        
        Assert.All(productDTOsActual, p => Assert.Equal("Male", p.Gender));

        
        mockLogger.VerifyNoOtherCalls();
    }


    [Fact]
    [Trait("Database", "WithoutFixture")]
    [Trait("LevelTesting", "Unit Testing")]
    public async Task GetProductsForPurchase_FilterByType()
    {
        // Arrange: Crear el mock del logger
        var mockLogger = new Mock<ILogger<ProductsController>>();
        var controller = new ProductsController(_context, mockLogger.Object);

        // Act: Llamar al método con un filtro por tipo
        var result = await controller.GetProductsForPurchase(null, "Pants");

        // Assert: Verificar el resultado
        var okResult = Assert.IsType<OkObjectResult>(result);
        var productDTOsActual = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

        // Verificar que todos los productos tienen el tipo "Pants"
        Assert.All(productDTOsActual, p => Assert.Equal("Pants", p.TypeOfClothes));
    }


    [Fact]
    [Trait("Database", "WithoutFixture")]
    [Trait("LevelTesting", "Unit Testing")]
    public async Task GetProductsForPurchase_NoMatches_ReturnsEmptyList()
    {
        // Arrange
        var mockLogger = new Mock<ILogger<ProductsController>>();
        var controller = new ProductsController(_context, mockLogger.Object);

        // Act
        var result = await controller.GetProductsForPurchase("NonexistentGenre", "NonexistentType");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var productDTOsActual = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

        // Verifica que la lista está vacía
        Assert.Empty(productDTOsActual);

        // Verifica que se registró un mensaje de advertencia
        mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("No products found")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }


}
