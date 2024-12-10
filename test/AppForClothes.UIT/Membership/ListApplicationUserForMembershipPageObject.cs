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
        private By inputNmae = By.Id("Name");
        private By inputEmail = By.Id("Email");
    }
}
