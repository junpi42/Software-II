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
        private const string membershipName1 = "Juanito";
        private const string membershipType1 = "Silver";
        ListApplicationUserForMembershipPageObject listApplicationUserForMembershipPageObjectPO;

        public UC11MembershipApplicationUser_test(ITestOutputHelper output) : base(output)
        {
        }

        public void Precondition()
        {
            loginPagePO.Login("juanito@uclm.es", "Password1234%");
            loginPagePO.WaitForBeingVisible(By.Id("SearchMembership"));
            _driver.FindElement(By.Id("SearchMembership")).Click();

        }
        //[Theory]
        //[InlineData(membershipName1, membershipType1)]


        public void AF1_FilterMembershipByName(string expectedName, string expectedType, string filterName, string filterType)
        {
            Precondition();
            listApplicationUserForMembershipPageObjectPO.SearchMembership("Juanito", "");
            List<string[]> expectedMembership = new List<string[]>();
            expectedMembership.Add(new string[] { membershipName1, membershipType1 });
            Assert.True(listApplicationUserForMembershipPageObjectPO.CheckListOfMemberships(expectedMembership));
        }


        [Fact]
        public void AF1_FilterApplicationUserByName()
        {
            Precondition();
            listApplicationUserForMembershipPageObjectPO.SearchMembership("Juanito", "");
            List<string[]> expectedMembership = new List<string[]>();
            expectedMembership.Add(new string[] { membershipName1, membershipType1 });
        }
    


    [Fact]
        public void AF2_RemoveMbership_UC11_5()
        {
            Precondition();
            listApplicationUserForMembershipPageObjectPO.AddApplicationUserToMembership(membershipName1, membershipType1);
            listApplicationUserForMembershipPageObjectPO.RemoveMembership(membershipName1);
            listApplicationUserForMembershipPageObjectPO.CheckMembershipIsNotInMbership(membershipName1);
        }


    }
}
