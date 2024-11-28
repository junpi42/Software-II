
namespace AppForClothes.API.Models
{
    public class Category
    {
        public Category()
        {
        }
        public Category(int id, string name, IList<Product> products)
        {
            Id = id;
            Name = name;
            Products = products;
        }

        public Category(string name)
        {
            Name = name;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public IList<Product> Products { get; set; } = new List<Product>();

        public override bool Equals(object? obj)
        {
            return obj is Category category &&
                   Id == category.Id &&
                   Name == category.Name &&
                   EqualityComparer<IList<Product>>.Default.Equals(Products, category.Products);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Products);
        }
    }
}
