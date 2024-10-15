namespace AppForClothes.API.Models
{
    public class Promotion
    {
        public int PromotionId { get; set; }
        public string Name { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ICollection<MembershipPromotion> MembershipPromotions { get; set; }
    }
}
        
        public ICollection<Product> Products { get; set; }

        public Campaign Campaign
        {
            get => default;
                set
                {
                }
        }
    }

}
