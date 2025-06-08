using AppForClothes.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace AppForClothes.UIT.Restock
{
    public class CreateRestockPageObject : PageObject
    {
        private By nameInput = By.Id("NameSurname");
        private By addressInput = By.Id("DeliveryAddress");
        private By emailInput = By.Id("Email");
        private By paymentMethodSelect = By.Id("PaymentMethod");
        private By deliveryDateInput = By.Id("ExpectedDeliveryDate");
        private By restockButton = By.Id("SubmitOrder");
        private By modifyProductsButton = By.Id("ModifyProducts");

        public CreateRestockPageObject(IWebDriver driver, ITestOutputHelper output) : base(driver, output) { }

        public void WaitForPageToLoad()
        {
            WaitForBeingVisible(restockButton);
        }

        public void FillForm(string name, string address, string email, string method, string date)
        {
            if (!string.IsNullOrEmpty(name))
            {
                var el = _driver.FindElement(nameInput);
                el.Clear();
                el.SendKeys(name);
            }

            if (!string.IsNullOrEmpty(address))
            {
                var el = _driver.FindElement(addressInput);
                el.Clear();
                el.SendKeys(address);
            }

            if (!string.IsNullOrEmpty(email))
            {
                var el = _driver.FindElement(emailInput);
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].removeAttribute('readonly');", el);
                el.Clear();
                el.SendKeys(email);
            }

            if (!string.IsNullOrEmpty(method))
            {
                var selectElement = new SelectElement(_driver.FindElement(paymentMethodSelect));
                selectElement.SelectByText(method);
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].dispatchEvent(new Event('change'));", _driver.FindElement(paymentMethodSelect));
            }

            if (!string.IsNullOrEmpty(date))
            {
                InputDateInDatePicker(deliveryDateInput, DateTime.Parse(date));
            }
        }

        public void SubmitRestock()
        {
            _driver.FindElement(restockButton).Click();
        }

        public string GetValidationError()
        {
            var error = _driver.FindElements(By.CssSelector("li.validation-message")).FirstOrDefault();
            return error != null ? error.Text : "";
        }

        public void ClickModifyRestockItems()
        {
            _driver.FindElement(modifyProductsButton).Click();
        }

        public bool CheckConfirmationPage()
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            return wait.Until(drv => drv.Url.Contains("/restocks/confirmation"));
        }
    }
}
