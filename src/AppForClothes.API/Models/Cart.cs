using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using System.Text;



namespace AppForClothes.API.Models
{
    public class Cart
    {
        public int CartId { get; set; }  

        
        public int NumberofClothes { get; set; }

        
        public ICollection<CartItem> BoughtClothes { get; set; }  

        // Total amount for the cart
        public float TotalAmount { get; set; } 
    }
}