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
        public CartItem()
        {
            
        }
        public CartItem(int cartId)
        {
            CartId = cartId;
        }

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

        public override bool Equals(object? obj)
        {
            return obj is CartItem item &&
                   CartId == item.CartId &&
                   EqualityComparer<Cart>.Default.Equals(Cart, item.Cart) &&
                   EqualityComparer<Product>.Default.Equals(Product, item.Product);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CartId, Cart, Product);
        }
    }
}