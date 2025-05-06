using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.OfferDTOs
{
    public class OfferForCreateDTO
    {
        public OfferForCreateDTO() { }

        public OfferForCreateDTO(string name, decimal discountPercentage, DateTime? startDate, DateTime? endDate, IList<int> productIds)
        {
            Name = name ?? throw new ArgumentException(nameof(name));
            DiscountPercentage = discountPercentage;
            StartDate = startDate;
            EndDate = endDate;
            ProductIds = productIds ?? throw new ArgumentException(nameof(productIds));
        }

        [Required(ErrorMessage = "The offer name is required.")]
        [StringLength(100, ErrorMessage = "The name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Range(0.1, 100, ErrorMessage = "The discount percentage must be between 0.1 and 100.")]
        [Display(Name = "Discount Percentage")]
        public decimal DiscountPercentage { get; set; }

        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [Display(Name = "End Date")]
        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "At least one product must be included in the offer.")]
        public IList<int> ProductIds { get; set; } = new List<int>();

        public override bool Equals(object? obj)
        {
            return obj is OfferForCreateDTO dto &&
                   Name == dto.Name &&
                   DiscountPercentage == dto.DiscountPercentage &&
                   StartDate == dto.StartDate &&
                   EndDate == dto.EndDate &&
                   ProductIds.SequenceEqual(dto.ProductIds);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, DiscountPercentage, StartDate, EndDate, ProductIds);
        }
    }
}
