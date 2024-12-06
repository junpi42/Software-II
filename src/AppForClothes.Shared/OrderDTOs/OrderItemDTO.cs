using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AppForClothes.Shared.OrderDTOs
{
    public class OrderItemDTO
    {
        public OrderItemDTO(int productId, string productName, decimal unitPrice, int quantity, decimal totalPrice)
        {
            ProductId = productId;
            ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
            UnitPrice = unitPrice;
            Quantity = quantity;
            TotalPrice = totalPrice;
        }

        // ID del producto
        public int ProductId { get; set; }

        [StringLength(100, ErrorMessage = "Product name cannot be longer than 100 characters.")]
        public string ProductName { get; set; } // Nombre del producto

        [Display(Name = "Unit Price")]
        [Precision(18, 2)] // Precisión para datos monetarios
        public decimal UnitPrice { get; set; } // Precio unitario del producto

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; } // Cantidad del producto en el pedido

        [Display(Name = "Total Price")]
        [Precision(18, 2)] // Precisión para datos monetarios
        public decimal TotalPrice { get; set; } // Precio total del ítem

        // Sobrescribir Equals para comparar objetos
        public override bool Equals(object? obj)
        {
            return obj is OrderItemDTO dto &&
                   ProductId == dto.ProductId &&
                   ProductName == dto.ProductName &&
                   UnitPrice == dto.UnitPrice &&
                   Quantity == dto.Quantity &&
                   TotalPrice == dto.TotalPrice;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ProductId, ProductName, UnitPrice, Quantity, TotalPrice);
        }
    }
}
