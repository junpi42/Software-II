using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace AppForClothes.Shared.OfferDTOs
{
    public class OfferDetailDTO
    {
        public OfferDetailDTO() { }

        public OfferDetailDTO(int id, string name, decimal discountPercentage, DateTime? startDate, DateTime? endDate, IList<OfferedProductDTO> products)
        {
            Id = id;
            Name = name ?? throw new ArgumentException(nameof(name));
            DiscountPercentage = discountPercentage;
            StartDate = startDate;
            EndDate = endDate;
            Products = products ?? throw new ArgumentException(nameof(products));
        }

        public int Id { get; set; }

        [Required(ErrorMessage = "The offer name is required.")]
        [StringLength(100, ErrorMessage = "The name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Range(0.1, 100, ErrorMessage = "The discount percentage must be between 0.1 and 100.")]
        public decimal DiscountPercentage { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [Required]
        public IList<OfferedProductDTO> Products { get; set; } = new List<OfferedProductDTO>();

        public override bool Equals(object? obj)
        {
            return obj is OfferDetailDTO dto &&
                   Id == dto.Id &&
                   Name == dto.Name &&
                   DiscountPercentage == dto.DiscountPercentage &&
                   StartDate == dto.StartDate &&
                   EndDate == dto.EndDate &&
                   Products.SequenceEqual(dto.Products);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, DiscountPercentage, StartDate, EndDate, Products);
        }
    }
}
