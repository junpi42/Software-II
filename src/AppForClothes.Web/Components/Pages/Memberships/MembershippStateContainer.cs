using AppForClothes.Web.API;

namespace AppForClothes.Web.Components.Pages.Memberships
{
    public class MembershippStateContainer
    {
        public MembershipForCreateDTO Membership { get; set; } = new MembershipForCreateDTO();

        public MembershippStateContainer()
        {
            Membership = new MembershipForCreateDTO();
            Membership.MembershipCustomers = new List<MembershipCustomerDTO>();
        }

        public void Reset()
        {
            Membership = new MembershipForCreateDTO();
            Membership.MembershipCustomers = new List<MembershipCustomerDTO>();
        }

        public void AddUserToMembership(ApplicationUserForMembershipDTO user)
        {
            if (!Membership.MembershipCustomers.Any(mc => mc.UserID == user.Id))
            {
                Membership.MembershipCustomers.Add(new MembershipCustomerDTO()
                {
                  
                    
                });
            }
        }

        public void RemoveMembershipCustomerFromMembership(MembershipCustomerDTO membershipCustomer)
        {
            var customer = Membership.MembershipCustomers.FirstOrDefault(mc => mc.UserID == membershipCustomer.UserID);
            if (customer != null)
            {
                Membership.MembershipCustomers.Remove(customer);
            }
        }
    }
}
