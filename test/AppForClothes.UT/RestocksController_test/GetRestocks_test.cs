using AppForClothes.API.Controllers.Restocks;
using AppForClothes.API.Models;
using AppForClothes.Shared;
using AppForClothes.Shared.RestockDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AppForClothes.UT.RestocksController_test
{
    public class GetRestocks_test : AppForClothes4SqliteUT
    {
        public GetRestocks_test()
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

            var restock = new Restock
            {
                DeliveryAddress = manager.Address,
                ApplicationUser = manager,
                PaymentMethod = PaymentMethodTypes.Cash,
                ExpectedDeliveryDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                RestockDate = DateTime.Today,
                TotalPrice = 32.97,
                RestockState = RestockStates.Confirmed,
                RestockProducts = new List<RestockProduct>
                {
                    new RestockProduct
                    {
                        ProductSupplied = ps,
                        Quantity = 3,
                        UnityPrice = 10.99
                    }
                }
            };

            _context.TypeofClothes.Add(category);
            _context.Brand.Add(brand);
            _context.Products.Add(product);
            _context.Supplier.Add(supplier);
            _context.ProductSupplied.Add(ps);
            _context.Add(manager);
            _context.Restock.Add(restock);
            _context.SaveChanges();
        }

        [Fact(DisplayName = "UC2_BF – GetRestocks todos los restocks del manager")]
        public async Task UC2_BF_GetRestocks_All()
        {
            var controller = new RestocksController(_context, new Mock<ILogger<RestocksController>>().Object);

            var result = await controller.GetRestocks("maria@uclm.es");
            var ok = Assert.IsType<OkObjectResult>(result);
            var dtos = Assert.IsType<List<RestockDetailDTO>>(ok.Value);

            Assert.Single(dtos);
            var dto = dtos[0];
            Assert.Equal("maria@uclm.es", dto.ManagerEmail);
            Assert.Equal("Av. Castilla 5", dto.DeliveryAddress);
            Assert.Single(dto.Items);
            Assert.Equal(3, dto.Items[0].Quantity);
        }

        [Fact(DisplayName = "UC2_AF – GetRestocks con id no existente")]
        public async Task UC2_AF_GetRestocks_IdNotFound()
        {
            var controller = new RestocksController(_context, new Mock<ILogger<RestocksController>>().Object);

            var result = await controller.GetRestocks("maria@uclm.es", 999);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact(DisplayName = "UC2_AF – GetRestocks manager no existe")]
        public async Task UC2_AF_GetRestocks_ManagerNotFound()
        {
            var controller = new RestocksController(_context, new Mock<ILogger<RestocksController>>().Object);

            var result = await controller.GetRestocks("noexiste@uclm.es");
            var badReq = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Manager not found.", badReq.Value);
        }
    }
}
