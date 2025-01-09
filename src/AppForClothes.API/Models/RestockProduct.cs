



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

        public RestockProduct(int productSuppliedId, int restockId, ProductSupplied productSupplied, Restock restock)
        {
            ProductSuppliedId = productSuppliedId;
            RestockId = restockId;
            ProductSupplied = productSupplied;
            Restock = restock;
        }

        public int RestockProductId { get; set; }

        public int ProductSuppliedId { get; set; }
        public int RestockId { get; set; }

        public ProductSupplied ProductSupplied { get; set; }

        public Restock Restock { get; set; }

        public int Quantity { get; set; }

        public double UnityPrice { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is RestockProduct product &&
                   ProductSuppliedId == product.ProductSuppliedId &&
                   EqualityComparer<ProductSupplied>.Default.Equals(ProductSupplied, product.ProductSupplied) &&
                   Quantity == product.Quantity &&
                   UnityPrice == product.UnityPrice;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ProductSuppliedId, ProductSupplied, Quantity, UnityPrice);
        }
    }
}
