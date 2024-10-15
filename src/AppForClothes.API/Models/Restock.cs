
namespace AppForClothes.API.Models
{
    public class Restock
    {

        public Restock() { }
        public Restock(int restockId, string deliveryAddress, PaymentMethodTypes paymentMethod, double totalPrice, DateTime restockDate, Manager manager, List<RestockProduct> restockProducts)
        {
            RestockId = restockId;
            DeliveryAddress = deliveryAddress;
            PaymentMethod = paymentMethod;
            TotalPrice = totalPrice;
            RestockDate = restockDate;
            Manager = manager;
            RestockProducts = restockProducts;
        }

        public Restock(string deliveryAddress, PaymentMethodTypes paymentMethod, double totalPrice, DateTime restockDate, Manager manager, List<RestockProduct> restockProducts)
        {
            DeliveryAddress = deliveryAddress;
            PaymentMethod = paymentMethod;
            TotalPrice = totalPrice;
            RestockDate = restockDate;
            Manager = manager;
            RestockProducts = restockProducts;
        }

        [Key]
        public int RestockId { get; set; }

        [Required]
        public string DeliveryAddress { get; set; }

        [Required]
        public PaymentMethodTypes PaymentMethod { get; set; }

        public double TotalPrice { get; set; }
        public DateTime RestockDate { get; set; }

        [Required]
        public Manager Manager { get; set; }

        public List<RestockProduct> RestockProducts { get; set; } = new List<RestockProduct>();

        public override bool Equals(object? obj)
        {
            return obj is Restock restock &&
                   RestockId == restock.RestockId &&
                   DeliveryAddress == restock.DeliveryAddress &&
                   PaymentMethod == restock.PaymentMethod &&
                   TotalPrice == restock.TotalPrice &&
                   RestockDate == restock.RestockDate &&
                   EqualityComparer<Manager>.Default.Equals(Manager, restock.Manager) &&
                   EqualityComparer<List<RestockProduct>>.Default.Equals(RestockProducts, restock.RestockProducts);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(RestockId, DeliveryAddress, PaymentMethod, TotalPrice, RestockDate, Manager, RestockProducts);
        }
    }

    public enum PaymentMethodTypes
    {
        CreditCard,
        PayPal,
        Cash
    }
}
