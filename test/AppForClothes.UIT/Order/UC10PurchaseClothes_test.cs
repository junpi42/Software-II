using AppForClothes.UIT.Shared;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
using OpenQA.Selenium;

namespace AppForClothes.UIT.Order
{
    public class UC2PurchaseClothes_test : AppForClothes4UIT
    {
        LoginPage loginPagePO;
        ListClothesForPurchasePageObject listClothesForPurchasePO;

        private const string Name1 = "Jomashirt";
        private const string Category1 = "T-Shirt";
        private const string Genre1 = "Male";
        private const string Size1 = "M";
        private const string Price1 = "9,99 $";
        private const string stock1 = "20";

        private const string Name2 = "WideJeans";
        private const string Category2 = "Jeans";
        private const string Genre2 = "Female";
        private const string Size2 = "S";
        private const string Price2 = "10,99 $";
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
            loginPagePO.WaitForBeingVisible(By.ClassName("product-card"));
        }

        public void Precondition2()
        {
            Precondition();
            
            listClothesForPurchasePO.SearchClothes("", "");
            listClothesForPurchasePO.AddItemToOrderCart("WideJeans", "Jeans", "10,99 $", "S");
            
            listClothesForPurchasePO.GotoCheckOut();

        }

        [Theory]
        [InlineData(Name1, Category1, Genre1, Size1, Price1, stock1, "Male", "")]
        [InlineData(Name2, Category2, Genre2, Size2, Price2, stock2, "", "Jeans")]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void AF1_FilterClothes_UC_2_UC_listProductForOrder(string name, string category, string genre, string size, string price, string stock, string filterGenre, string Type)
        {
            Precondition();
            listClothesForPurchasePO.SearchClothes(filterGenre, Type);

            Thread.Sleep(3000);

            
            var productElements = _driver.FindElements(By.ClassName("product-card"));
            bool productFound = productElements.Any(p => p.Text.Contains(name) &&
                                                         p.Text.Contains(category) &&
                                                         p.Text.Contains(genre) &&
                                                         p.Text.Contains(size) &&
                                                         p.Text.Contains(price));


            Assert.True(productFound, $"El producto '{name}' con categoría '{category}', género '{genre}', tamaño '{size}', precio '{price}', y stock '{stock}' no se encontró después de aplicar el filtro.");
        }



    
        [Fact]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void Add_RemoveItemFromCart()
        {
            
            Precondition();
            

            var testCases = new List<(string nombre, string categoria, string talla, string precio, string stock)>
            {
                (Name1, Category1, Size1, Price1, stock1)
            };

            foreach (var (nombre, categoria, talla, precio, stock) in testCases)
            {
                
                listClothesForPurchasePO.AddItemToOrderCart(nombre, categoria, precio, talla);

                
                Assert.True(listClothesForPurchasePO.CheckOrderCart(new List<string[]>
                {
                    new string[] { nombre, categoria, talla, precio }
                }), $"El producto '{nombre}' no se encuentra en el carrito después de añadirlo.");

                Thread.Sleep(2000);
                
                listClothesForPurchasePO.RemoveItemFromOrderCart(nombre);

                
                Assert.True(listClothesForPurchasePO.CheckOrderCart(new List<string[]>()),
                    $"El carrito no está vacío después de eliminar el producto '{nombre}'.");
            }
        }

        [Theory]
        [InlineData("invalidName", "John", "Avenida España,12", "Credit Card", "", false, "The field CustomerFullName must be a string with a minimum length of 5 and a maximum length of 50.")]
        [InlineData("NoComa","John Smith", "Avenida España12", "Credit Card", "", false, "Address must be split by ','")]
        [InlineData("NoAddress", "John Smith", "", "Credit Card", "", false, "The DeliveryAddress field is required")]
        [InlineData("InvalidAddress", "John Smith", "Ave", "Credit Card", "", false, "The field DeliveryAddress must be a string with a minimum length of 10 and a maximum length of 50.")]

        [Trait("TypeofTesting", "FunctionalTesting")]
        public void CreateOrder_WithInvalidData_ShowsValidationError(
        string invalidCase,
        string nameSurname,
        string deliveryAddress,
        string paymentMethod,
        string emailOverride,
        bool emptyCart,
        string expectedErrorMessage)
            {
                
                Precondition2();

                var createOrderPO = new CreateOrderPageObject(_driver, _output);
                createOrderPO.WaitForPageToLoad();


                createOrderPO.FillNameSurname(nameSurname);
                createOrderPO.FillDeliveryAddress(deliveryAddress);

                if (!string.IsNullOrEmpty(emailOverride))
                {
                    var emailElement = _driver.FindElement(By.Id("Email"));
                    ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].removeAttribute('readonly');", emailElement);
                    emailElement.Clear();
                    emailElement.SendKeys(emailOverride);
                }


                createOrderPO.SelectPaymentMethod(paymentMethod);
                if (emptyCart)
                {
                    createOrderPO.ClickModifyProducts();
                    listClothesForPurchasePO.RemoveItemFromOrderCart("WideJeans");
                    Thread.Sleep(2000);
                    listClothesForPurchasePO.GotoCheckOut();
                    createOrderPO.WaitForPageToLoad();
                }


            createOrderPO.ClickPlaceOrder();
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var errorElement = wait.Until(drv => drv.FindElement(By.CssSelector("li.validation-message")));
            Assert.Contains(expectedErrorMessage, errorElement.Text);
        }


        [Theory]
        [InlineData("John Smith", "Avenida España,12", "Credit Card")]
        [InlineData("John Smith", "Avenida España,12", "PayPal")]
        [InlineData("John Smith", "Avenida España,12", "Cash")]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void MainFlow_UC1(string nameSurname, string deliveryAddress, string paymentMethod)
        {
            
            Precondition2();

            
            var createOrderPO = new CreateOrderPageObject(_driver, _output);

            createOrderPO.WaitForPageToLoad(); 

            createOrderPO.FillNameSurname(nameSurname);

            createOrderPO.FillDeliveryAddress(deliveryAddress);
 
            createOrderPO.SelectPaymentMethod(paymentMethod);
 
            createOrderPO.ClickPlaceOrder();
 
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            bool navigated = wait.Until(drv => drv.Url.Contains("/orders/confirmation/"));

            Assert.True(navigated, "Tras enviar el pedido, la aplicación no redirigió a la página de confirmación como se esperaba.");
        }
    }
}
