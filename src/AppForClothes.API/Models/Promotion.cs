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

        public Promotion(int id, string name, decimal discountPercentage, DateTime? startDate, DateTime? endDate, ICollection<PromotedProduct> promotedProduct)
        {
            Id = id;
            Name = name;
            DiscountPercentage = discountPercentage;
            StartDate = startDate;
            EndDate = endDate;
            PromotedProduct = promotedProduct;
        }

        public Promotion(string name, decimal discountPercentage, DateTime? startDate, DateTime? endDate, ICollection<PromotedProduct> promotedProduct)
        {
            Name = name;
            DiscountPercentage = discountPercentage;
            StartDate = startDate;
            EndDate = endDate;
            PromotedProduct = promotedProduct;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal DiscountPercentage { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ICollection<MembershipPromotion> MembershipPromotions { get; set; }
        public ICollection<PromotedProduct> PromotedProduct { get; set; }

        


        public override bool Equals(object? obj)
        {
            return obj is Promotion promotion &&
                   Id == promotion.Id &&
                   Name == promotion.Name &&
                   DiscountPercentage == promotion.DiscountPercentage &&
                   StartDate == promotion.StartDate &&
                   EndDate == promotion.EndDate &&
                   EqualityComparer<ICollection<MembershipPromotion>>.Default.Equals(MembershipPromotions, promotion.MembershipPromotions) &&
                   EqualityComparer<ICollection<PromotedProduct>>.Default.Equals(PromotedProduct, promotion.PromotedProduct);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, DiscountPercentage, StartDate, EndDate, MembershipPromotions, PromotedProduct);
        }
    }
}


