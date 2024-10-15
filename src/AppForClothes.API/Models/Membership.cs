namespace AppForClothes.API.Models
{
    public class Membership
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public float AccumulatedSpending { get; set; }
        public string Status { get; set; }
        public float VipThreshold { get; set; }

        public ICollection<MembershipPromotion> MembershipPromotions { get; set; }
        public Customer Customer { get; set; }


    }
}
