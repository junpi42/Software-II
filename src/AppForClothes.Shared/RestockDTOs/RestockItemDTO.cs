using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.RestockDTOs
{
    public class RestockItemDTO
    {
        public RestockItemDTO() { }

        public RestockItemDTO(int productSuppliedId, string name, string brand, string size, int quantity, decimal price)
        {
            ProductSuppliedId = productSuppliedId;
            Name = name;
            Brand = brand;
            Size = size;
            Quantity = quantity;
            Price = price;
        }

        public int ProductSuppliedId { get; set; } // clave para vincular RestockProduct

        public string Name { get; set; }

        public string Brand { get; set; }

        public string Size { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [DataType(DataType.Currency)]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        public decimal TotalPrice => Price * Quantity;

    }
}
