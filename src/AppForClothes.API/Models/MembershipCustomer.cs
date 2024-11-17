
namespace AppForClothes.API.Models
{
    public class MembershipCustomer
    {

        public MembershipCustomer(int membershipCustomerId, int applicationUserId, float accumulatedSpending, string personalizedMessage)
        {
            MembershipCustomerId = membershipCustomerId;
            ApplicationUserId = applicationUserId;
            PersonalizedMessage= personalizedMessage;
            
            
        }

        public MembershipCustomer(int applicationUserId, string personalizedMessage)
        {
            ApplicationUserId = applicationUserId;
            PersonalizedMessage = personalizedMessage;
            
            
        }

        public MembershipCustomer()
        {
        }


        public int MembershipCustomerId { get; set; }
        public int ApplicationUserId { get; set; }
     
        

        public string PersonalizedMessage { get; set; }


        public Membership Membership { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public ICollection<Membership> MembershipPromotions { get; set; }
        public Customer Customer { get; set; }
       

        public override bool Equals(object? obj)
        {
            return obj is MembershipCustomer membership &&
                   MembershipCustomerId == membership.MembershipCustomerId &&
                   ApplicationUserId == membership.ApplicationUserId &&
                   PersonalizedMessage == membership.PersonalizedMessage;
                   
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(MembershipCustomerId, ApplicationUserId, ApplicationUser, PersonalizedMessage);
        }
    }
}
