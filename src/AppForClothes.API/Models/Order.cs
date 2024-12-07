namespace AppForClothes.API.Models
{
    public class Order
    {
        public Order() { }

        // Constructor con todos los parámetros
        public Order(string id, string customerId, string shippingAddress, double totalPrice)
        {
            Id = id;  // Asignación del identificador
            CustomerId = customerId;
            ShippingAddress = shippingAddress;
            TotalPrice = totalPrice;
            
            OrderItems = new List<OrderItem>();  // Inicializando la colección como una lista vacía
        }


        // Propiedades del pedido

        public string Id { get; set; }

        public string CustomerId { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; }

        [Required]
        [Display(Name = "Total Price")]
        public double TotalPrice { get; set; }

        [Required]
        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        // Relación con OrderItems usando IList en lugar de ICollection
        public IList<OrderItem> OrderItems { get; set; }

        // Relación con ApplicationUser
        public ApplicationUser ApplicationUser { get; set; }
    }
}
