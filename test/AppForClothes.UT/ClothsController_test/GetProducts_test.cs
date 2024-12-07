using AppForClothes.API.Models;
using AppForClothes.UT;
using Microsoft.EntityFrameworkCore;

public class GetProducts_test : AppForClothes4SqliteUT
{
    public GetProducts_test()
    {
        // Create test categories with required arguments
        var categories = new List<Category>() {
            new Category(1, "Clothing", new List<Product>()), // Category "Clothing" with no initial products
            new Category(2, "Accessories", new List<Product>()), // Category "Accessories" with no initial products
        };

        // Create test products and associate them with categories
        var products = new List<Product>() {
            new Product("T-Shirt", "Male", "M", "Shirt", 10, 15.99m, 19.99m, categories[0], null, null, null),
            new Product("Jeans", "Female", "L", "Pants", 5, 25.99m, 39.99m, categories[0], null, null, null),
            // This product will not be available because its quantity is 0
            new Product("Ring", "Unisex", "OneSize", "Accessories", 0, 5.99m, 9.99m, categories[1], null, null, null),
        };

        // Add products to their respective categories
        categories[0].Products.Add(products[0]); // Add T-Shirt to "Clothing"
        categories[0].Products.Add(products[1]); // Add Jeans to "Clothing"
        categories[1].Products.Add(products[2]); // Add Hat to "Accessories"

        // Add test data to the context
        _context.AddRange(categories);
        _context.AddRange(products);
        _context.SaveChanges();
    }
}
