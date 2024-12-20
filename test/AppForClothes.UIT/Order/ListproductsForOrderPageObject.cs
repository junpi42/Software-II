
    using AppForClothes.UIT.Shared;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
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
            private By cartButton = By.Id("cart");
            private By tableProducts = By.Id("TableProducts");
            private By cartTable = By.Id("CartTable");

            public ListClothesForPurchasePageObject(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
            {
            }

            /// <summary>
            /// Filters clothes by genre and product type.
            /// </summary>
            public void SearchClothes(string filterGenre, string filterType)
            {
                WaitForBeingVisible(inputGenre);
                _driver.FindElement(inputGenre).SendKeys(filterGenre);
                _driver.FindElement(inputType).SendKeys(filterType);
                _driver.FindElement(searchButton).Click();
            }

            /// <summary>
            /// Verifies the list of products matches the expected data.
            /// </summary>
            public bool CheckListOfProducts(List<string[]> expectedProducts)
            {
                return CheckBodyTable(expectedProducts, tableProducts);
            }

            /// <summary>
            /// Ensures the order cart is visible.
            /// </summary>
            public void EnsureOrderCartIsVisible()
            {
                var cartToggleButton = _driver.FindElement(cartButton);

                if (cartToggleButton.Text.Contains("Show Order Cart"))
                {
                    cartToggleButton.Click();
                }

                WaitForBeingVisible(cartTable);
            }

            /// <summary>
            /// Adds a product to the order cart by matching its details.
            /// </summary>
            public void AddItemToOrderCart(string name, string category, string price, string size)
            {
                WaitForBeingVisible(tableProducts);

                var rows = _driver.FindElements(By.XPath("//table[@id='TableProducts']/tbody/tr"));

                foreach (var row in rows)
                {
                    var cells = row.FindElements(By.TagName("td"));

                    if (cells.Count >= 5)
                    {
                        string cellName = cells[0].Text.Trim();
                        string cellCategory = cells[1].Text.Trim();
                        string cellGenre = cells[2].Text.Trim(); // Optional: if genre is relevant
                        string cellSize = cells[3].Text.Trim();
                        string cellPrice = cells[4].Text.Trim();

                        if (cellName.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                            cellCategory.Equals(category, StringComparison.OrdinalIgnoreCase) &&
                            cellPrice.Equals(price, StringComparison.OrdinalIgnoreCase) &&
                            cellSize.Equals(size, StringComparison.OrdinalIgnoreCase))
                        {
                            var addButton = row.FindElement(By.XPath(".//button[contains(text(), 'Select')]"));
                            addButton.Click();
                            return;
                        }
                    }
                }

                throw new Exception($"El producto '{name}' con categoría '{category}', precio '{price}', y talla '{size}' no se encontró en la tabla. Verifica los datos ingresados o la estructura de la tabla.");
            }

            /// <summary>
            /// Removes a product from the order cart by matching its name.
            /// </summary>
            public void RemoveItemFromOrderCart(string productName)
            {
                EnsureOrderCartIsVisible();

                try
                {
                    WaitForBeingVisible(By.XPath("//table[@id='CartTable']/tbody/tr"));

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
                catch (WebDriverTimeoutException ex)
                {
                    throw new WebDriverTimeoutException($"Error al intentar localizar el carrito. Asegúrate de que el elemento con ID 'CartTable' esté visible en la página. Detalles: {ex.Message}");
                }
            }

        /// <summary>
        /// Checks the order cart matches the expected products.
        /// </summary>
        public bool CheckOrderCart(List<string[]> expectedProducts)
        {
            // Si se esperan 0 productos, verifica que aparezca el texto "No items in the cart." 
            // en lugar de la tabla.
            if (expectedProducts.Count == 0)
            {
                var emptyCartMessage = _driver.FindElements(By.XPath("//*[contains(text(), 'No items in the cart.')]"));
                if (emptyCartMessage.Count > 0)
                {
                    return true;
                }
                else
                {
                    // Si no encontramos el mensaje, significa que algo no va como esperamos.
                    return false;
                }
            }

            // Caso contrario, se espera la tabla
            try
            {
                return CheckBodyTable(expectedProducts, cartTable);
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new WebDriverTimeoutException($"Error al verificar el carrito. Asegúrate de que el elemento con ID 'CartTable' esté visible. Detalles: {ex.Message}");
            }
        }
    }
    }


