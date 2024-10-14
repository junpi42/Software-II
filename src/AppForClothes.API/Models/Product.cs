namespace AppForClothes.API.Models
{
    public class Product
    {

        [Key] public int Id { get; set; }
        public string Name { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        [Range(0, float.MaxValue, ErrorMessage = "Minimum price is 0 ")]
        [Display(Name = "Supplier Purchase Price")]
        public double PurchasePrice { get; set; }


    }
}
