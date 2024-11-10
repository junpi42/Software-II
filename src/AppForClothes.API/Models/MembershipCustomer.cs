
namespace AppForClothes.API.Models
{
    public class MembershipCustomer
    {

        public MembershipCustomer(int id, int customerId, float accumulatedSpending, string status, float vipThreshold)
        {
            Id = id;
            CustomerId = customerId;
            AccumulatedSpending = accumulatedSpending;
            Status = status;
            
        }

        public MembershipCustomer(int customerId, float accumulatedSpending, string status, float vipThreshold)
        {
            CustomerId = customerId;
            AccumulatedSpending = accumulatedSpending;
            Status = status;
           
        }

        public MembershipCustomer()
        {
        }


        public int Id { get; set; }
        public string Status { get; set; }
       

        public ICollection<Membership> MembershipPromotions { get; set; }
        public Customer Customer { get; set; }


        public override bool Equals(object? obj)
        {
            return obj is MembershipCustomer membership &&
                   Id == membership.Id &&
                   CustomerId == membership.CustomerId &&
                   AccumulatedSpending == membership.AccumulatedSpending &&
                   Status == membership.Status &&
                   
                   
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, CustomerId, AccumulatedSpending, Status, VipThreshold, Customer);
        }
    }
}
