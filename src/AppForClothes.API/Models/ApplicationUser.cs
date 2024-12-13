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
       
        
        public ApplicationUser()
        {
        }

        public ApplicationUser(string name, string surname, string userName,string address) 
        {
            
            Name = name;
            Surname = surname;
            Address = address;
            UserName = userName;
            
        }
        public ApplicationUser(string name, string surname, string userName, string address,string email)
        {

           Email = email;

        }

        public ApplicationUser(string name, string surname,string address, string userName, float totalSpending):this(name,surname,userName,address)
        {
            
            Email = userName;
            TotalSpending = totalSpending;

        }
        public ApplicationUser(string id, string name, string surname, string address, string userName, string password, float totalSpending, MembershipCustomer membershipCustomer)
            : this(name,surname,userName,address)
        {
            Id = id; 
            Email = userName;
            PasswordHash = password;
            TotalSpending = totalSpending;
            MembershipCustomer = membershipCustomer;
        }

        public ApplicationUser(string name, string surname, string address, string userName, string password, float totalSpending, MembershipCustomer membershipCustomer)
            : this(name, surname, address,userName, totalSpending)
        {

            
       
            PasswordHash = password;
      
            MembershipCustomer = membershipCustomer;
        }

       
        //Solo lo usa ella para crear usuarios nuevos en SeedData.        Deberiamos cambiarlos y eliminar este constructor
        public ApplicationUser(string name, string surname, string userName, float totalSpending, string id)
            
        {
            Name = name;
            Surname = surname;
            UserName = userName;
            TotalSpending=totalSpending;
            Id = id;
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