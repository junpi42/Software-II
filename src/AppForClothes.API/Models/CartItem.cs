using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using System.Text;

namespace AppForClothes.API.Models
{
    public class CartItem
    {

        public int CartId { get; set; }
        public Cart Cart
        {
            get => default;
            set
            {
            }
        }

        public Product Product
        {
            get => default;
            set
            {
            }
        }
    }
}