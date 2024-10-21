using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using System.Text;

namespace AppForClothes.API.Models
{
    public class PromotedProduct
    {
        public PromotedProduct() { }

        public PromotedProduct(Product product, int productId, Promotion promotion, int promotionId, decimal? discountPercentage)
        {
            Product = product;
            ProductId = productId;
            Promotion = promotion;
            PromotionId = promotionId;
            DiscountPercentage = discountPercentage;
        }

        public PromotedProduct(Product product, decimal? discountPercentage)
        {
            Product = product;
            DiscountPercentage = discountPercentage;
        }

        public PromotedProduct(int productId, Promotion promotion, decimal? discountPercentage)
        {
            ProductId = productId;
            Promotion = promotion;
            DiscountPercentage = discountPercentage;
        }

        public Product Product { get; set; }
        public int ProductId { get; set; }
        public Promotion Promotion { get; set; }
        public int PromotionId { get; set; }
        public decimal? DiscountPercentage { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is PromotedProduct product &&
                   EqualityComparer<Product>.Default.Equals(Product, product.Product) &&
                   ProductId == product.ProductId &&
                   EqualityComparer<Promotion>.Default.Equals(Promotion, product.Promotion) &&
                   PromotionId == product.PromotionId &&
                   DiscountPercentage == product.DiscountPercentage;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Product, ProductId, Promotion, PromotionId, DiscountPercentage);
        }
    }
}
