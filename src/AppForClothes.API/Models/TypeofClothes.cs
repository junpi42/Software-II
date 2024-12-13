namespace AppForClothes.API.Models
{
    public class TypeofClothes
    {
        public TypeofClothes() { }

        public TypeofClothes(int id, string name, IList<Product> products)
        {
            Id = id;
            Name = name;
            Products = products ?? new List<Product>();
        }
        public TypeofClothes( string name)
        {
            
            Name = name;
            
        }
        public int Id { get; set; }

        [Required(ErrorMessage = "Type name is required.")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; }

        public IList<Product> Products { get; set; } = new List<Product>();

        public override bool Equals(object? obj)
        {
            return obj is TypeofClothes typeofClothes &&
                   Id == typeofClothes.Id &&
                   Name == typeofClothes.Name &&
                   EqualityComparer<IList<Product>>.Default.Equals(Products, typeofClothes.Products);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Products);
        }
    }
}
