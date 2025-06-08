using AppForClothes.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace AppForClothes.UIT.Restock
{
    public class ListProductsForRestockPageObject : PageObject
    {
        private By quantityInput = By.Id("filterByQuantity");
        private By supplierInput = By.Id("filterBySupplier");
        private By searchButton = By.Id("searchButton");
        private By productCards = By.ClassName("product-card");
        private By cartTable = By.Id("CartTable");
        private By restockButton = By.Id("CheckOut");

        public ListProductsForRestockPageObject(IWebDriver driver, ITestOutputHelper output) : base(driver, output) { }

        public void WaitForPageToLoad()
        {
            WaitForBeingVisible(searchButton);
        }

        public void ApplyFilters(string quantity, string supplier)
        {
            if (!string.IsNullOrEmpty(quantity)) {
                _driver.FindElement(quantityInput).Clear();
                _driver.FindElement(quantityInput).SendKeys(quantity);
            }


            if (!string.IsNullOrEmpty(supplier))
            {
                _driver.FindElement(supplierInput).Clear();
                _driver.FindElement(supplierInput).SendKeys(supplier);
            }


            _driver.FindElement(searchButton).Click();
            Thread.Sleep(1000);
        }

        public bool IsNoProductsMessageDisplayed()
        {
            var message = _driver.FindElements(By.Id("NoProductsMessage")).FirstOrDefault();
            return message != null && message.Displayed;
        }

        public List<IWebElement> GetDisplayedProducts()
        {
            return _driver.FindElements(productCards).ToList();
        }

        public void AddProductToCart(string productName)
        {
            var cards = _driver.FindElements(productCards);
            foreach (var card in cards)
            {
                if (card.Text.Contains(productName))
                {
                    card.FindElement(By.XPath(".//button[contains(text(), 'Select')]")).Click();
                    return;
                }
            }
        }

        public void RemoveProductFromCart(string productName)
        {
            var rows = _driver.FindElements(By.XPath("//table[@id='CartTable']/tbody/tr"));
            foreach (var row in rows)
            {
                if (row.Text.Contains(productName))
                {
                    row.FindElement(By.XPath($".//button[contains(@id, 'Remove-{productName}')]")).Click();
                    return;
                }
            }
        }

        public bool CheckCartHasProduct(string productName)
        {
            var rows = _driver.FindElements(By.XPath("//table[@id='CartTable']/tbody/tr"));
            return rows.Any(row => row.Text.Contains(productName));
        }

        public void ProceedToRestock()
        {
            _driver.FindElement(restockButton).Click();
        }

        public bool IsRestockButtonEnabled()
        {
            return _driver.FindElement(restockButton).Enabled;
        }

        public bool IsCartDataPersisted(string productName)
        {
            WaitForBeingVisible(cartTable);
            var rows = _driver.FindElements(By.XPath("//table[@id='CartTable']/tbody/tr"));
            return rows.Any(row => row.Text.Contains(productName));
        }
    }
}
