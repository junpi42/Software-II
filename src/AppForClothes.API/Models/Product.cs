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

        // Constructor con todos los parámetros
        public Product(int id, string name, int quantity, decimal purchasePrice, decimal sellPrice, Category category, string genre, string size, string clothingType, IList<PromotedProduct> promotedProducts, IList<ProductSupplied> productsSupplied)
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
            PromotedProducts = promotedProducts;
            ProductsSupplied = productsSupplied;
        }

        // Constructor simplificado sin el ID
        public Product(string name, int quantity, decimal purchasePrice, decimal sellPrice, Category category, string genre, string size, string clothingType, IList<PromotedProduct> promotedProducts, IList<ProductSupplied> productsSupplied)
        {
            Name = name;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            SellPrice = sellPrice;
            Category = category;
            Genre = genre;
            Size = size;
            ClothingType = clothingType;
            PromotedProducts = promotedProducts;
            ProductsSupplied = productsSupplied;
        }

        // Propiedades del producto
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

        [StringLength(20, ErrorMessage = "Genre cannot be longer than 20 characters.")]
        public string Genre { get; set; } // Ejemplo: Hombre, Mujer, Unisex

        [StringLength(10, ErrorMessage = "Size cannot be longer than 10 characters.")]
        public string Size { get; set; } // Ejemplo: S, M, L, XL

        [StringLength(30, ErrorMessage = "ClothingType cannot be longer than 30 characters.")]
        public string ClothingType { get; set; } // Ejemplo: Camisa, Pantalón, Vestido

        // Relación con productos promocionados usando IList
        public IList<PromotedProduct> PromotedProducts { get; set; } = new List<PromotedProduct>();

        // Relación con productos suministrados usando IList
        public IList<ProductSupplied> ProductsSupplied { get; set; } = new List<ProductSupplied>();

        // Relación con OrderItems usando IList
        public IList<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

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
