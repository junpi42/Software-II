namespace AppForClothes.API.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }

        // n to n relation
        public ICollection<Promotion> Promotions { get; set; }

        public Promotion Promotion
        {
            get => default;
            set
            {
            }
        }
    }

}
