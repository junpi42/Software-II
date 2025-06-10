using AppForClothes.API.Controllers.Restocks;
using AppForClothes.API.Models;
using AppForClothes.Shared;
using AppForClothes.Shared.RestockDTOs;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AppForClothes.UT.RestocksController_test
{
    public class PostRestocks_test : AppForClothes4SqliteUT
    {
        public PostRestocks_test()
        {
            var category = new TypeofClothes("Jeans");
            var brand = new Brand("Adidas");

            var product = new Product("WideJeans", "Female", "S", 2, 10.99m, 10.99m, category, null, new List<ProductSupplied>(), null)
            {
                Brand = brand
            };

            var supplier = new Supplier("puma@sport.com", "Puma", "123456789");
            var ps = new ProductSupplied
            {
                Product = product,
                Supplier = supplier,
                BuyPrice = 10.99
            };
            product.ProductsSupplied.Add(ps);

            var manager = new ApplicationUser("Maria", "Gomez", "maria@uclm.es", "Av. Castilla 5")
            {
                Email = "maria@uclm.es",
                EmailConfirmed = true,
                UserName = "maria@uclm.es",
            };

            _context.TypeofClothes.Add(category);
            _context.Brand.Add(brand);
            _context.Products.Add(product);
            _context.Supplier.Add(supplier);
            _context.ProductSupplied.Add(ps);
            _context.Add(manager);
            _context.SaveChanges();

            var inserted = _context.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.Email == "maria@uclm.es");
            Assert.NotNull(inserted);
        }

        [Fact(DisplayName = "UC2_BF – CreateRestock éxito flujo principal")]
        [Trait("UseCase", "UC2_BF")]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task UC2_BF_CreateRestock_Success_Test()
        {
            var controller = new RestocksController(_context, new Mock<ILogger<RestocksController>>().Object);
            var ps = _context.ProductSupplied.First();

            var restock = new RestockForCreateDTO
            {
                DeliveryAddress = "Av. Castilla 5",
                ManagerEmail = "maria@uclm.es",
                ExpectedDeliveryDate = DateTime.Today.AddDays(3),
                PaymentMethod = PaymentMethodTypes.Cash,
                Items = new List<RestockItemDTO>
                {
                    new RestockItemDTO
                    {
                        ProductSuppliedId = ps.ProductSuppliedId,
                        Name = ps.Product.Name,
                        Brand = ps.Product.Brand.Name,
                        Size = ps.Product.Size,
                        Price = (decimal)ps.BuyPrice,
                        Quantity = 3
                    }
                }
            };

            var result = await controller.CreateRestock(restock);

            if (result is BadRequestObjectResult badReq)
            {
                Assert.False(true, $"Falló con BadRequest: {badReq.Value}");
            }

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var dto = Assert.IsType<RestockDetailDTO>(created.Value);

            Assert.Equal("maria@uclm.es", dto.ManagerEmail);
            Assert.Equal("Av. Castilla 5", dto.DeliveryAddress);
            Assert.Equal(1, dto.Items.Count);
            Assert.Equal(3, dto.Items[0].Quantity);
            Assert.Equal((decimal)ps.BuyPrice * 3, dto.TotalPrice);

            var updatedProduct = _context.Products.First(p => p.Id == ps.Product.Id);
            Assert.Equal(5, updatedProduct.Quantity);
        }

        [Fact(DisplayName = "UC2_BF – CreateRestock éxito flujo principal")]
        [Trait("UseCase", "UC2_BF")]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task UC2_EF_CreateRestock_Quantity_Higher_than_1000_Test()
        {
            var controller = new RestocksController(_context, new Mock<ILogger<RestocksController>>().Object);
            var ps = _context.ProductSupplied.First();

            var restock = new RestockForCreateDTO
            {
                DeliveryAddress = "Av. Castilla 5",
                ManagerEmail = "maria@uclm.es",
                ExpectedDeliveryDate = DateTime.Today.AddDays(3),
                PaymentMethod = PaymentMethodTypes.Cash,
                Items = new List<RestockItemDTO>
                {
                    new RestockItemDTO
                    {
                        ProductSuppliedId = ps.ProductSuppliedId,
                        Name = ps.Product.Name,
                        Brand = ps.Product.Brand.Name,
                        Size = ps.Product.Size,
                        Price = (decimal)ps.BuyPrice,
                        Quantity = 1001
                    }
                }
            };

            var result = await controller.CreateRestock(restock);

            var badReq = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal($"Product {restock.Items[0].Name} quantity is higher than 1000", badReq.Value);
        }
    }
}
