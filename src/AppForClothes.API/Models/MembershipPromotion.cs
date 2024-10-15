namespace AppForClothes.API.Models
{
    public class MembershipPromotion
    {
        public int MembershipId { get; set; }
        public Membership Membership { get; set; }

        public int PromotionId { get; set; }
        public Promotion Promotion { get; set; }
    }
}
