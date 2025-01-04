
namespace AppForClothes.API.Models
{
    public class Brand
    {
        public Brand()
        {
        }
        public Brand(string name)
        {
            Name = name;
        }

        
        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "Brand name cannot be longer than 50 characters.", MinimumLength = 4)]
        public string Name { get; set; }

        public IList<Product> Products { get; set; } = new List<Product>();

        public override bool Equals(object? obj)
        {
            return obj is Brand brand &&
                   Id == brand.Id &&
                   Name == brand.Name;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name);
        }
    }
}
