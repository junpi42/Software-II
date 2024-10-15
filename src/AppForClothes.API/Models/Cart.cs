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

        

        public int NumberofClothes {  get; set; }


        
        

        public IList<CartItem> boughtClotes
        {
            get => default;
            set
            {
            }
        }

        


        // Total del carrito
        public float TotalAmount;
        
    }
}