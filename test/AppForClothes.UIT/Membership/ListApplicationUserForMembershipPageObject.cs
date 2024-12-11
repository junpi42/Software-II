using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppForClothes.UIT.Shared;

namespace AppForClothes.UIT.Membership
{
    
    public class ListApplicationUserForMembershipPageObject: PageObject
    {
        private By inputName = By.Id("inputName");
        private By inputType = By.Id("inputType");
        private By searchMembership = By.Id("searchMembership");

        public ListApplicationUserForMembershipPageObject(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }
        public void SearchMembership(string filterName, string filterType)
        {
            WaitForBeingVisible(inputType);
            _driver.FindElement(inputName).SendKeys(filterName);
            _driver.FindElement(inputType).SendKeys(filterType);
            _driver.FindElement(searchMembership).Click();

        }
        public bool CheckListOfMemberships(List<string[]> expectedMemberships)
        {
            return CheckBodyTable(expectedMemberships, By.Id("TableOfMemberships"));
        }
    }
}
