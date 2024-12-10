namespace AppForClothes.API.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Precision(10, 2)]
        public decimal TotalPrice { get; set; }

        public DateTime OrderDate { get; set; }

        [DataType(DataType.MultilineText)]
        [Display(Name = "Delivery Address")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your address for delivery")]
        public string DeliveryAddress { get; set; }

        public string CustomerUserName { get; set; }

        public string CustomerNameSurname { get; set; }

        public ApplicationUser ApplicationUser { get; set; }

        public IList<OrderItem> OrderItems { get; set; }

        [Display(Name = "Payment Method")]
        public PaymentMethodTypes PaymentMethod { get; set; }

        public Order()
        {
            OrderItems = new List<OrderItem>();
        }

        public Order(int orderId, string username, string customerNameSurname, ApplicationUser applicationUser, string deliveryAddress,
            DateTime orderDate, IList<OrderItem> orderItems, PaymentMethodTypes paymentMethod) :
            this(username, customerNameSurname, applicationUser, deliveryAddress, orderDate, orderItems, paymentMethod)
        {
            Id = orderId;
        }

        public Order(string username, string customerNameSurname, ApplicationUser applicationUser, string deliveryAddress,
            DateTime orderDate, IList<OrderItem> orderItems, PaymentMethodTypes paymentMethod)
        {
            TotalPrice = decimal.Round(orderItems.Sum(oi => oi.Price * oi.Quantity), 2);

            
            OrderDate = orderDate;
            DeliveryAddress = deliveryAddress;
            OrderItems = orderItems;
            CustomerNameSurname = customerNameSurname;
            CustomerUserName = username;
            ApplicationUser = applicationUser;
            PaymentMethod = paymentMethod;
        }

        // Propiedades del pedido

        public Order(string username, string customerNameSurname, ApplicationUser applicationUser, string deliveryAddress,
            DateTime orderDate, IList<OrderItem> orderItems)
        {
            TotalPrice = decimal.Round(orderItems.Sum(oi => oi.Price * oi.Quantity), 2);

        public int CustomerId { get; set; }

            OrderDate = orderDate;
            DeliveryAddress = deliveryAddress;
            OrderItems = orderItems;
            CustomerNameSurname = customerNameSurname;
            CustomerUserName = username;
            ApplicationUser = applicationUser;

        }
        public override bool Equals(object? obj)
        {
            return obj is Order order &&
                   Id == order.Id &&
                   TotalPrice == order.TotalPrice &&
                   // Verificar que no hayan pasado más de 1 minuto entre las fechas
                   (this.OrderDate.Subtract(order.OrderDate) < new TimeSpan(0, 1, 0)) &&
                   CustomerUserName == order.CustomerUserName &&
                   ApplicationUser == order.ApplicationUser &&
                   CustomerNameSurname == order.CustomerNameSurname &&
                   DeliveryAddress == order.DeliveryAddress &&
                   EqualityComparer<IList<OrderItem>>.Default.Equals(OrderItems, order.OrderItems) &&
                   PaymentMethod == order.PaymentMethod;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, OrderDate);
        }
    }

    public enum PaymentMethodTypes
    {
        CreditCard,
        PayPal,
        Cash
    }
}