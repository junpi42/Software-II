


namespace AppForClothes.API.Models
{
    public class RestockProduct
    {
        public RestockProduct() { }

        public RestockProduct(int quantity, double unityPrice)
        {
            Quantity = quantity;
            UnityPrice = unityPrice;
        }

        [Key] public int RestockProductId { get; set; }

        [Required]
        public ProductSupplied ProductSupplied { get; set; }

        [Required]
        public Restock Restock { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public double UnityPrice { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is RestockProduct product &&
                   RestockProductId == product.RestockProductId &&
                   Quantity == product.Quantity &&
                   UnityPrice == product.UnityPrice;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(RestockProductId, Quantity, UnityPrice);
        }
    }
}
