using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.RestockDTOs
{
    public class RestockForCreateDTO
    {
        public RestockForCreateDTO() { }

        public RestockForCreateDTO(string deliveryAddress, IList<RestockItemDTO> items, string managerEmail, PaymentMethodTypes paymentMethod, DateTime expectedDeliveryDate)
        {
            DeliveryAddress = deliveryAddress;
            Items = items;
            ManagerEmail = managerEmail;
            PaymentMethod = paymentMethod;
            ExpectedDeliveryDate = expectedDeliveryDate;
        }

        [Required]
        [StringLength(100, MinimumLength = 10)]
        public string DeliveryAddress { get; set; }

        [Required]
        public IList<RestockItemDTO> Items { get; set; }

        [Required]
        [EmailAddress]
        public string ManagerEmail { get; set; }

        [Required]
        public PaymentMethodTypes PaymentMethod { get; set; }

        [Required]
        public DateTime ExpectedDeliveryDate { get; set; }

        public decimal TotalPrice => Items?.Sum(i => i.TotalPrice) ?? 0;
    }

}
