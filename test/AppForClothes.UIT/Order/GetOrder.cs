using AppForClothes.UIT.Shared;
using OpenQA.Selenium;
using Xunit;
using Xunit.Abstractions;

namespace AppForClothes.UIT.Order
{
    public class UC2OrderDetails_test : AppForClothes4UIT
    {
        private readonly LoginPage loginPagePO;
        private readonly OrderDetailsPageObject orderDetailsPagePO;

        // Datos de prueba
        private const string OrderId1 = "123";
        private const string CustomerName1 = "John Doe";
        private const string TotalItems1 = "3";
        private const string TotalPrice1 = "29.99 €";
        private const string OrderDate1 = "01/01/2023";

        private const string OrderId2 = "456";
        private const string CustomerName2 = "Jane Smith";
        private const string TotalItems2 = "5";
        private const string TotalPrice2 = "49.99 €";
        private const string OrderDate2 = "02/02/2023";

        public UC2OrderDetails_test(ITestOutputHelper output) : base(output)
        {
            loginPagePO = new LoginPage(_driver, _output);
            orderDetailsPagePO = new OrderDetailsPageObject(_driver, _output);
        }

        /// <summary>
        /// Precondición: Iniciar sesión y navegar a la página de detalles de órdenes.
        /// </summary>
        public void Precondition()
        {
            loginPagePO.Login("junpi42@gmail.com", "JWWq-aDW-g75Hx-");
            loginPagePO.WaitForBeingVisible(By.Id("OrderDetail"));
            _driver.FindElement(By.Id("OrderDetail")).Click();
            loginPagePO.WaitForBeingVisible(By.Id("orders-table"));
        }

        [Theory]
        [InlineData(OrderId1, CustomerName1, TotalItems1, TotalPrice1, OrderDate1)]
        [InlineData(OrderId2, CustomerName2, TotalItems2, TotalPrice2, OrderDate2)]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void AF1_FilterOrders_UC_2_UC_documentoTestPlanPorDefinir(
            string orderId, string customerName, string totalItems, string totalPrice, string orderDate)
        {
            // Precondición
            Precondition();

            // Act: Filtrar por ID
            orderDetailsPagePO.FilterOrdersById(int.Parse(orderId));

            // Crear lista esperada de órdenes
            var expectedOrders = new List<string[]>
            {
                new string[] { orderId, customerName, totalItems, totalPrice, orderDate }
            };

            // Assert: Validar que la tabla contiene los resultados esperados
            Assert.True(orderDetailsPagePO.CheckOrdersTable(expectedOrders),
                $"La tabla de órdenes no contiene el pedido esperado con ID {orderId}.");
        }

        [Fact]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void AF2_FilterOrders_NoResults()
        {
            // Precondición
            Precondition();

            // Act: Filtrar por un ID inexistente
            int nonExistentOrderId = 9999;
            orderDetailsPagePO.FilterOrdersById(nonExistentOrderId);

            // Assert: Validar que aparece el mensaje "No orders found"
            Assert.True(orderDetailsPagePO.IsNoOrdersMessageDisplayed(),
                "No se mostró el mensaje 'No orders found' al filtrar por un ID inexistente.");
        }
    }
}
