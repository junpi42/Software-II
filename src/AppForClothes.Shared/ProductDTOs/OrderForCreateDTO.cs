using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AppForMovies.Shared.OrderDTOs
{
    public class PurchaseForCreateDTO
    {
        public PurchaseForCreateDTO()
        {
            PurchaseItems = new List<OrderItemDTO>();
        }

        public PurchaseForCreateDTO(string deliveryAddress, IList<OrderItemDTO> purchaseItems, string userName, string nameSurname, PaymentMethodTypes paymentMethod)
        {
            DeliveryAddress = deliveryAddress ?? throw new ArgumentNullException(nameof(deliveryAddress));
            PurchaseItems = purchaseItems ?? throw new ArgumentNullException(nameof(purchaseItems));
            UserName = userName ?? throw new ArgumentNullException(nameof(userName));
            NameSurname = nameSurname ?? throw new ArgumentNullException(nameof(nameSurname));
            PaymentMethod = paymentMethod;
        }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your address for delivery")]
        [StringLength(50, MinimumLength = 10, ErrorMessage = "Delivery address must have at least 10 characters.")]
        [Display(Name = "Delivery Address")]
        public string DeliveryAddress { get; set; }


        public IList<OrderItemDTO> PurchaseItems { get; set; }

        [Display(Name = "Total Price")]
        public decimal TotalPrice
        {
            get
            {
                return PurchaseItems.Sum(pi => pi.Quantity * pi.PriceForPurchase);
            }
        }

        [Required]
        [EmailAddress]
        public string UserName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your Name and Surname")]
        [StringLength(50, MinimumLength = 10, ErrorMessage = "Name and Surname must have at least 10 characters")]

        public string NameSurname { get; set; }

        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PaymentMethodTypes PaymentMethod { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is PurchaseForCreateDTO dTO &&
                   DeliveryAddress == dTO.DeliveryAddress &&
                   PurchaseItems.SequenceEqual(dTO.PurchaseItems) &&
                   TotalPrice == dTO.TotalPrice &&
                   UserName == dTO.UserName &&
                   NameSurname == dTO.NameSurname &&
                   PaymentMethod == dTO.PaymentMethod;
        }
    }
}
