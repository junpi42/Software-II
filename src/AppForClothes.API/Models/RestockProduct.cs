

namespace AppForClothes.API.Models
{
    public class RestockProduct
    {
        public RestockProduct() { }

        public RestockProduct(int restockId, int productSuppliedId, ProductSupplied productSupplied, Restock restock, int quantity, double unityPrice, string productName)
        {
            RestockId = restockId;
            ProductSuppliedId = productSuppliedId;
            ProductSupplied = productSupplied;
            Restock = restock;
            Quantity = quantity;
            UnityPrice = unityPrice;
            ProductName = productName;
        }

        public RestockProduct(int restockProductId, int restockId, int productSuppliedId, ProductSupplied productSupplied, Restock restock, int quantity, double unityPrice, string productName)
        {
            RestockProductId = restockProductId;
            RestockId = restockId;
            ProductSuppliedId = productSuppliedId;
            ProductSupplied = productSupplied;
            Restock = restock;
            Quantity = quantity;
            UnityPrice = unityPrice;
            ProductName = productName;
        }

        [Key] public int RestockProductId { get; set; }
        [ForeignKey("RestockId")]
        public int RestockId { get; set; }

        [ForeignKey("ProductSuppliedId")]
        public int ProductSuppliedId { get; set; }

        [Required]
        public ProductSupplied ProductSupplied { get; set; }

        [Required]
        public Restock Restock { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public double UnityPrice { get; set; }

        [Required]
        public string ProductName { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is RestockProduct product &&
                   RestockProductId == product.RestockProductId &&
                   RestockId == product.RestockId &&
                   ProductSuppliedId == product.ProductSuppliedId &&
                   EqualityComparer<ProductSupplied>.Default.Equals(ProductSupplied, product.ProductSupplied) &&
                   EqualityComparer<Restock>.Default.Equals(Restock, product.Restock) &&
                   Quantity == product.Quantity &&
                   UnityPrice == product.UnityPrice &&
                   ProductName == product.ProductName;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(RestockProductId, RestockId, ProductSuppliedId, ProductSupplied, Restock, Quantity, UnityPrice, ProductName);
        }
    }
}
