using AppForClothes.Shared.OrderDTOs;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;

namespace AppForClothes.Shared.OrderDTOs
{
    public class OrderForCreateDTO
    {
        // Constructor vacío
        public OrderForCreateDTO() { }

        public OrderForCreateDTO(IList<OrderItemDTO> orderItems)
        {
            OrderItems = orderItems;
        }

      

        // Constructor con inicialización completa
        public OrderForCreateDTO(string deliveryAddress, IList<OrderItemDTO> orderItems, string email, string customerFullName)
        {
            DeliveryAddress = deliveryAddress ?? throw new ArgumentNullException(nameof(deliveryAddress));
            OrderItems = orderItems ?? throw new ArgumentNullException(nameof(orderItems));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            UserName = customerFullName ?? throw new ArgumentNullException(nameof(email));
            CustomerFullName = customerFullName ?? throw new ArgumentNullException(nameof(customerFullName));
        }

        public OrderForCreateDTO(string deliveryAddress, IList<OrderItemDTO> orderItems, string email, string customerFullName, PaymentMethodTypes payment): this(deliveryAddress, orderItems, email, customerFullName)
        {
            PaymentMethod = payment;
        }



        // Dirección de entrega
        [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your address for delivery.")]
        [StringLength(50, MinimumLength = 10, ErrorMessage = "Delivery address must have at least 10 characters.")]
        [Display(Name = "Delivery Address")]
        public string DeliveryAddress { get; set; }


        public PaymentMethodTypes PaymentMethod { get; set; }


        [Required(ErrorMessage = "Please add at least one item to the order.")]
        [MinLength(1, ErrorMessage = "Order must have at least one item.")]
        public IList<OrderItemDTO> OrderItems { get; set; }

        // Precio total calculado

        [Display(Name = "Total Price")]
        public decimal TotalPrice
        {
            get
            {
                return OrderItems.Sum(oi => oi.TotalPrice); // Solo sumar los TotalPrice de los ítems
            }
        }

        //Email
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        // Nombre completo del cliente
        [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your UserName.")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Name and Surname must have at least 10 characters.")]
        public string CustomerFullName { get; set; }
        
        public string UserName { get; set; }



        // Sobrescribir Equals para comparar objetos
        public override bool Equals(object? obj)
        {
            return obj is OrderForCreateDTO dto &&
                   DeliveryAddress == dto.DeliveryAddress &&
                   OrderItems.SequenceEqual(dto.OrderItems) &&
                   TotalPrice == dto.TotalPrice &&
                   Email == dto.Email &&
                   CustomerFullName == dto.CustomerFullName;
                   
        }
    }
}
