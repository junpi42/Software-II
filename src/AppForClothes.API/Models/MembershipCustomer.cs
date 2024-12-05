
namespace AppForClothes.API.Models
{
    public class MembershipCustomer
    {

        public MembershipCustomer(int membershipCustomerId, string applicationUserId, float accumulatedSpending, string personalizedMessage)
        {
            MembershipCustomerId = membershipCustomerId;
            ApplicationUserId = applicationUserId;
            PersonalizedMessage= personalizedMessage;
            
            
        }

        public MembershipCustomer(string applicationUserId, string personalizedMessage)
        {
            ApplicationUserId = applicationUserId;
            PersonalizedMessage = personalizedMessage;
            
            
        }

        public MembershipCustomer(){}


        public int MembershipCustomerId { get; set; }
        public string ApplicationUserId { get; set; }
     
        

        public string PersonalizedMessage { get; set; }


        public Membership Membership { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

       
       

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
