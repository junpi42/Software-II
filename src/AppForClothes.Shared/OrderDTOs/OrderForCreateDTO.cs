using AppForClothes.Shared.OrderDTOs;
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
        public OrderForCreateDTO()
        {
            OrderItems = new List<OrderItemDTO>();
        }

        // Constructor con inicialización completa
        public OrderForCreateDTO(string deliveryAddress, IList<OrderItemDTO> orderItems, string userName, string customerFullName)
        {
            DeliveryAddress = deliveryAddress ?? throw new ArgumentNullException(nameof(deliveryAddress));
            OrderItems = orderItems ?? throw new ArgumentNullException(nameof(orderItems));
            UserName = userName ?? throw new ArgumentNullException(nameof(userName));
            CustomerFullName = customerFullName ?? throw new ArgumentNullException(nameof(customerFullName));
            
        }

        

        // Dirección de entrega
        [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your address for delivery.")]
        [StringLength(50, MinimumLength = 10, ErrorMessage = "Delivery address must have at least 10 characters.")]
        [Display(Name = "Delivery Address")]
        public string DeliveryAddress { get; set; }

        // Lista de ítems del pedido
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

        // Nombre de usuario
        [Required]
        [EmailAddress]
        public string UserName { get; set; }

        // Nombre completo del cliente
        [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your Name and Surname.")]
        [StringLength(50, MinimumLength = 10, ErrorMessage = "Name and Surname must have at least 10 characters.")]
        public string CustomerFullName { get; set; }
        
        



        // Sobrescribir Equals para comparar objetos
        public override bool Equals(object? obj)
        {
            return obj is OrderForCreateDTO dto &&
                   DeliveryAddress == dto.DeliveryAddress &&
                   OrderItems.SequenceEqual(dto.OrderItems) &&
                   TotalPrice == dto.TotalPrice &&
                   UserName == dto.UserName &&
                   CustomerFullName == dto.CustomerFullName;
                   
        }
    }
}
