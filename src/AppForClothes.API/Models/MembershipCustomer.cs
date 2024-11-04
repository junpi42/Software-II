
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
            VipThreshold = vipThreshold;
        }

        public MembershipCustomer(int customerId, float accumulatedSpending, string status, float vipThreshold)
        {
            CustomerId = customerId;
            AccumulatedSpending = accumulatedSpending;
            Status = status;
            VipThreshold = vipThreshold;
        }

        public MembershipCustomer()
        {
        }


        public int Id { get; set; }
        public int CustomerId { get; set; }
        public float AccumulatedSpending { get; set; }
        public string Status { get; set; }
        public float VipThreshold { get; set; }

        public ICollection<Membership> MembershipPromotions { get; set; }
        public Customer Customer { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is MembershipCustomer membership &&
                   Id == membership.Id &&
                   CustomerId == membership.CustomerId &&
                   AccumulatedSpending == membership.AccumulatedSpending &&
                   Status == membership.Status &&
                   VipThreshold == membership.VipThreshold;
                   
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, CustomerId, AccumulatedSpending, Status, VipThreshold, Customer);
        }
    }
}
