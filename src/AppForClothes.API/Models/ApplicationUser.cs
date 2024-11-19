using Microsoft.AspNetCore.Identity;
namespace AppForClothes.API.Models
{
    public class ApplicationUser
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public float TotalSpending { get; set; }

        public MembershipCustomer MembershipCustomer { get; set; }
        //public MembershipCustomer Membership { get; set; }

        public ApplicationUser() { }

        public ApplicationUser(int id, string name, string surname, string address, string email, string password, float totalSpending, MembershipCustomer membershipCustomer)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Address = address;
            Email = email;
            Password = password;
            TotalSpending = totalSpending;
            MembershipCustomer = membershipCustomer;
        }






        public override bool Equals(object? obj)
        {
            return obj is ApplicationUser user &&
                   Id == user.Id &
                   Name == user.Name &&
                   Surname == user.Surname &&
                   Email == user.Email &&
                   Password == user.Password &&
                   TotalSpending == user.TotalSpending;

        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Email, Password, TotalSpending, MembershipCustomer);
        }
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
        public float TotalSpending { get; set; }

        public Membership Membership { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public ApplicationUser(string name, string email, float totalSpending, Membership membership)
        {
            Name = name;
            Email = email; 
            TotalSpending = totalSpending;
            Membership = membership;
        }

        public ApplicationUser()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is ApplicationUser user &&
                   Id == user.Id &&
                   Name == user.Name &&
                   Email == user.Email &&
                   TotalSpending == user.TotalSpending;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Email, TotalSpending, Membership);
        }
    }
}
