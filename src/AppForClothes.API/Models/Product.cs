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
        public Product() { }

        public Product(int id, string name, int quantity, decimal purchasePrice, decimal sellPrice, Category category, string genre, string size, string clothingType, ICollection<PromotedProduct> promotedProducts, ICollection<ProductSupplied> productsSupplied)
        {
            Id = id;
            Name = name;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            Category = category;
            Genre = genre;
            Size = size;
            ClothingType = clothingType;
            this.promotedProducts = promotedProducts;
            ProductsSupplied = productsSupplied;
        }

        public Product(string name, int quantity, decimal purchasePrice, decimal sellPrice, Category category, string genre, string size, string clothingType, ICollection<PromotedProduct> promotedProducts, ICollection<ProductSupplied> productsSupplied)
        {
            Name = name;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            Category = category;
            Genre = genre;
            Size = size;
            ClothingType = clothingType;
            this.promotedProducts = promotedProducts;
            ProductsSupplied = productsSupplied;
        }

        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "Name can not be longer than 50 characters.")]
        public string Name { get; set; }

        public int Quantity { get; set; }

        [DataType(DataType.Currency)]
        [Range(0.1, double.MaxValue, ErrorMessage = "Minimum price is 0.1")]
        [Precision(18, 2)]
        public decimal PurchasePrice { get; set; }

        [DataType(DataType.Currency)]
        [Range(0.1, 300, ErrorMessage = "Sell price must be greater than or equal to 0.1 and lower or equal than 300")]
        [Precision(18, 2)] // Añadimos la anotación de precisión aquí también
        public decimal SellPrice { get; set; }

        public Category Category { get; set; }

        [StringLength(20, ErrorMessage = "Genre can not be longer than 20 characters.")]
        public string Genre { get; set; } // Ejemplo: Hombre, Mujer, Unisex

        [StringLength(10, ErrorMessage = "Size can not be longer than 10 characters.")]
        public string Size { get; set; } // Ejemplo: S, M, L, XL

        [StringLength(30, ErrorMessage = "ClothingType can not be longer than 30 characters.")]
        public string ClothingType { get; set; } // Ejemplo: Camisa, Pantalón, Vestido

        public ICollection<PromotedProduct> promotedProducts { get; set; } = new List<PromotedProduct>();
        public ICollection<ProductSupplied> ProductsSupplied { get; set; } = new List<ProductSupplied>();

        public IList<OrderItem> OrderLines
        {
            get => default;
            set
            {
            }
        }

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
