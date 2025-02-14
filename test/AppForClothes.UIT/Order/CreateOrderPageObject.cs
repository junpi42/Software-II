using AppForClothes.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;
using System;

namespace AppForClothes.UIT.Order
{
    public class CreateOrderPageObject : PageObject
    {
        
        private By nameSurnameInput = By.Id("NameSurname");
        private By deliveryAddressInput = By.Id("DeliveryAddress");
        private By emailInput = By.Id("Email");
        private By paymentMethodSelect = By.Id("PaymentMethod");
        private By placeOrderButton = By.Id("SubmitOrder");
        private By modifyProductsButton = By.Id("ModifyProducts");
        private By orderDetailTable = By.Id("TableOfOrderItems");

        public CreateOrderPageObject(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        
        public void WaitForPageToLoad()
        {
            WaitForBeingVisible(placeOrderButton);
        }

       
        public void FillNameSurname(string nameSurname)
        {
            var element = _driver.FindElement(nameSurnameInput);
            element.Clear();
            element.SendKeys(nameSurname);
        }

       
        public void FillDeliveryAddress(string address)
        {
            var element = _driver.FindElement(deliveryAddressInput);
            element.Clear();
            element.SendKeys(address);
        }

       
        public string GetEmail()
        {
            return _driver.FindElement(emailInput).GetAttribute("value");
        }

     
        public void SelectPaymentMethod(string method)
        {
            var selectElement = new SelectElement(_driver.FindElement(paymentMethodSelect));
            selectElement.SelectByText(method);
            // Forzar el disparo del evento change, si es necesario
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].dispatchEvent(new Event('change'));", _driver.FindElement(paymentMethodSelect));
        }

      
        public bool CheckOrderDetailsAreDisplayed()
        {
            try
            {
                WaitForBeingVisible(orderDetailTable);
                var table = _driver.FindElement(orderDetailTable);
                return table.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

       
        public void ClickPlaceOrder()
        {
            _driver.FindElement(placeOrderButton).Click();
        }

        public void ClickModifyProducts()
        {
            _driver.FindElement(modifyProductsButton).Click();
        }
    }
}
