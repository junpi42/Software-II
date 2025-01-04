


namespace AppForClothes.API.Models
{
    public class ProductSupplied
    {
        public ProductSupplied() { }

        public ProductSupplied(int productId, string supplierEmail, Supplier supplier, Product product, double buyPrice, IList<RestockProduct> restockProducts)
        {
            ProductId = productId;
            SupplierEmail = supplierEmail;
            Supplier = supplier;
            Product = product;
            BuyPrice = buyPrice;
            RestockProducts = restockProducts;
        }

        public ProductSupplied(int productSuppliedId, int productId, string supplierEmail, Supplier supplier, Product product, double buyPrice, IList<RestockProduct> restockProducts)
        {
            ProductSuppliedId = productSuppliedId;
            ProductId = productId;
            SupplierEmail = supplierEmail;
            Supplier = supplier;
            Product = product;
            BuyPrice = buyPrice;
            RestockProducts = restockProducts;
        }

        [Key]
        public int ProductSuppliedId { get; set; }

        [ForeignKey("ProductId")]
        public int ProductId { get; set; }

        [ForeignKey("SupplierEmail")]
        public string SupplierEmail { get; set; }

        [Required]
        public Supplier Supplier { get; set; }

        [Required]
        public Product Product { get; set; }

        [Required] public double BuyPrice { get; set; }

        [Required]
        public IList<RestockProduct> RestockProducts { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is ProductSupplied supplied &&
                   ProductSuppliedId == supplied.ProductSuppliedId &&
                   ProductId == supplied.ProductId &&
                   SupplierEmail == supplied.SupplierEmail &&
                   EqualityComparer<Supplier>.Default.Equals(Supplier, supplied.Supplier) &&
                   EqualityComparer<Product>.Default.Equals(Product, supplied.Product) &&
                   BuyPrice == supplied.BuyPrice &&
                   EqualityComparer<IList<RestockProduct>>.Default.Equals(RestockProducts, supplied.RestockProducts);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ProductSuppliedId, ProductId, SupplierEmail, Supplier, Product, BuyPrice, RestockProducts);
        }
    }
}
