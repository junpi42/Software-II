using System;

namespace AppForClothes.Shared.ProductDTOs
{
    public class ProductForPurchaseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Genre { get; set; }
        public string Size { get; set; }
        public string ClothingType { get; set; }
        public decimal SellPrice { get; set; }
        
    }
}
