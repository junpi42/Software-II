using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.ProductDTOs
{
    public class OrderForCreateDTO
    {
        public string ClientEmail { get; set; }
        public string ShippingAddress { get; set; }
        public double TotalPrice { get; set; }
        public List<OrderItemForCreateDTO> OrderItems { get; set; }
    }

    public class OrderItemForCreateDTO
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
