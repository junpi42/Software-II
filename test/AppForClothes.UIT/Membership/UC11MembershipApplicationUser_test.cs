using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppForClothes.UIT;
using AppForClothes.UIT.Shared;

namespace AppForClothes.UIT.Membership 
{
    public class UC11MembershipApplicationUser_test : AppForClothes4UIT
    {
        LoginPage loginPagePO;
        ListApplicationUserForMembershipPageObject listApplicationUserForMembershipPageObjectPO;

        public UC11MembershipApplicationUser_test(ITestOutputHelper output) : base(output)
        {
        }

        public void Precondition()
        {
            loginPagePO.Login("juanito@uclm.es", "Password1234%");
            loginPagePO.WaitForBeingVisible(By.Id("SelectMembership"));
            _driver.FindElement(By.Id("SelectMembership")).Click();

        }


        [Fact]
        public void AF1_FilterApplicationUserByName()
        {
            Precondition();
            listApplicationUserForMembershipPageObjectPO.SearchMembership("Juanito", "");
            List<string[]> expectedMembership = new List<string[]>();
            expectedMembership.Add(new string[] { membershipName1, membershipType1 });
        }
    }


}
