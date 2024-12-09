using AppForClothes.Shared.OrderDTOs;
using System;
using System.Collections.Generic;


namespace AppForClothes.Shared.OrderDTOs
{
    public class OrderDetailDTO : OrderForCreateDTO
    {
        public OrderDetailDTO() { }

        public OrderDetailDTO(int id, string deliveryAddress, IList<OrderItemDTO> orderItems, string userName, string customerFullName, DateTime orderDate)
            : base(deliveryAddress, orderItems, userName, customerFullName)
        {
            Id = id;
            OrderDate = orderDate;
        }

        public int Id { get; set; } // ID del pedido

        public DateTime OrderDate { get; set; } // Fecha del pedido

        public override bool Equals(object? obj)
        {
            return obj is OrderDetailDTO dto &&
                   base.Equals(obj) &&
                   (OrderDate.Subtract(dto.OrderDate) < new TimeSpan(0, 1, 0)) && // Comparación de fecha con tolerancia de 1 minuto
                   Id == dto.Id;
        }
    }
}