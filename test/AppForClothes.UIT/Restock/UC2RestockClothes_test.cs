using AppForClothes.UIT.Shared;
using Xunit.Abstractions;

namespace AppForClothes.UIT.Restock
{
    public class UC2RestockInventory_test : AppForClothes4UIT
    {
        LoginPage loginPagePO;
        ListProductsForRestockPageObject listProductsForRestockPO;

        private const string Name1 = "BulkSocks";
        private const string Category1 = "Socks";
        private const string Supplier1 = "SupplierA";
        private const string Price1 = "2,99 $";
        private const string Quantity1 = "3";

        private const string Name2 = "WinterHat";
        private const string Category2 = "Hat";
        private const string Supplier2 = "SupplierB";
        private const string Price2 = "5,49 $";
        private const string Quantity2 = "1";

        public UC2RestockInventory_test(ITestOutputHelper output) : base(output)
        {
            loginPagePO = new LoginPage(_driver, _output);
            listProductsForRestockPO = new ListProductsForRestockPageObject(_driver, _output);
        }

        public void Precondition()
        {
            loginPagePO.Login("juanito@uclm.es", "Password1234%");
            loginPagePO.WaitForBeingVisible(By.Id("RestockProducts"));
            _driver.FindElement(By.Id("RestockProducts")).Click();
            listProductsForRestockPO.WaitForPageToLoad();
            Thread.Sleep(1000);
        }

        [Theory]
        [InlineData("", Supplier1)]
        [InlineData(Quantity1, "")]
        [InlineData(Quantity1, Supplier1)]
        [InlineData("", Supplier2)]
        [InlineData(Quantity2, "")]
        [InlineData(Quantity2, Supplier2)]
        [InlineData("1000", "NonExistentSupplier")]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void UC2_AF1_AllFilterCombinations(string quantityFilter, string supplierFilter)
        {
            Precondition();
            listProductsForRestockPO.ApplyFilters(quantityFilter, supplierFilter);

            var noProducts = listProductsForRestockPO.IsNoProductsMessageDisplayed();

            if (noProducts)
            {
                Assert.True(noProducts);
                return;
            }

            var products = listProductsForRestockPO.GetDisplayedProducts();
            Assert.NotEmpty(products);

            foreach (var product in products)
            {
                string productText = product.Text;
                if (!string.IsNullOrEmpty(supplierFilter))
                    Assert.Contains(supplierFilter, productText);
                if (!string.IsNullOrEmpty(quantityFilter))
                    Assert.Contains("Qty: ", productText);
            }
        }

        [Fact]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void UC2_AF0_NoLowStockProducts()
        {
            Precondition();
            listProductsForRestockPO.ApplyFilters("0", "");
            Assert.True(listProductsForRestockPO.IsNoProductsMessageDisplayed());
        }

        [Fact]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void UC2_AF4_CheckRestockButtonDisabledIfCartEmpty()
        {
            Precondition();
            Assert.False(listProductsForRestockPO.IsRestockButtonEnabled());
        }

        [Fact]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void UC2_AF3_ModifyCart()
        {
            Precondition();
            listProductsForRestockPO.AddProductToCart(Name1);
            listProductsForRestockPO.AddProductToCart(Name2);
            Assert.True(listProductsForRestockPO.CheckCartHasProduct(Name1));
            Assert.True(listProductsForRestockPO.CheckCartHasProduct(Name2));

            listProductsForRestockPO.RemoveProductFromCart(Name1);
            Assert.False(listProductsForRestockPO.CheckCartHasProduct(Name1));
            Assert.True(listProductsForRestockPO.CheckCartHasProduct(Name2));
        }

        [Theory]
        [InlineData("", "123 Street", "juanito@uclm.es", "Credit Card", "2025-07-01", "The Email field is required.")]
        [InlineData("Manager Name", "", "juanito@uclm.es", "PayPal", "2025-07-01", "The DeliveryAddress field is required.")]
        [InlineData("Manager Name", "123 Street", "", "Cash", "", "The ExpectedDeliveryDate field is required.")]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void UC2_AF5_InvalidRestockForm(string name, string address, string email, string method, string date, string expectedError)
        {
            Precondition();
            listProductsForRestockPO.AddProductToCart(Name1);
            listProductsForRestockPO.AddProductToCart(Name2);
            listProductsForRestockPO.ProceedToRestock();

            var createRestockPO = new CreateRestockPageObject(_driver, _output);
            createRestockPO.WaitForPageToLoad();

            createRestockPO.FillForm(name, address, email, method, date);
            createRestockPO.SubmitRestock();

            Assert.Contains(expectedError, createRestockPO.GetValidationError());
        }

        [Theory]
        [InlineData("Manager Name", "123 Street", "juanito@uclm.es", "Credit Card", "2025-07-01")]
        [InlineData("Manager Name", "123 Street", "juanito@uclm.es", "Cash", "2025-07-01")]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void MainFlow_UC2(string name, string address, string email, string method, string date)
        {
            Precondition();
            listProductsForRestockPO.AddProductToCart(Name1);
            listProductsForRestockPO.AddProductToCart(Name2);
            listProductsForRestockPO.ProceedToRestock();

            var createRestockPO = new CreateRestockPageObject(_driver, _output);
            createRestockPO.WaitForPageToLoad();

            createRestockPO.FillForm(name, address, email, method, date);
            createRestockPO.SubmitRestock();

            Assert.True(createRestockPO.CheckConfirmationPage());
        }

        [Fact]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void UC2_AF6_ModifyRestockItems()
        {
            Precondition();
            listProductsForRestockPO.AddProductToCart(Name1);
            listProductsForRestockPO.AddProductToCart(Name2);
            listProductsForRestockPO.ProceedToRestock();

            var createRestockPO = new CreateRestockPageObject(_driver, _output);
            createRestockPO.ClickModifyRestockItems();

            Assert.True(listProductsForRestockPO.IsCartDataPersisted(Name1));
            Assert.True(listProductsForRestockPO.IsCartDataPersisted(Name2));
        }
    }
}
