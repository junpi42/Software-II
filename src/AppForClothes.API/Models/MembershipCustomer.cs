
namespace AppForClothes.API.Models
{
    public class MembershipCustomer
    {

        

        public MembershipCustomer(string applicationUserId, string personalizedMessage)
        {
            ApplicationUserId = applicationUserId;
            PersonalizedMessage = personalizedMessage;
            
            
        }

        public MembershipCustomer()
        {
        }
        public MembershipCustomer(int membershipId, string applicationUserId, string personalizedMessage)
        {
            MembershipId = membershipId;
            ApplicationUserId = applicationUserId;
            PersonalizedMessage = personalizedMessage;
        }

        public int MembershipCustomerId { get; set; }
        public string ApplicationUserId { get; set; }
     
        

        public string PersonalizedMessage { get; set; }


        public Membership Membership { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public int MembershipId { get; set; }


        public override bool Equals(object? obj)
        {
            return obj is MembershipCustomer membership &&
                   MembershipCustomerId == membership.MembershipCustomerId &&
                   ApplicationUserId == membership.ApplicationUserId &&
                   MembershipId == membership.MembershipId &&
                   PersonalizedMessage == membership.PersonalizedMessage;
                   
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(MembershipCustomerId, ApplicationUserId, ApplicationUser, PersonalizedMessage);
        }
    }
}
