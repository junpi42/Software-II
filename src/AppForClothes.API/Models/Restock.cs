namespace AppForClothes.API.Models
{
    public class Restock
    {

        public Restock() { }
        public Restock(int restockId, string deliveryAddress, double totalPrice, DateTime restockDate, ApplicationUser applicationUser, List<RestockProduct> restockProducts)
        {
            RestockId = restockId;
            DeliveryAddress = deliveryAddress;
            
            TotalPrice = totalPrice;
            RestockDate = restockDate;
            ApplicationUser = applicationUser;
            RestockProducts = restockProducts;
        }

        public Restock(string deliveryAddress, double totalPrice, DateTime restockDate, ApplicationUser applicationUser, List<RestockProduct> restockProducts)
        {
            DeliveryAddress = deliveryAddress;
            
            TotalPrice = totalPrice;
            RestockDate = restockDate;
            ApplicationUser = applicationUser;
            RestockProducts = restockProducts;
        }

        [Key]
        public int RestockId { get; set; }

        [Required]
        public string DeliveryAddress { get; set; }

        [Required]
        public PaymentMethodTypes PaymentMethod { get; set; }

        [Required]
        public RestockStates RestockState { get; set; }

        public double TotalPrice { get; set; }
        public DateTime RestockDate { get; set; }

        public DateOnly ExpectedDeliveryDate { get; set; }

        [Required]
        public ApplicationUser ApplicationUser { get; set; }

        public List<RestockProduct> RestockProducts { get; set; } = new List<RestockProduct>();

        public override bool Equals(object? obj)
        {
            return obj is Restock restock &&
                   RestockId == restock.RestockId &&
                   DeliveryAddress == restock.DeliveryAddress &&
                   
                   TotalPrice == restock.TotalPrice &&
                   RestockDate == restock.RestockDate &&
                   EqualityComparer<ApplicationUser>.Default.Equals(ApplicationUser, restock.ApplicationUser) &&
                   EqualityComparer<List<RestockProduct>>.Default.Equals(RestockProducts, restock.RestockProducts);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(RestockId, DeliveryAddress, PaymentMethod, TotalPrice, RestockDate, ApplicationUser, RestockProducts);
        }
    }

   
}
