using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore; // Necesario para la anotación Precision

namespace AppForClothes.API.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Product
    {
        // Constructor vacío para Entity Framework
        public Product() { }

        public Product(int id, string name, string gender, string size, string type, int quantity, decimal purchasePrice, decimal sellPrice, Category category, ICollection<PromotedProduct> promotedProducts, ICollection<ProductSupplied> productsSupplied, ICollection<OrderItem> orderItems)
        {
            Id = id;
            Name = name;
            Gender = gender;
            Size = size;
            Type = type;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            Category = category;
            PromotedProducts = promotedProducts;
            ProductsSupplied = productsSupplied;
            OrderItems = orderItems;
        }

        public Product(string name, string gender, string size, string type, int quantity, decimal purchasePrice, decimal sellPrice, Category category, ICollection<PromotedProduct> promotedProducts, ICollection<ProductSupplied> productsSupplied, ICollection<OrderItem> orderItems)
        {
            Name = name;
            Gender = gender;
            Size = size;
            Type = type;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            Category = category;
            PromotedProducts = promotedProducts;
            ProductsSupplied = productsSupplied;
            OrderItems = orderItems;
        }

        // Propiedades del producto
        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "Name can not be longer than 50 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [StringLength(20, ErrorMessage = "Gender can not be longer than 20 characters.")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Size is required.")]
        [StringLength(10, ErrorMessage = "Size can not be longer than 10 characters.")]
        public string Size { get; set; }

        [Required(ErrorMessage = "Type is required.")]
        [StringLength(30, ErrorMessage = "Type can not be longer than 30 characters.")]
        public string Type { get; set; }

        public int Quantity { get; set; }

        [DataType(DataType.Currency)]
        [Range(0.1, double.MaxValue, ErrorMessage = "Minimum price is 0.1")]
        [Precision(18, 2)]
        public decimal PurchasePrice { get; set; }

        [DataType(DataType.Currency)]
        [Range(0.1, 300, ErrorMessage = "Sell price must be greater than or equal to 0.1 and lower or equal than 300")]
        [Precision(18, 2)]
        public decimal SellPrice { get; set; }

        public Category Category { get; set; }

        public ICollection<PromotedProduct> PromotedProducts { get; set; } = new List<PromotedProduct>();
        public ICollection<ProductSupplied> ProductsSupplied { get; set; } = new List<ProductSupplied>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // Sobrecarga de Equals para comparar productos por ID
        public override bool Equals(object? obj)
        {
            return obj is Product product && Id == product.Id;
        }

        // Sobrecarga de GetHashCode basada en el ID
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
