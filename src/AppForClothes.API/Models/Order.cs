using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppForClothes.API.Models
{
    public class Order
    {
        public Order() { }

        // Constructor con todos los parámetros
        public Order(int id, int customerId, string shippingAddress, double totalPrice, DateTime orderDate)
        {
            Id = id;  // Asignación del identificador
            CustomerId = customerId;
            ShippingAddress = shippingAddress;
            TotalPrice = totalPrice;
            OrderDate = orderDate;
            OrderItems = new List<OrderItem>();  // Inicializando la colección como una lista vacía
        }

        // Propiedades del pedido

        public int Id { get; set; }

        public int CustomerId { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; }

        [Required]
        [Display(Name = "Total Price")]
        public double TotalPrice { get; set; }

        [Required]
        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        // Relación con OrderItems usando IList en lugar de ICollection
        public IList<OrderItem> OrderItems { get; set; }

        // Relación con ApplicationUser
        public ApplicationUser ApplicationUser { get; set; }
    }
}
