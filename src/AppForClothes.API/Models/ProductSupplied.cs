



namespace AppForClothes.API.Models
{
    public class ProductSupplied
    {
        public ProductSupplied() { }

        public ProductSupplied(double buyPrice)
        {
            BuyPrice = buyPrice;
        }

        public ProductSupplied(int productId, string supplierId, Supplier supplier, Product product)
        {
            ProductId = productId;
            SupplierId = supplierId;
            Supplier = supplier;
            Product = product;
        }

        public int ProductSuppliedId { get; set; }

        public int ProductId { get; set; }

        public string SupplierId { get; set; }

        public Supplier Supplier { get; set; }

        public Product Product { get; set; }

        public double BuyPrice { get; set; }

        public IList<RestockProduct> RestockProducts { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is ProductSupplied supplied &&
                   ProductId == supplied.ProductId &&
                   EqualityComparer<Product>.Default.Equals(Product, supplied.Product) &&
                   BuyPrice == supplied.BuyPrice;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ProductId, Product, BuyPrice);
        }
    }
}
