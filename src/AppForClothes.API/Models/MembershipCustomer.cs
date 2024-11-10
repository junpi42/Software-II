
namespace AppForClothes.API.Models
{
    public class MembershipCustomer
    {

        public MembershipCustomer(int id, int applicationUserId, float accumulatedSpending, string status, float vipThreshold)
        {
            Id = id;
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


        public int Id { get; set; }
        public int ApplicationUserId { get; set; }
     
        public string Status { get; set; }
        

        public ICollection<Membership> MembershipPromotions { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is MembershipCustomer membership &&
                   Id == membership.Id &&
                   ApplicationUserId == membership.ApplicationUserId &&
                   
                   Status == membership.Status;
                   
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, ApplicationUserId, Status, Customer);
        }
    }
}
