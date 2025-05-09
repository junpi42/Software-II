using AppForClothes.UIT.Shared;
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
            Thread.Sleep(1000);
        }

        public void Precondition2()
        {
            Precondition();

            listClothesForPurchasePO.SearchClothes("", "");
            listClothesForPurchasePO.AddItemToOrderCart("Jomashirt", "T-Shirt", "9,99 $", "M");

            listClothesForPurchasePO.GotoCheckOut();

        }
        public void Precondition3()
        {
            Precondition();

            listClothesForPurchasePO.SearchClothes("", "");
            listClothesForPurchasePO.AddItemToOrderCart("Jomashirt", "T-Shirt", "9,99 $", "M");

            listClothesForPurchasePO.GotoCart();
            Thread.Sleep(2000);

        }

        [Theory]
        [InlineData(Name1, Category1, Genre1, Size1, Price1, stock1, "Male", "")]
        [InlineData(Name2, Category2, Genre2, Size2, Price2, stock2, "", "Jeans")]
        [InlineData(Name2, Category2, Genre2, Size2, Price2, stock2, "Male", "Jeans")]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void UC1_AF2_AF1_AF0_FilterClothes_4_5(
    string name,
    string category,
    string genre,
    string size,
    string price,
    string stock,
    string filterGenre,
    string type)
        {
            
            Precondition();

            
            listClothesForPurchasePO.SearchClothes(filterGenre, type);

            
            Thread.Sleep(3000);

            var noProductsMessage = _driver.FindElements(By.Id("NoProductsMessage")).FirstOrDefault();

            
            if (noProductsMessage != null)
            {
                
                Assert.Equal("No products available. Please try applying filters.", noProductsMessage.Text);

               
                return;
            }
            else
            {
                
                var productElements = _driver.FindElements(By.ClassName("product-card"));

                
                bool productFound = productElements.Any(p =>
                    p.Text.Contains(name) &&
                    p.Text.Contains(category) &&
                    p.Text.Contains(genre) &&
                    p.Text.Contains(size) &&
                    p.Text.Contains(price)
                );

                
                Assert.True(productFound,
                    $"El producto '{name}' con categoría '{category}', género '{genre}', tamaño '{size}', precio '{price}' y stock '{stock}' no se encontró después de aplicar el filtro.");
            }
        }


        [Fact]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void UC1_AF2_CheckoutButtonNotClickable_WhenCartEmpty()
        {
            
            Precondition();

            
            var buttons = _driver.FindElements(By.Id("CheckOut"));

            
            if (!buttons.Any())
            {
                Assert.Empty(buttons);
                return;
            }

            
            var checkout = buttons.First();
            Assert.False(checkout.Enabled,
                "El botón 'Proceed to Checkout' debería estar deshabilitado cuando el carrito está vacío.");
        }


        [Fact]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void UC1_AF3_ModifySelectedClothesFromProductPage_6()
        {
            Precondition();

            var testCases = new List<(string nombre, string categoria, string talla, string precio)>
            {
                (Name1, Category1, Size1, Price1)
            };

            foreach (var (nombre, categoria, talla, precio) in testCases)
            {
                listClothesForPurchasePO.AddItemToOrderCart(nombre, categoria, precio, talla);

                Assert.True(listClothesForPurchasePO.CheckOrderCart(new List<string[]>
                {
                    new string[] { nombre, categoria, talla, precio }
                }), $"El producto '{nombre}' no se encuentra en el carrito después de añadirlo.");

                Thread.Sleep(3000);

                listClothesForPurchasePO.RemoveItemFromOrderCart(nombre);

                Assert.True(listClothesForPurchasePO.CheckOrderCart(new List<string[]>()),
                    $"El carrito no está vacío después de eliminar el producto '{nombre}'.");
            }
        }


        [Theory]
        [InlineData("EmptyName", "", "Avenida España,12", "Credit Card", "", false, "The CustomerFullName field is required.")]
        [InlineData("invalidName", "John", "Avenida España,12", "Credit Card", "", false, "The field CustomerFullName must be a string with a minimum length of 5 and a maximum length of 50.")]
        [InlineData("NoComa", "John Smith", "Avenida España12", "Credit Card", "", false, "Address must be split by ','")]
        [InlineData("NoAddress", "John Smith", "", "Credit Card", "", false, "The DeliveryAddress field is required")]
        [InlineData("InvalidAddress", "John Smith", "Ave", "Credit Card", "", false, "The field DeliveryAddress must be a string with a minimum length of 10 and a maximum length of 50.")]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void UC1_AF5_ErrorMandatoryData_7_8_9_10(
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
                listClothesForPurchasePO.RemoveItemFromOrderCart(Name2);
                Thread.Sleep(2000);
                listClothesForPurchasePO.GotoCheckOut();
                createOrderPO.WaitForPageToLoad();
            }

            
            createOrderPO.ClickPlaceOrder();

            
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var errorElement = wait.Until(drv => drv.FindElement(By.CssSelector("li.validation-message")));
            Assert.Contains(expectedErrorMessage, errorElement.Text);
        }



        [Theory]
        [InlineData("John Smith", "Avenida España,12", "Credit Card")]
        [InlineData("John Smith", "Avenida España,12", "PayPal")]
        [InlineData("John Smith", "Avenida España,12", "Cash")]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void MainFlow_UC1_1_2_3(string nameSurname, string deliveryAddress, string paymentMethod)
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



        [Theory]
        [InlineData("Jomashirt", 2, 3, "29,97 $")]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void UC1_AF4_ModifySelectedClothes(string productName, int increments, int expectedQuantity, string expectedTotal)
        {
            
            Precondition3();


            for (int i = 0; i < increments; i++)
            {

                _driver.FindElement(By.Id($"Increase-{productName}")).Click();
                Thread.Sleep(500);
            }


            var row = _driver.FindElements(By.CssSelector($"tr[data-product='{productName}']")).FirstOrDefault();
            Assert.NotNull(row);


            var quantityText = row.FindElement(By.XPath(".//span")).Text;
            Assert.Equal(expectedQuantity.ToString(), quantityText);


            var totalPriceElement = _driver.FindElement(By.Id("TotalPrice"));
            Assert.Contains(expectedTotal, totalPriceElement.Text);


            _driver.FindElement(By.Id($"Remove-{productName}")).Click();
            Thread.Sleep(500);


            var cartBodyText = _driver.FindElement(By.CssSelector(".card-body")).Text;
            Assert.Contains("Your cart is empty.", cartBodyText);
        }

    } 
}
