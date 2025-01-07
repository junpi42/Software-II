using AppForClothes.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForClothes.UIT.Order
{
    public class OrderDetailsPageObject : PageObject
    {
        // Identificadores de los elementos de la página
        private By inputOrderId = By.Id("filterById");
        private By searchButton = By.Id("search-button");
        private By errorMessage = By.Id("error-message");
        private By loadingMessage = By.Id("loading-message");
        private By noOrdersMessage = By.Id("no-orders-message");
        private By ordersTable = By.Id("orders-table");

        public OrderDetailsPageObject(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        /// <summary>
        /// Precondición: Loguearse y navegar a la página de detalles de pedidos.
        /// </summary>
       
        /// <summary>
        /// Filtra las órdenes por ID.
        /// </summary>
        public void FilterOrdersById(int orderId)
        {
            WaitForBeingVisible(inputOrderId);
            _driver.FindElement(inputOrderId).Clear();
            _driver.FindElement(inputOrderId).SendKeys(orderId.ToString());
            _driver.FindElement(searchButton).Click();
        }

        /// <summary>
        /// Verifica si aparece un mensaje de error en la página.
        /// </summary>
        public bool IsErrorMessageDisplayed(string expectedMessage)
        {
            try
            {
                WaitForBeingVisible(errorMessage);
                string actualMessage = _driver.FindElement(errorMessage).Text.Trim();
                return actualMessage.Equals(expectedMessage, StringComparison.OrdinalIgnoreCase);
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        /// <summary>
        /// Verifica si aparece el mensaje de "Loading orders...".
        /// </summary>
        public bool IsLoadingMessageDisplayed()
        {
            try
            {
                WaitForBeingVisible(loadingMessage);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        /// <summary>
        /// Verifica si aparece el mensaje de "No orders found".
        /// </summary>
        public bool IsNoOrdersMessageDisplayed()
        {
            try
            {
                WaitForBeingVisible(noOrdersMessage);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        /// <summary>
        /// Verifica si la tabla de órdenes está visible.
        /// </summary>
        public bool IsOrdersTableVisible()
        {
            try
            {
                WaitForBeingVisible(ordersTable);
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        /// <summary>
        /// Verifica que el contenido de la tabla de órdenes sea correcto.
        /// </summary>
        public bool CheckOrdersTable(List<string[]> expectedOrders)
        {
            return CheckBodyTable(expectedOrders, ordersTable);
        }
    }
}
