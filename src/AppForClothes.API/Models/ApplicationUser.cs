using Microsoft.AspNetCore.Identity;
namespace AppForClothes.API.Models
{
    public class ApplicationUser:IdentityUser
    {

        public string Name { get; set; }
        public string Surname { get; set; }
        public string Address {  get; set; }


        public float TotalSpending { get; set; }

        public MembershipCustomer MembershipCustomer { get; set; }
        //public MembershipCustomer Membership { get; set; }

        public ApplicationUser(string id, string name, string surname, string address, string email, string password, float totalSpending, MembershipCustomer membershipCustomer)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Address = address;  
            Email = email;
            PasswordHash = password;
            TotalSpending = totalSpending;
            MembershipCustomer = membershipCustomer;
        }

        public ApplicationUser(string name, string surname, string address, string email, string password, float totalSpending, MembershipCustomer membershipCustomer)
        {
            Name = name;
            Surname = surname;
            Address = address;
            Email = email;
            PasswordHash = password;
            TotalSpending = totalSpending;
            MembershipCustomer = membershipCustomer;
        }

        public ApplicationUser(string name, string surname, string email, float totalSpending, string id)
        {       
            Name = name;
            Surname = surname;     
            Email = email;
            TotalSpending = totalSpending;
            Id = id;
        }

        public ApplicationUser()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is ApplicationUser customer &&
                   Id == customer.Id &&
                   Name == customer.Name &&
                   Surname == customer.Surname &&
                   Email == customer.Email &&
                   PasswordHash == customer.PasswordHash &&
                   TotalSpending == customer.TotalSpending;
                  
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Email, PasswordHash, TotalSpending, MembershipCustomer);
        }
    }

}
