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
        public CartItem() { }

        public CartItem(int id, int cartId, int productId)
        {
            id = Id;
            CartId = cartId;
            ProductId = productId;
        }

        public int Id { get; set; }
        public int CartId { get; set; }
        public int ProductId { get; set; } // Nueva clave foránea para Product

        public Cart Cart { get; set; }
        public Product Product { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is CartItem item &&
                   CartId == item.CartId &&
                   ProductId == item.ProductId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CartId, ProductId);
        }
    }

}