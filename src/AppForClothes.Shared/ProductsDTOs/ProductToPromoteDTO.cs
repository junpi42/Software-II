using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.ProductsDTOs
{
    public class ProductToPromoteDTO
    {
        public ProductToPromoteDTO(int id, string name, decimal sellPrice)
        {
            Id = id;
            Name = name;
            SellPrice = sellPrice;
        }
        public int Id { get; set; }

        [StringLength(40, ErrorMessage = "Name too long")]
        public string Name { get; set; }

        public decimal SellPrice { get; set; }
    }
}
