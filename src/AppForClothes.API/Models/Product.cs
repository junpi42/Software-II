using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppForClothes.API.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Product
    {
        public Product() { }

        public Product(
            string name,
            int quantity,
            decimal purchasePrice,
            decimal sellPrice = 0.0m,
            string category = "",
            ICollection<ProductSupplied> productsSupplied = null,
            ICollection<Promotion> promotions = null)
        {
            Name = name;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            Category = category;
            ProductsSupplied = productsSupplied ?? new List<ProductSupplied>();
            Promotions = promotions ?? new List<Promotion>();
        }

        public Product(
            int id,
            string name,
            int quantity,
            decimal purchasePrice,
            decimal sellPrice = 0.0m,
            string category = "",
            ICollection<ProductSupplied> productsSupplied = null,
            ICollection<Promotion> promotions = null)
        {
            Id = id;
            Name = name;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            Category = category;
            ProductsSupplied = productsSupplied ?? new List<ProductSupplied>();
            Promotions = promotions ?? new List<Promotion>();
        }


        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "Name can not be longer than 50 characters.")]
        public string Name { get; set; }

        
        public int Quantity { get; set; }

        
        [DataType(DataType.Currency)]
        [Range(0.1, double.MaxValue, ErrorMessage = "Minimum price is 0.1")]
        public decimal PurchasePrice { get; set; }

        [DataType(DataType.Currency)]
        [Range(0.1,300, ErrorMessage = "Sell price must be greater than or equal to 0.1 and lower or equal than 300")]
        public decimal SellPrice { get; set; }

        public string Category { get; set; }

        public ICollection<ProductSupplied> ProductsSupplied { get; set; } = new List<ProductSupplied>();
        public ICollection<Promotion> Promotions { get; set; } = new List<Promotion>();
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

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
