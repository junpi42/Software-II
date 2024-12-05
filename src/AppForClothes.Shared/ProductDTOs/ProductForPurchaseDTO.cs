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
        public int Stock { get; set; } // Cantidad disponible
        public int TotalPurchases { get; set; } // Cantidad de compras realizadas
        public DateTime? LastPurchaseDate { get; set; } // Fecha de la última compra
    }
}
