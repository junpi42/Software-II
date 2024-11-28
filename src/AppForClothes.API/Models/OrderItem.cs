using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppForClothes.API.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }  

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ProductId { get; set; }  

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "must be greater than 0")]
        public int Quantity { get; set; } 

        [Required]
        [Display(Name = "Price")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal UnitPrice { get; set; }  

        [Required]
        [Display(Name = "Total Price")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalPrice
        {
            get
            {
                return UnitPrice * Quantity;  
            }
        }

        public Order Order
        {
            get => default;
            set
            {
            }
        }

        public Product Product
        {
            get => default;
            set
            {
            }
        }

        public OrderItem() { }

        
        public OrderItem(int id, int orderId, int productId, int quantity, decimal unitPrice)
        {
            Id = id;
            OrderId = orderId;
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        
        public override bool Equals(object? obj)
        {
            return obj is OrderItem orderItem &&
                   Id == orderItem.Id;
        }

        
    }
}