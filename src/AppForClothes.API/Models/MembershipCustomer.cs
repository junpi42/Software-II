
namespace AppForClothes.API.Models
{
    public class MembershipCustomer
    {

        public MembershipCustomer(int membershipCustomerId, int applicationUserId, float accumulatedSpending, string status, float vipThreshold)
        {
            MembershipCustomerId = membershipCustomerId;
            ApplicationUserId = applicationUserId;
            
            Status = status;
            
        }

        public MembershipCustomer(int applicationUserId, float accumulatedSpending, string status, float vipThreshold)
        {
            ApplicationUserId = applicationUserId;
            
            Status = status;
            
        }

        public MembershipCustomer()
        {
        }


        public int MembershipCustomerId { get; set; }
        public int ApplicationUserId { get; set; }
     
        public string Status { get; set; }
        

        public ICollection<Membership> Memberships { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

       

        public override bool Equals(object? obj)
        {
            return obj is MembershipCustomer membership &&
                   MembershipCustomerId == membership.MembershipCustomerId &&
                   ApplicationUserId == membership.ApplicationUserId &&
                   
                   Status == membership.Status;
                   
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(MembershipCustomerId, ApplicationUserId, Status, ApplicationUser);
        }
    }
}
