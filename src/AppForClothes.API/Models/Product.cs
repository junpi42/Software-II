using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using System.Text;

namespace AppForClothes.API.Models
{
    public class Product
    {

        public Product() { }

        public Product(int id, string name, int quantity, double purchasePrice, double sellPrice, string category, IList<ProductSupplied> productsSupplied, ICollection<Promotion> promotions)
        {
            Id = id;
            Name = name;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            Category = category;
            ProductsSupplied = productsSupplied;
            Promotions = promotions;
        }

        public Product(string name, int quantity, double purchasePrice, double sellPrice, string category, IList<ProductSupplied> productsSupplied, ICollection<Promotion> promotions)
        {
            Name = name;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            Category = category;
            ProductsSupplied = productsSupplied;
            Promotions = promotions;
        }
        public Product(string name, int quantity, double purchasePrice, IList<ProductSupplied> productsSupplied)
        {
            Name = name;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            ProductsSupplied = productsSupplied;
        }

        [Key] public int Id { get; set; }
        public string Name { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        [Range(0, float.MaxValue, ErrorMessage = "Minimum price is 0 ")]
        [Display(Name = "Supplier Purchase Price")]
        public double PurchasePrice { get; set; }
        public double SellPrice { get; set; }
        public string Category { get; set; }

        public IList<ProductSupplied> ProductsSupplied { get; set; }
        // n to n relation
        public ICollection<Promotion> Promotions { get; set; }

        public override bool Equals(object? obj)
        public IList<CartItem> boughtClothes
        {
            get;
            set;
        }

        public override bool Equals(object? obj)
        {
            return obj is Product product &&
                   Id == product.Id &&
                   Name == product.Name &&
                   Quantity == product.Quantity &&
                   PurchasePrice == product.PurchasePrice &&
                   SellPrice == product.SellPrice &&
                   Category == product.Category;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Quantity, PurchasePrice, SellPrice, Category);
        }
    }
}