namespace AppForClothes.API.Models
{
    public class Supplier
    {
        public Supplier() { }

        public Supplier(string email, string name, string telephoneNumber)
        {
            Email = email;
            Name = name;
            TelephoneNumber = telephoneNumber;
        }

        public int Id { get; set; }

        [Display(Name = "EmailAddress")] public string Email { get; set; }
        [Display(Name = "Name and Surname")] public string Name { get; set; }
        public string TelephoneNumber { get; set; }
        public IList<ProductSupplied> ProductSupplied { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Supplier supplier &&
                   Email == supplier.Email &&
                   Name == supplier.Name &&
                   TelephoneNumber == supplier.TelephoneNumber;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Email, Name, TelephoneNumber);
        }
    }
}
