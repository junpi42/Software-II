using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.ProductsDTOs
{
    public class ProductToPromoteDTO
    {
        public ProductToPromoteDTO()
        {
        }

        public ProductToPromoteDTO(int id, string name, decimal sellPrice, string category)
        {
            Id = id;
            Name = name;
            SellPrice = sellPrice;
          
            Category = category;
        }
        public int Id { get; set; }

        [StringLength(40, ErrorMessage = "Name too long")]
        public string Name { get; set; }

        

        [DataType(DataType.Currency)]
        [Range(0.1, 300, ErrorMessage = "Sell price must be greater than or equal to 0.1 and lower or equal than 300")]
        public decimal SellPrice { get; set; }

        public string Category { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is ProductToPromoteDTO dTO &&
                   Id == dTO.Id &&
                   Name == dTO.Name &&
                   SellPrice == dTO.SellPrice &&
                   Category == dTO.Category;
        }
    }
}
