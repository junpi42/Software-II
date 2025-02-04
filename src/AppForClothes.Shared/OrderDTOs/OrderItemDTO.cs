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
        public OrderItemDTO() 
        {
            

        }



        public OrderItemDTO(string name, decimal priceForPurchase, string type, int quantity)
        {
            
            Name = name ?? throw new ArgumentNullException(nameof(name));
            PriceForPurchase = priceForPurchase;
            Type = type ?? throw new ArgumentNullException(nameof(type));
            Quantity = quantity;
        }

        public OrderItemDTO(int productID, string name, decimal priceForPurchase, string type, int quantity,string size) :this(name,priceForPurchase,type,quantity)
        {
            Size = size ?? "Unknown";
            ProductID = productID;

        }

        public decimal TotalPrice
        {
            get
            {
                return PriceForPurchase * Quantity;
            }
        }


        public int ProductID { get; set; }


        [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters.")]
        public string Name { get; set; }

        public string Size { get; set; }

       


        [Display(Name = "Price For Purchase")]
        [Precision(10, 2)]
        public decimal PriceForPurchase { get; set; }

        public string Type { get; set; }

        [Required]
        //this is defined to check that at least one movie is bought
        [Range(1, Double.MaxValue, ErrorMessage = "You must provide a valid quantity")]
        public int Quantity { get; set; }

        public override bool Equals(object obj)
        {
            return obj is OrderItemDTO model &&
                ProductID == model.ProductID &&
                PriceForPurchase == model.PriceForPurchase &&
                Quantity == model.Quantity &&
                Type == model.Type &&
                Name == model.Name &&
                Size == model.Size;
        }
    }

}
