using AppForClothes.UIT.Shared;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.UIT.Order
{
    public class UC2PurchaseClothes_test : AppForClothes4UIT
    {
        LoginPage loginPagePO;
        ListClothesForPurchasePageObject listClothesForPurchasePO;

        private const string Name1 = "Jomashirt";
        private const string Category1 = "Camisetas";
        private const string Genre1 = "Male";
        private const string Size1 = "M";
        private const string Price1= "9,99 $";
        private const string stock1 = "20";



        private const string Name2 = "WideJeans";
        private const string Category2 = "Pantalones";
        private const string Genre2 = "Female";
        private const string Size2= "S";
        private const string Price2 = "10,99";
        private const string stock2 = "5";




        public UC2PurchaseClothes_test(ITestOutputHelper output) : base(output)
        {
            loginPagePO = new LoginPage(_driver, _output);
            listClothesForPurchasePO = new ListClothesForPurchasePageObject(_driver, _output);
        }

        public void Precondition()
        {
            loginPagePO.Login("juanito@uclm.es", "Password1234%");
            loginPagePO.WaitForBeingVisible(By.Id("OrderClothes"));
            _driver.FindElement(By.Id("OrderClothes")).Click();
            loginPagePO.WaitForBeingVisible(By.Id("TableProducts"));

        }


        [Theory]
        [InlineData(Name1, Category1, Genre1, Size1, Price1, stock1,"Male","")]
        [InlineData(Name2, Category2, Genre2, Size2, Price2, stock2,"","Pantalones")]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void AF1_FilterClothes_UC_2_UC_documentoTestPlanPorDefinir(string name, string category, string genre, string size, string price, string stock, string filterGenre, string Type)
        {
            Precondition();
            listClothesForPurchasePO.SearchClothes(filterGenre, Type);
            List<string[]> expectedDevices = new List<string[]>();
            expectedDevices.Add(new string[] { name, category, genre, size, price, stock});
            Assert.True(listClothesForPurchasePO.CheckListOfProducts(expectedDevices));
        }


    }
}
