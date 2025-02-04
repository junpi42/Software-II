using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.ProductDTOs
{
    internal class ProductToPromoteDTO
    {
        public ProductToPromoteDTO() { }

        public ProductToPromoteDTO(int id, string name, string category, string gender, int stock, decimal purchasePrice, decimal sellPrice)
        {
            Id = id;
            Name = name;
            Category = category;
            Gender = gender;
            Stock = stock;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Gender { get; set; }
        public int Stock { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SellPrice { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is ProductToPromoteDTO dTO &&
                   Id == dTO.Id &&
                   Name == dTO.Name &&
                   Category == dTO.Category &&
                   Gender == dTO.Gender &&
                   Stock == dTO.Stock &&
                   PurchasePrice == dTO.PurchasePrice &&
                   SellPrice == dTO.SellPrice;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Category, Gender, Stock, PurchasePrice, SellPrice);
        }
    }
}
