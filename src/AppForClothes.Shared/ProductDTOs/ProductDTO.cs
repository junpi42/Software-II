using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.ProductDTOs
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Genre { get; set; }
        public string Size { get; set; }
        public string ClothingType { get; set; }
        public decimal SellPrice { get; set; }
    }
}
