using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using System.Text;

namespace AppForClothes.API.Models
{
    public class OfferedProduct
    {
        public OfferedProduct() { }

        public OfferedProduct(int id, Product product, Offer promotion, decimal? discountPercentage, decimal pricewithdiscount)
        {
            id = Id;
            Product = product;
            ProductId = product.Id;
            Promotion = promotion;
            PromotionId = promotion.Id;
            DiscountPercentage = discountPercentage;
            PriceWithDiscount = pricewithdiscount;
        }

        public OfferedProduct(Product product, Offer promotion, decimal? discountPercentage, decimal pricewithdiscount)
        {
            Product = product;
            ProductId = product.Id;
            Promotion = promotion;
            PromotionId = promotion.Id;
            DiscountPercentage = discountPercentage;
            PriceWithDiscount = pricewithdiscount;
        }


        public int Id { get; set; }
        public Product Product { get; set; }
        public int ProductId { get; set; }
        public Offer Promotion { get; set; }
        public int PromotionId { get; set; }
        [Precision(10, 2)]
        public decimal? DiscountPercentage { get; set; }
        [Precision(10, 2)]
        public decimal PriceWithDiscount { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is OfferedProduct product &&
                   EqualityComparer<Product>.Default.Equals(Product, product.Product) &&
                   ProductId == product.ProductId &&
                   EqualityComparer<Offer>.Default.Equals(Promotion, product.Promotion) &&
                   PromotionId == product.PromotionId &&
                   DiscountPercentage == product.DiscountPercentage &&
                   PriceWithDiscount == product.PriceWithDiscount;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Product, ProductId, Promotion, PromotionId, DiscountPercentage, PriceWithDiscount);
        }
    }
}
