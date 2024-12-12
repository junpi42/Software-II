using Microsoft.AspNetCore.Identity;
using Microsoft.Identity.Client;
namespace AppForClothes.API.Models
{
    public class ApplicationUser : IdentityUser
    {

        public string Name { get; set; }
        public string Surname { get; set; }
        public string Address { get; set; }


        public float TotalSpending { get; set; }

        public MembershipCustomer MembershipCustomer { get; set; }
        //public MembershipCustomer Membership { get; set; }

        public ApplicationUser(string id, string name, string surname, string userName) 
        {
            Id = id;
            Name = name;
            Surname = surname;
            Email = userName;
        }
        public ApplicationUser(string id, string name, string surname, string address, string userName, string password, float totalSpending, MembershipCustomer membershipCustomer)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Address = address;
            Email = userName;
            PasswordHash = password;
            TotalSpending = totalSpending;
            MembershipCustomer = membershipCustomer;
        }

        public ApplicationUser(string name, string surname, string address, string userName, string password, float totalSpending, MembershipCustomer membershipCustomer)
            : this(name, surname, userName, totalSpending)
        {

            Address = address;
       
            PasswordHash = password;
      
            MembershipCustomer = membershipCustomer;
        }

        public ApplicationUser(string name, string surname, string userName, float totalSpending)
        {
            Name = name;
            Surname = surname;
            Email = userName;
            UserName = userName;
            TotalSpending = totalSpending;
   
        }

        public ApplicationUser(string name, string surname, string userName, float totalSpending, string id)
            :this(name,surname, userName, totalSpending)
        {
            Id = id;
        }

        public ApplicationUser()
        {
        }

        

        public override bool Equals(object? obj)
        {
            return obj is ApplicationUser customer &&
                   Id == Id &&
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