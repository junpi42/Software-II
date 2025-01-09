//using AppForClothes.API.Controllers;
//using AppForClothes.API.Models;
//using Castle.Core.Logging;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.VisualStudio.TestPlatform.ObjectModel.DataCollector.InProcDataCollector;
//using Moq;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Reflection.PortableExecutable;
//using System.Text;
//using System.Threading.Tasks;

//namespace AppForClothes.UT.ClothsController_test
//{
//    public class GetApplicationUsersForMembershuip_test : AppForClothes4SqliteUT
//    {




//        //[Fact]
//        ////driver code
//        //public async Task ComputeDivision_Ok()
//        //{
//        //    //section arrange
//        //    ClothsController sut = new ClothsController(_context, null);
//        //    decimal.expectedresult = 1.0m;

//        //    //section act
//        //    var result = sut.ComputeDivision(1, 1);

//        //    //section assert

//        //    var okresult = Assert.IsType<OkObjectResult>(result);
//        //    var decimalresult = Assert.IsType<decimal>(okresult.Value);
//        //    Assert.Equal(expectedresult, decimalresult);
//        //}

//        //[Fact]
//        //public async Task ComputeDivision_badRequest()
//        //{
//        //    //section arrange
//        //    var mok = Mock<ILogger<MoviesController>>();


//        //    ClothsController sut = new ClothsController(_context, null);


//        //    //section act
//        //    var result = sut.ComputeDivision(1, 1);

//        //    //section assert

//        //    var okresult = Assert.IsType<OkObjectResult>(result);
//        //    var decimalresult = Assert.IsType<decimal>(okresult.Value);
//        //    Assert.Equal(expectedresult, decimalresult);

//        //}



//        public static IEnumerable<object[]> GenerateTestCaseForGettingApplicationUserWithFilersandWithoutFilters
//        {
//            List<ApplicationUserForMembershipDTO> alllApplicationUsers = new List<ApplicationUserForMembershipDTO>(){
//                //new ApplicationUser(1, "Pepe");
//            };

//            List<object[]> testcases = new List<object[]>()
//            {
//                new object[] {null, null, allUsers },

//            };
//            return TestCaseStartArgs;

//        }


//        //[Theory]
//        //[MemberData(nameof)]
//        //public async Task GetMoviesForPurchase
//    }
//}
