namespace AppForClothes.API.Models
{
    public class Cart
    {
        public int CartId { get; set; }

        // Relación con el usuario/cliente
        public string UserId { get; set; }

        // Relación uno a muchos con los productos
        public ICollection<CartItem> CartItems { get; set; }

        // Total del carrito
        public decimal TotalAmount;
        
    }
}