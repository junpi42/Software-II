namespace AppForClothes.API.Models
{
    public class Restock
    {

        [Key]
        public int RestockId { get; set; }

        [Required]
        public string DeliveryAddress { get; set; }

        [Required]
        public PaymentMethodTypes PaymentMethod { get; set; }

        public double TotalPrice { get; set; }
        public DateTime RestockDate { get; set; }

    }

    public enum PaymentMethodTypes
    {
        CreditCard,
        PayPal,
        Cash
    }
}
