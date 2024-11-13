using AppForClothes.API.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.UT.ProductsController_test
{
    public class GetProductsToPromote_test : AppForClothes4SqliteUT
    {
        [Fact]
        public async Task ComputeDivision_Ok()
        {
            //arrange
            ProductsController sut = new ProductsController(_context, null);
            decimal expectedresult = 1.0m;

            //act
            var result = await sut.ComputeDivision(1, 1);

            //assert
            var okresult = Assert.IsType<OkObjectResult>(result);
            var decimalresult = Assert.IsType<decimal>(okresult.Value);
            Assert.Equal(expectedresult, decimalresult);
        }

        //public static IEnumerable<object[]> GenerateTestCases()
        //{
            
        //}


    }
}
