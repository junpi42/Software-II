
namespace AppForClothes.API.Models
{
    public class Manager
    {

        public Manager() { }
        public Manager(string email, string name, string telephoneNumber, string address, IList<Restock> restocks)
        {
            Email = email;
            Name = name;
            TelephoneNumber = telephoneNumber;
            Address = address;
            Restocks = restocks;
        }

        public Manager(string name, string telephoneNumber, string address, IList<Restock> restocks)
        {
            Name = name;
            TelephoneNumber = telephoneNumber;
            Address = address;
            Restocks = restocks;
        }

        [Key] public string Email { get; set; }
        [Display(Name = "Name and Surname")] public string Name { get; set; }
        public string TelephoneNumber { get; set; }
        [StringLength(9, ErrorMessage = "Telephone Number cannot be longer than 9 characters", MinimumLength = 9)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your address")] public string Address { get; set; }

        public IList<Restock> Restocks { get; set; }


        public override bool Equals(object? obj)
        {
            return obj is Manager manager &&
                   Email == manager.Email &&
                   Name == manager.Name &&
                   TelephoneNumber == manager.TelephoneNumber &&
                   Address == manager.Address &&
                   EqualityComparer<IList<Restock>>.Default.Equals(Restocks, manager.Restocks);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Email, Name, TelephoneNumber, Address, Restocks);
        }
    }
}
