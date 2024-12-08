using AppForClothes.API.Controllers;
using AppForClothes.API.Models;
using AppForClothes.Shared.ProductDTOs;
using AppForClothes.UT;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using Xunit;

public class GetProducts_test : AppForClothes4SqliteUT
{
    public GetProducts_test()
    {
        // Create test categories with required arguments
        var categories = new List<Category>() {
            new Category(1, "Clothing", new List<Product>()), // Category "Clothing" with no initial products
            new Category(2, "Accessories", new List<Product>()), // Category "Accessories" with no initial products
            new Category(3 , "Kids", new List<Product>()), 
        };

        // Create test products and associate them with categories
        var products = new List<Product>() {
            new Product("T-Shirt", "Male", "M", "Shirt", 10, 15.99m, 19.99m, categories[0], null, null, null),
            new Product("Jeans", "Female", "L", "Pants", 5, 25.99m, 39.99m, categories[0], null, null, null),
            // This product will not be available because its quantity is 0
            new Product("Ring", "Unisex", "OneSize", "Accessories", 0, 5.99m, 9.99m, categories[1], null, null, null),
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

    public static IEnumerable<object[]> TestCasesFor_GetProductsForPurchase


        var productDTOs = new List<ProductForPurchaseDTO>()
        {
            new ProductForPurchaseDTO(1,"T-Shirt","Shirt","",1)
            new ProductForPurchaseDTO()
            new ProductForPurchaseDTO()
        }






    [Fact]
    public async Task GetProductsForPurchase_FilsterByGEnder()   //se fltra por genero
    {
       
        // Arrange
        var controller = new ProductsController(_context, null);

        // Act: Filtrando productos por género "Male"
        var result = await controller.GetProductsForPurchase(
            productName: null,
            productCategory: null,
            gender: "Male",
            size: null,
            typeOfClothing: null);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

        // Verifica que solo devuelve productos con género "Male"
        Assert.All(products, p => Assert.Equal("Male", p.Gender));
    }
    [Fact]
    public async Task GetProductsForPurchase_FilterBySize()     // se filtra por talla
    {
        // Arrange
        var controller = new ProductsController(_context, null);

        // Act
        var result = await controller.GetProductsForPurchase(
            productName: null,
            productCategory: null,
            gender: null,
            size: "M",
            typeOfClothing: null);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

        // Verifica que todos los productos tengan la talla "M"
        Assert.All(products, p => Assert.Equal("M", p.Size));
    }


    [Fact]
    public async Task GetProductsForPurchase_FilterByMultipleCriteria()  //se filtra por talla y genero
    {
        // Arrange
        var controller = new ProductsController(_context, null);

        // Act
        var result = await controller.GetProductsForPurchase(
            productName: null,
            productCategory: null,
            gender: "Male",
            size: "M",
            typeOfClothing: null );

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

        // Verifica que todos los productos coincidan con los filtros
        Assert.All(products, p =>
        {
            Assert.Equal("Male", p.Gender);
            Assert.Equal("M", p.Size);
            
        });
    }
    [Fact]
    public async Task GetProductsForPurchase_NoFilters_ReturnsAllAvailableProducts()    //sin filtros,es decir ,todos los productos con cantidad mayor a 1
    {
        // Arrange
        var controller = new ProductsController(_context, null);

        // Act
        var result = await controller.GetProductsForPurchase(
            productName: null,
            productCategory: null,
            gender: null,
            size: null,
            typeOfClothing: null);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsType<List<ProductForPurchaseDTO>>(okResult.Value);

        // Verifica que devuelve todos los productos con cantidad > 0
        Assert.Equal(2, products.Count); // Asegúrate de que coincide con el número esperado
    }

    [Fact]
    public async Task GetProductsForPurchase_NoMatches_ReturnsNotFound()   //Por si no hay elementos que coincidan con la busqueda
    {
        // Arrange
        var controller = new ProductsController(_context, null);

        // Act
        var result = await controller.GetProductsForPurchase(
            productName: "NonexistentProduct",
            productCategory: null,
            gender: null,
            size: null,
            typeOfClothing: null);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("No products found matching the given filters.", notFoundResult.Value);
    }
}
