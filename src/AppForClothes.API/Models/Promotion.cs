using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using System.Text;

namespace AppForClothes.API.Models
{
    public class Promotion
    {
        public Promotion() { }

        public Promotion(int promotionId, string name, decimal? discountAmount, decimal? discountPercentage, DateTime startDate, DateTime endDate, ICollection<Product> product)
        {
            PromotionId = promotionId;
            Name = name;
            DiscountAmount = discountAmount;
            DiscountPercentage = discountPercentage;
            StartDate = startDate;
            EndDate = endDate;
            Product = product;
        }

        public Promotion(string name, decimal? discountAmount, decimal? discountPercentage, DateTime startDate, DateTime endDate, ICollection<Product> product)
        {
            Name = name;
            DiscountAmount = discountAmount;
            DiscountPercentage = discountPercentage;
            StartDate = startDate;
            EndDate = endDate;
            Product = product;
        }

        public int PromotionId { get; set; }
        public string Name { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ICollection<MembershipPromotion> MembershipPromotions { get; set; }
        public ICollection<Product> Product { get; set; }
        public Campaign Campaign { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var other = (Promotion)obj;

            return PromotionId == other.PromotionId &&
                   Name == other.Name &&
                   DiscountAmount == other.DiscountAmount &&
                   DiscountPercentage == other.DiscountPercentage &&
                   StartDate == other.StartDate &&
                   EndDate == other.EndDate;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(PromotionId, Name, DiscountAmount, DiscountPercentage, StartDate, EndDate);
        }
    }
}


