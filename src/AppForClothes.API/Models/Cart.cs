using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using System.Text;



namespace AppForClothes.API.Models
{
    public class Cart {

        public Cart()
        {
        }
    
        public Cart(int cartId, int numberofClothes, ICollection<CartItem> boughtClothes, float totalAmount)
        {
            CartId = cartId;
            NumberofClothes = numberofClothes;
            BoughtClothes = boughtClothes;
            TotalAmount = totalAmount;
        }

        public Cart(int numberofClothes, ICollection<CartItem> boughtClothes, float totalAmount)
        {
            NumberofClothes = numberofClothes;
            BoughtClothes = boughtClothes;
            TotalAmount = totalAmount;
        }

        public int CartId { get; set; }  

        
        public int NumberofClothes { get; set; }

        // Total amount for the cart
        public float TotalAmount { get; set; }
        public ICollection<CartItem> BoughtClothes { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Cart cart &&
                   CartId == cart.CartId &&
                   NumberofClothes == cart.NumberofClothes &&
                   TotalAmount == cart.TotalAmount;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CartId, NumberofClothes, TotalAmount);
        }
    }
}