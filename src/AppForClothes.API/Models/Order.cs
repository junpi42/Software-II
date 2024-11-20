using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppForClothes.API.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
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

        public ICollection<OrderItem> OrderItem { get; set; }

        

        public ApplicationUser ApplicationUser
        {
            get => default;
            set
            {
            }
        }

        public Order(int id, int customerId, string shippingAddress, double totalPrice, DateTime orderDate)
        {
            Id = id;  // Asignación del identificador
            CustomerId = customerId;
            ShippingAddress = shippingAddress;
            TotalPrice = totalPrice;
            OrderDate = orderDate;
            OrderItem = new List<OrderItem>();  // Inicializando la colección como una lista vacía
        }



            OrderDate = orderDate;
            OrderItem = new List<OrderItem>();  // Inicializando la colección como una lista vacía
        }



            OrderDate = orderDate;
}        }



    }
}
