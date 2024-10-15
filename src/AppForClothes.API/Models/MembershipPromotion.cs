
namespace AppForClothes.API.Models
{
    public class MembershipPromotion
    {
        public MembershipPromotion(int membershipId, Membership membership, int promotionId, Promotion promotion)
        {
            MembershipId = membershipId;
            Membership = membership;
            PromotionId = promotionId;
            Promotion = promotion;
        }

       

        public MembershipPromotion()
        {
        }

        public int MembershipId { get; set; }
        public Membership Membership { get; set; }

        public int PromotionId { get; set; }
        public Promotion Promotion { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is MembershipPromotion promotion &&
                   MembershipId == promotion.MembershipId &&
                   EqualityComparer<Membership>.Default.Equals(Membership, promotion.Membership) &&
                   PromotionId == promotion.PromotionId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(MembershipId, Membership, PromotionId, Promotion);
        }
    }
}
