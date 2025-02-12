using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.ProductDTOs
{
    public class ProductToPromoteDTO
    {
        public ProductToPromoteDTO() { }

        public ProductToPromoteDTO(int id, string name, string category, string gender, int quantity, decimal purchasePrice, decimal sellPrice)
        {
            Id = id;
            Name = name ?? throw new ArgumentException(nameof(name));
            Category = category;
            Gender = gender;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
        }

        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "The name can not exceed 50 characters")]
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; }
        public string Gender { get; set; }
        
        [Display(Name = "Quantity of elements")]
        [Range(1, int.MaxValue, ErrorMessage = "The quantity must be as least 1")]
        public int Quantity { get; set; }
        
        [DataType(DataType.Currency)]
        [Range(1, float.MaxValue, ErrorMessage = "Minimum price is 1 ")]
        [Display(Name = "Price For Purchase")]
        [Precision(10, 2)]
        public decimal PurchasePrice { get; set; }
        
        [DataType(DataType.Currency)]
        [Range(1, float.MaxValue, ErrorMessage = "Minimum price is 1 ")]
        [Display(Name = "Price for Sekk")]
        [Precision(10, 2)]
        public decimal SellPrice { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is ProductToPromoteDTO dTO &&
                   Id == dTO.Id &&
                   Name == dTO.Name &&
                   Category == dTO.Category &&
                   Gender == dTO.Gender &&
                   Quantity == dTO.Quantity &&
                   PurchasePrice == dTO.PurchasePrice &&
                   SellPrice == dTO.SellPrice;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Category, Gender, Quantity, PurchasePrice, SellPrice);
        }
    }
}
