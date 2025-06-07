using AppForClothes.UIT.Shared;

namespace AppForClothes.UIT.Order
{
    public class ListClothesForPurchasePageObject : PageObject
    {
        private By inputGenre = By.Id("filterbyGenre");
        private By inputType = By.Id("filterbyProductType");
        private By searchButton = By.Id("searchButton");
        private By productCards = By.ClassName("product-card"); 
        private By cartTable = By.Id("CartTable");

        public ListClothesForPurchasePageObject(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }


        public void SearchClothes(string filterGenre, string filterType)
        {
            // 1. Esperamos que aparezca el combo de género antes de interactuar
            WaitForBeingVisible(inputGenre);

            // 2. Ajustamos la lista según sea necesario
            if (!string.IsNullOrEmpty(filterGenre))
            {
                var genreDropdown = _driver.FindElement(inputGenre);
                new SelectElement(genreDropdown).SelectByText(filterGenre);
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].dispatchEvent(new Event('change'))", genreDropdown);
            }

            if (!string.IsNullOrEmpty(filterType))
            {
                _driver.FindElement(inputType).SendKeys(filterType);
            }

            // 3. Damos clic para filtrar
            _driver.FindElement(searchButton).Click();

            // 4. Esperamos a que aparezca EITHER el mensaje "NoProductsMessage" OR al menos un ".product-card".
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(driver =>
            {
                // ¿Existe mensaje "NoProductsMessage"?
                var noProdMsg = driver.FindElements(By.Id("NoProductsMessage")).FirstOrDefault();
                if (noProdMsg != null && noProdMsg.Displayed)
                {
                    // Sí, ya apareció el mensaje de que no hay productos
                    return true;
                }

                // ¿Existen product-cards?
                var cards = driver.FindElements(By.ClassName("product-card"));
                if (cards.Any() && cards.First().Displayed)
                {
                    // Sí, ya apareció al menos un producto
                    return true;
                }

                // No apareció ni el mensaje ni los productos; seguir esperando
                return false;
            });
        }



        public bool CheckListOfProducts(List<string[]> expectedProducts)
        {
            WaitForBeingVisible(productCards);
            var products = _driver.FindElements(productCards);

            foreach (string[] productData in expectedProducts)
            {
                string name = productData[0];
                string category = productData[1];
                string genre = productData[2];
                string size = productData[3];
                string price = productData[4];
                string stock = productData[5];

                bool productFound = products.Any(product =>
                    product.Text.Contains(name) &&
                    product.Text.Contains(category) &&
                    product.Text.Contains(genre) &&
                    product.Text.Contains(size) &&
                    product.Text.Contains(price) &&
                    product.Text.Contains(stock));

                if (!productFound)
                    return false;
            }
            return true;
        }


        
        public void AddItemToOrderCart(string name, string category, string price, string size)
        {
            WaitForBeingVisible(productCards); 

            var products = _driver.FindElements(productCards);

            foreach (var product in products)
            {
                var productText = product.Text;
                if (productText.Contains(name) && productText.Contains(category) && productText.Contains(price) && productText.Contains(size))
                {
                    var addButton = product.FindElement(By.XPath(".//button[contains(text(), 'Select')]"));
                    addButton.Click();
                    return;
                }
            }

            throw new Exception($"El producto '{name}' con categoría '{category}', precio '{price}', y talla '{size}' no se encontró.");
        }

        
        public void RemoveItemFromOrderCart(string productName)
        {
            WaitForBeingVisible(cartTable);

            var rows = _driver.FindElements(By.XPath("//table[@id='CartTable']/tbody/tr"));

            foreach (var row in rows)
            {
                if (row.Text.Contains(productName))
                {
                    var removeButton = row.FindElement(By.XPath(".//button[contains(@id, 'removeButton')]"));
                    removeButton.Click();
                    return;
                }
            }

            throw new Exception($"El producto '{productName}' no se encontró en el carrito.");
        }

  
        public bool CheckOrderCart(List<string[]> expectedProducts)
        {
            
            
                var emptyCartMessage = _driver.FindElements(By.XPath("//*[contains(text(), 'No items in the cart.')]"));
                if (expectedProducts.Count == 0 && emptyCartMessage.Count > 0)
                {
                    Console.WriteLine("El carrito está vacío, como se esperaba.");
                    return true;
                }

                
                if (expectedProducts.Count > 0)
                {
                    WaitForBeingVisible(cartTable);
                }

              
                var rows = _driver.FindElements(By.XPath("//table[@id='CartTable']/tbody/tr"));

                
                var productRows = rows.Where(row => !string.IsNullOrWhiteSpace(row.Text)).ToList();

                if (productRows.Count != expectedProducts.Count)
                {
                    Console.WriteLine($"Error: \n Expected number of rows:{expectedProducts.Count} \n Actual number of rows:{productRows.Count}");
                    return false;
                }

                foreach (string[] productData in expectedProducts)
                {
                    string name = productData[0];
                    string category = productData[1];
                    string size = productData[2];
                    string price = productData[3];

                    bool productFound = productRows.Any(row =>
                        row.Text.Contains(name) &&
                        row.Text.Contains(category) &&
                        row.Text.Contains(size) &&
                        row.Text.Contains(price));

                    if (!productFound)
                    {
                        Console.WriteLine($"Error: No se encontró el producto {name} en el carrito.");
                        return false;
                    }
                }

                return true;
            
           
        }

        public void GotoCheckOut()
        {
            
            WaitForBeingVisible(cartTable);

            var checkOutButton = _driver.FindElement(By.Id("CheckOut"));
            checkOutButton.Click();
            
            return;
        }

        public void GotoCart()
        {

            WaitForBeingVisible(cartTable);

            var checkOutButton = _driver.FindElement(By.Id("GotoCart"));
            checkOutButton.Click();

            return;
        }


    }
}
