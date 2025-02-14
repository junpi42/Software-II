using AppForClothes.Shared.OrderDTOs;
using System;
using System.Collections.Generic;


namespace AppForClothes.Shared.OrderDTOs
{
    public class OrderDetailDTO : OrderForCreateDTO
    {
        
        public OrderDetailDTO(int id, string deliveryAddress, IList<OrderItemDTO> orderItems, string userName, string customerFullName, DateTime orderDate)
            : base(deliveryAddress, orderItems, userName, customerFullName)
        {
            Id = id;
            OrderDate = orderDate;
        }

        public int Id { get; set; } 

        public DateTime OrderDate { get; set; } 

        public override bool Equals(object? obj)
        {
            return obj is OrderDetailDTO dto &&
                   base.Equals(obj) &&
                   (OrderDate.Subtract(dto.OrderDate) < new TimeSpan(0, 1, 0)) && 
                   Id == dto.Id;
        }
    }
}