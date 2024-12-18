using AppForClothes.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.UIT.Order
{
    public class ListClothesForPurchasePageObject : PageObject
    {
        
        private By inputGenre = By.Id("filterbyGenre");
        private By inputType = By.Id("filterbyProductType");
        private By searchButton = By.Id("searchButton");

        public ListClothesForPurchasePageObject(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }
        public void SearchClothes(string filterGenre, string filterType)
        {
            WaitForBeingVisible(inputGenre);
            _driver.FindElement(inputGenre).SendKeys(filterGenre);
            _driver.FindElement(inputType).SendKeys(filterType);
            _driver.FindElement(searchButton).Click();
        }
        public bool CheckListOfProducts(List<string[]> expectedProducts)
        {
            return CheckBodyTable(expectedProducts, By.Id("TableProducts"));
        }
    }
}
