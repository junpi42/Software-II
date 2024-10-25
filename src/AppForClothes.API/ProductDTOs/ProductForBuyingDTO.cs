namespace AppForClothes.API.ProductDTOs
{
    public class ProductForBuyingDTO
    {


        //you have to change the signature to add the Category an ad variables TODO without def
        public ProductForBuyingDTO(int id, string name, string category, DateTime? lastRental)
        {
            Id = id;
            Name = name;
            Category = category;
            lastRentalDate= lastRental;
        }

        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "Name can not be longer than 50 characters.")]
        public string Name { get; set; }

        public string Category {  get; set; }
        public DateTime? LastRentalTime { get; set; }
    }
}
