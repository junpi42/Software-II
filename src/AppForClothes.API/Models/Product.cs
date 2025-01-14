namespace AppForClothes.API.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Product
    {
        public Product() { }

        public Product(int id, string name, string gender, string size, int quantity, decimal purchasePrice, decimal sellPrice, TypeofClothes category, IList<PromotedProduct> promotedProducts, IList<ProductSupplied> productsSupplied, IList<OrderItem> orderItems)
        {
            Id = id;
            Name = name;
            Gender = gender;
            Size = size;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            Category = category;
            PromotedProducts = promotedProducts;
            ProductsSupplied = productsSupplied;
            OrderItems = orderItems;
        }

        public Product(string name, string gender, string size, int quantity, decimal purchasePrice, decimal sellPrice, TypeofClothes category, IList<PromotedProduct> promotedProducts, IList<ProductSupplied> productsSupplied, IList<OrderItem> orderItems)
        {
            Name = name;
            Gender = gender;
            Size = size;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            Category = category;
            PromotedProducts = promotedProducts;
            ProductsSupplied = productsSupplied;
            OrderItems = orderItems;
        }

        public Product(int id, string name, string gender, string size, TypeofClothes category, int quantity, decimal purchasePrice, decimal sellPrice, IList<PromotedProduct> promotedProducts, IList<ProductSupplied> productsSupplied, IList<OrderItem> orderItems, Brand brand)
        {
            Id = id;
            Name = name;
            Gender = gender;
            Size = size;
            Category = category;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            PromotedProducts = promotedProducts;
            ProductsSupplied = productsSupplied;
            OrderItems = orderItems;
            Brand = brand;
        }

        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "Name cannot be longer than 50 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [StringLength(20, ErrorMessage = "Gender cannot be longer than 20 characters.")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Size is required.")]
        [StringLength(10, ErrorMessage = "Size cannot be longer than 10 characters.")]
        public string Size { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public TypeofClothes Category { get; set; } // Relación con la categoría

        public int Quantity { get; set; }

        [DataType(DataType.Currency)]
        [Range(0.1, double.MaxValue, ErrorMessage = "Minimum price is 0.1")]
        [Precision(18, 2)]
        public decimal PurchasePrice { get; set; }

        [DataType(DataType.Currency)]
        [Range(0.1, 300, ErrorMessage = "Sell price must be between 0.1 and 300.")]
        [Precision(18, 2)]
        public decimal SellPrice { get; set; }

        public IList<PromotedProduct> PromotedProducts { get; set; } = new List<PromotedProduct>();
        public IList<ProductSupplied> ProductsSupplied { get; set; } = new List<ProductSupplied>();
        public IList<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public Brand Brand { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Product product && Id == product.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
