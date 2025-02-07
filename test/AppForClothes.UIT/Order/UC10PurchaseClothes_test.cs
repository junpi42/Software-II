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
        private const string Category1 = "Camisetas";
        private const string Genre1 = "Male";
        private const string Size1 = "M";
        private const string Price1 = "9,99 $";
        private const string stock1 = "20";

        private const string Name2 = "WideJeans";
        private const string Category2 = "Pantalones";
        private const string Genre2 = "Female";
        private const string Size2 = "S";
        private const string Price2 = "10,99 $";
        private const string stock2 = "5";

        public UC2PurchaseClothes_test(ITestOutputHelper output) : base(output)
        {
            loginPagePO = new LoginPage(_driver, _output);
            listClothesForPurchasePO = new ListClothesForPurchasePageObject(_driver, _output);
        }

        /// <summary>
        /// Inicia sesión y accede a la página de productos.
        /// </summary>
        public void Precondition()
        {
            loginPagePO.Login("juanito@uclm.es", "Password1234%");
            loginPagePO.WaitForBeingVisible(By.Id("OrderClothes"));
            _driver.FindElement(By.Id("OrderClothes")).Click();
            loginPagePO.WaitForBeingVisible(By.ClassName("product-card")); // Espera a que se carguen las tarjetas en lugar de la tabla
        }

        /// <summary>
        /// Prueba la funcionalidad de filtrado de productos.
        /// </summary>
        [Theory]
        [InlineData(Name1, Category1, Genre1, Size1, Price1, stock1, "Male", "")]
        [InlineData(Name2, Category2, Genre2, Size2, Price2, stock2, "", "Pantalones")]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void AF1_FilterClothes_UC_2_UC_listProductForOrder(string name, string category, string genre, string size, string price, string stock, string filterGenre, string Type)
        {
            Precondition();
            listClothesForPurchasePO.SearchClothes(filterGenre, Type);
            List<string[]> expectedProducts = new List<string[]>
            {
                new string[] { name, category, genre, size, price, stock }
            };

            Assert.True(listClothesForPurchasePO.CheckListOfProducts(expectedProducts),
                $"El producto '{name}' con categoría '{category}', género '{genre}', tamaño '{size}', precio '{price}', y stock '{stock}' no se encontró después de aplicar el filtro.");
        }

        /// <summary>
        /// Prueba la funcionalidad de agregar y eliminar productos del carrito.
        /// </summary>
        [Fact]
        [Trait("TypeofTesting", "FunctionalTesting")]
        public void Add_RemoveItemFromCart()
        {
            // Precondición: Iniciar sesión y acceder a la página de productos
            Precondition();

            var testCases = new List<(string nombre, string categoria, string talla, string precio, string stock)>
            {
                (Name1, Category1, Size1, Price1, stock1)
            };

            foreach (var (nombre, categoria, talla, precio, stock) in testCases)
            {
                // Agregar producto al carrito
                listClothesForPurchasePO.AddItemToOrderCart(nombre, categoria, precio, talla);

                // Verificar si está en el carrito
                Assert.True(listClothesForPurchasePO.CheckOrderCart(new List<string[]>
                {
                    new string[] { nombre, categoria, talla, precio }
                }), $"El producto '{nombre}' no se encuentra en el carrito después de añadirlo.");

                // Eliminar producto del carrito
                listClothesForPurchasePO.RemoveItemFromOrderCart(nombre);

                // Verificación: El carrito debe estar vacío
                Assert.True(listClothesForPurchasePO.CheckOrderCart(new List<string[]>()),
                    $"El carrito no está vacío después de eliminar el producto '{nombre}'.");
            }
        }
    }
}
