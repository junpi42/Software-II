using AppForClothes.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForClothes.UIT.Order
{
    public class ListClothesForPurchasePageObject : PageObject
    {
        private By inputGenre = By.Id("filterbyGenre");
        private By inputType = By.Id("filterbyProductType");
        private By searchButton = By.Id("searchButton");
        private By cartButton = By.Id("cartButton");
        private By productCards = By.ClassName("product-card"); // Cambio de TableProducts a tarjetas
        private By cartTable = By.Id("CartTable");
        private By removeButton = By.Id("removeButton");

        public ListClothesForPurchasePageObject(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        /// <summary>
        /// Filters clothes by genre and product type.
        /// </summary>
        public void SearchClothes(string filterGenre, string filterType)
        {
            WaitForBeingVisible(inputGenre);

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

            _driver.FindElement(searchButton).Click();
            WaitForBeingVisible(productCards);
        }

        /// <summary>
        /// Verifies the list of products matches the expected data.
        /// </summary>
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


        /// <summary>
        /// Adds a product to the order cart by matching its details.
        /// </summary>
        public void AddItemToOrderCart(string name, string category, string price, string size)
        {
            WaitForBeingVisible(productCards); // Espera a que se carguen las tarjetas

            var products = _driver.FindElements(productCards); // Encuentra todas las tarjetas de productos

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

        /// <summary>
        /// Removes a product from the order cart by matching its name.
        /// </summary>
        public void RemoveItemFromOrderCart(string productName)
        {
            WaitForBeingVisible(cartTable); // Asegura que la tabla del carrito sea visible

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

        /// <summary>
        /// Checks the order cart matches the expected products.
        /// </summary>
        public bool CheckOrderCart(List<string[]> expectedProducts)
        {
            try
            {
                // Verificar si el carrito está vacío
                var emptyCartMessage = _driver.FindElements(By.XPath("//*[contains(text(), 'No items in the cart.')]"));
                if (expectedProducts.Count == 0 && emptyCartMessage.Count > 0)
                {
                    Console.WriteLine("El carrito está vacío, como se esperaba.");
                    return true;
                }

                // Esperar solo si el carrito NO está vacío
                if (expectedProducts.Count > 0)
                {
                    WaitForBeingVisible(cartTable);
                }

                // Obtener las filas del carrito
                var rows = _driver.FindElements(By.XPath("//table[@id='CartTable']/tbody/tr"));

                // Filtrar filas vacías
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
            catch (NoSuchElementException)
            {
                // Si no encuentra la tabla del carrito, significa que está vacía
                if (expectedProducts.Count == 0)
                {
                    Console.WriteLine("No se encontró 'CartTable', lo que indica que el carrito está vacío. Esto es correcto.");
                    return true;
                }

                Console.WriteLine("Error: Se esperaba encontrar productos en el carrito, pero 'CartTable' no está presente.");
                return false;
            }
        }

    }
}
