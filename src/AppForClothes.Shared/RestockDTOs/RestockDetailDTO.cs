using AppForClothes.Shared.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.RestockDTOs
{
    public class RestockDetailDTO : RestockForCreateDTO
    {
        public RestockDetailDTO() { }

        public RestockDetailDTO(int id, string deliveryAddress, IList<RestockItemDTO> items, string managerEmail, PaymentMethodTypes paymentMethod, DateTime expectedDeliveryDate, DateTime restockDate)
            : base(deliveryAddress, items, managerEmail, paymentMethod, expectedDeliveryDate)
        {
            Id = id;
            RestockDate = restockDate;
            //ManagerEmail = managerEmail;
        }

        public int Id { get; set; }

        public DateTime RestockDate { get; set; }

        //public string ManagerEmail { get; set; }
    }
}