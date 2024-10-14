namespace AppForClothes.API.Models
{
    public class CartItem
    {
        public int CartItemId { get; set; }

        // Relación con el carrito
        public int CartId { get; set; }
        public Cart Cart { get; set; }

        // Relación con el producto
        public int ProductId { get; set; }
        

        // Cantidad de este producto en el carrito
        public int Quantity { get; set; }
    }
}