


namespace AppForClothes.API.Models
{
    public class ProductSupplied
    {
        public ProductSupplied() { }

        public ProductSupplied(int productId, string supplierEmail, Supplier supplier, Product product, double unityPrice, IList<RestockProduct> restockProducts)
        {
            ProductId = productId;
            SupplierEmail = supplierEmail;
            Supplier = supplier;
            Product = product;
            UnityPrice = unityPrice;
            RestockProducts = restockProducts;
        }

        public ProductSupplied(int productSuppliedId, int productId, string supplierEmail, Supplier supplier, Product product, double unityPrice, IList<RestockProduct> restockProducts)
        {
            ProductSuppliedId = productSuppliedId;
            ProductId = productId;
            SupplierEmail = supplierEmail;
            Supplier = supplier;
            Product = product;
            UnityPrice = unityPrice;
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

        [Required] public double UnityPrice { get; set; }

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
                   UnityPrice == supplied.UnityPrice &&
                   EqualityComparer<IList<RestockProduct>>.Default.Equals(RestockProducts, supplied.RestockProducts);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ProductSuppliedId, ProductId, SupplierEmail, Supplier, Product, UnityPrice, RestockProducts);
        }
    }
}
