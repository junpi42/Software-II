
namespace AppForClothes.API.Models
{
    public class MembershipCustomer
    {

        public MembershipCustomer(int membershipCustomerId, int applicationUserId, float accumulatedSpending, string status, float vipThreshold, string personalizedMessage)
        {
            MembershipCustomerId = membershipCustomerId;
            ApplicationUserId = applicationUserId;
            PersonalizedMessage= personalizedMessage;
            Status = status;
            
        }

        public MembershipCustomer(int applicationUserId, string status, string personalizedMessage)
        {
            ApplicationUserId = applicationUserId;
            PersonalizedMessage = personalizedMessage;
            
            Status = status;
            
        }

        public MembershipCustomer()
        {
        }


        public int MembershipCustomerId { get; set; }
        public int ApplicationUserId { get; set; }
     
        public string Status { get; set; }

        public string PersonalizedMessage { get; set; }


        public Membership Membership { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

       

        public override bool Equals(object? obj)
        {
            return obj is MembershipCustomer membership &&
                   MembershipCustomerId == membership.MembershipCustomerId &&
                   ApplicationUserId == membership.ApplicationUserId &&
                   PersonalizedMessage == membership.PersonalizedMessage &&
                   Status == membership.Status;
                   
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(MembershipCustomerId, ApplicationUserId, Status, ApplicationUser, PersonalizedMessage);
        }
    }
}
