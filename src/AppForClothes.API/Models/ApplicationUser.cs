using Microsoft.AspNetCore.Identity;
namespace AppForClothes.API.Models
{
    public class ApplicationUser : IdentityUser
    {

        public ApplicationUser()
        {
        }

        

        public ApplicationUser(int id, string name, string surname, string address, string email, string password, float totalSpending, MembershipCustomer membershipCustomer)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Address = address;
            Email = email;    
        }

        
       
       


        public override bool Equals(object? obj)
        {
            return obj is ApplicationUser user &&
                   Id == user.Id &&
                   Name == user.Name &&
                   Surname == user.Surname &&
                   Email == user.Email;
        }


        

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Email,Surname);
        }
    }
}
