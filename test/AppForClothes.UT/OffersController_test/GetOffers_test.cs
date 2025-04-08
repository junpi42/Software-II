using AppForClothes.API.Controllers.Offers;
using AppForClothes.API.Models;
using AppForClothes.Shared.OfferDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AppForClothes.UT.OffersController_test
{
    public class GetOffers_test : AppForClothes4SqliteUT
    {
        public GetOffers_test()
        {
            // Crear categorías y productos si no existen
            var category = new TypeofClothes("T-Shirt");
            var brand = new Brand("Adidas");
            var product = new Product(0, "Blue Banana", "Male", "S", category, 30, 10.99m, 10.99m, null, null, null, brand);

            var offer = new Offer("Test Offer", 10m, DateTime.Today, DateTime.Today.AddDays(10));
            var offeredProduct = new OfferedProduct
            {
                Product = product,
                ProductId = product.Id,
                Promotion = offer,
                DiscountPercentage = 10m,
                PriceWithDiscount = 22.5m
            };
            offer.PromotedProducts = new List<OfferedProduct> { offeredProduct };

            _context.TypeofClothes.Add(category);
            _context.Brand.Add(brand);
            _context.Products.Add(product);
            _context.Offers.Add(offer);
            _context.SaveChanges();
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetAllOffers_ReturnsOffers_Test()
        {
            //Arrange
            var controller = new OffersController(_context, null);

            //Act
            var result = await controller.GetAllOffers();

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var offerDTOs = Assert.IsType<List<OfferDetailDTO>>(okResult.Value);

            Assert.Single(offerDTOs);
            var offer = offerDTOs.First();
            Assert.Equal("Test Offer", offer.Name);
            Assert.Single(offer.Products);
            Assert.Equal("Blue Banana", offer.Products.First().ProductName);
        }
    }
}
