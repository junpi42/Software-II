
namespace AppForClothes.API.Models
{
    public class MembershipCustomer
    {

        public MembershipCustomer(int id, int customerId, float accumulatedSpending, string status, float vipThreshold)
        {
            Id = id;
            CustomerId = customerId;
            
            Status = status;
            
        }

        public MembershipCustomer(int customerId, float accumulatedSpending, string status, float vipThreshold)
        {
            CustomerId = customerId;
            
            Status = status;
            
        }

        public MembershipCustomer()
        {
        }


        public int Id { get; set; }
        public int CustomerId { get; set; }
     
        public string Status { get; set; }
        

        public ICollection<Membership> MembershipPromotions { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is MembershipCustomer membership &&
                   Id == membership.Id &&
                   CustomerId == membership.CustomerId &&
                   
                   Status == membership.Status;
                   
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, CustomerId, AccumulatedSpending, Status, VipThreshold, Customer);
        }
    }
}
