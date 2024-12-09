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

        public Promotion(int id, string name, decimal discountPercentage, DateTime? startDate, DateTime? endDate, IList<PromotedProduct> promotedProducts, Membership? membership)
        {
            Id = id;
            Name = name;
            DiscountPercentage = discountPercentage;
            StartDate = startDate;
            EndDate = endDate;
            PromotedProducts = promotedProducts;
            Membership = membership;
        }

        public Promotion(string name, decimal discountPercentage, DateTime? startDate, DateTime? endDate, IList<PromotedProduct> promotedProducts, Membership? membership)
        {
            Name = name;
            DiscountPercentage = discountPercentage;
            StartDate = startDate;
            EndDate = endDate;
            PromotedProducts = promotedProducts;
            Membership = membership;
        }
        public Promotion(string name, decimal discountPercentage, DateTime? startDate, DateTime? endDate)
        {
            Name = name;
            DiscountPercentage = discountPercentage;
            StartDate = startDate;
            EndDate = endDate;
            
            
        }

        public int Id { get; set; }
        public string Name { get; set; }

        [Precision(10, 2)]
        public decimal DiscountPercentage { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public IList<PromotedProduct> PromotedProducts { get; set; }

        
        public  Membership? Membership{ get; set; }




        public override bool Equals(object? obj)
        {
            return obj is Promotion promotion &&
                   Id == promotion.Id &&
                   Name == promotion.Name &&
                   DiscountPercentage == promotion.DiscountPercentage &&
                   StartDate == promotion.StartDate &&
                   EndDate == promotion.EndDate &&
                   Membership == promotion.Membership &&
                   PromotedProducts.SequenceEqual(promotion.PromotedProducts);
                
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, DiscountPercentage, StartDate, EndDate, Membership, PromotedProducts);
        }
    }
}


