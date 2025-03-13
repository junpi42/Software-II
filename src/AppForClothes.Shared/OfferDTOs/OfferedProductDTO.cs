using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace AppForClothes.Shared.OfferDTOs
{
    public class OfferedProductDTO
    {
        public OfferedProductDTO() { }

        public OfferedProductDTO(int productId, string productName, string categoryName, string gender, string size, decimal originalPrice, decimal discountPercentage, decimal priceWithDiscount)
        {
            ProductId = productId;
            ProductName = productName ?? throw new ArgumentException(nameof(productName));
            CategoryName = categoryName ?? throw new ArgumentException(nameof(categoryName));
            Gender = gender ?? throw new ArgumentException(nameof(gender));
            Size = size ?? throw new ArgumentException(nameof(size));
            OriginalPrice = originalPrice;
            DiscountPercentage = discountPercentage;
            PriceWithDiscount = priceWithDiscount;
        }

        public int ProductId { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "The product name cannot exceed 50 characters.")]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        public string CategoryName { get; set; } = string.Empty;

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public string Size { get; set; } = string.Empty;

        [DataType(DataType.Currency)]
        [Range(0.1, float.MaxValue, ErrorMessage = "Minimum price is 0.1")]
        [Precision(10, 2)]
        public decimal OriginalPrice { get; set; }

        [Range(0, 100, ErrorMessage = "Discount percentage must be between 0 and 100.")]
        [Display(Name = "Discount Percentage")]
        public decimal DiscountPercentage { get; set; }

        [DataType(DataType.Currency)]
        [Precision(10, 2)]
        public decimal PriceWithDiscount { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is OfferedProductDTO dTO &&
                   ProductId == dTO.ProductId &&
                   ProductName == dTO.ProductName &&
                   CategoryName == dTO.CategoryName &&
                   Gender == dTO.Gender &&
                   Size == dTO.Size &&
                   OriginalPrice == dTO.OriginalPrice &&
                   DiscountPercentage == dTO.DiscountPercentage &&
                   PriceWithDiscount == dTO.PriceWithDiscount;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ProductId, ProductName, CategoryName, Gender, Size, OriginalPrice, DiscountPercentage, PriceWithDiscount);
        }
    }
}
