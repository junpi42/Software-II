

namespace AppForClothes.API.Models
{
    public class Supplier
    {
        public Supplier() { }

        public Supplier(string name, string telephoneNumber, IList<ProductSupplied> productSupplied)
        {
            Name = name;
            TelephoneNumber = telephoneNumber;
            ProductSupplied = productSupplied;
        }

        public Supplier(string email, string name, string telephoneNumber, IList<ProductSupplied> productSupplied)
        {
            Email = email;
            Name = name;
            TelephoneNumber = telephoneNumber;
            ProductSupplied = productSupplied;
        }

        [Key] public string Email { get; set; }
        [Display(Name = "Name and Surname")] public string Name { get; set; }
        public string TelephoneNumber { get; set; }
        public IList<ProductSupplied> ProductSupplied { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Supplier supplier &&
                   Email == supplier.Email &&
                   Name == supplier.Name &&
                   TelephoneNumber == supplier.TelephoneNumber &&
                   EqualityComparer<IList<ProductSupplied>>.Default.Equals(ProductSupplied, supplier.ProductSupplied);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Email, Name, TelephoneNumber, ProductSupplied);
        }
    }
}
