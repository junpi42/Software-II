using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AppForMovies.Shared.OrderDTOs
{
    public class PurchaseDetailDTO : OrderForCreateDTO
    {
        public PurchaseDetailDTO() { }

        public PurchaseDetailDTO(int id, string deliveryAddress, IList<OrderItemDTO> purchaseItems, string userName, string nameSurname, PaymentMethodTypes paymentMethod, DateTime purchaseDate) :
            base(deliveryAddress, purchaseItems, userName, nameSurname, paymentMethod)
        {
            Id = id;
            PurchaseDate = purchaseDate;
        }

        public int Id { get; set; }

        public DateTime PurchaseDate { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is OrderDetailDTO dTO &&
                   base.Equals(obj) &&
                   (PurchaseDate.Subtract(dTO.PurchaseDate) < new TimeSpan(0, 1, 0)) &&
                   Id == dTO.Id;
        }
    }
}
