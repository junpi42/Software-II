using Microsoft.AspNetCore.Identity;
namespace AppForClothes.API.Models
{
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