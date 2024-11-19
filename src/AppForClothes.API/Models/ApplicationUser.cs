using Microsoft.AspNetCore.Identity;
namespace AppForClothes.API.Models
{
    public class ApplicationUser

    {
        
        

        public Membership Membership { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public float TotalSpending { get; set; }

        public MembershipCustomer MembershipCustomer { get; set; }
        //public MembershipCustomer Membership { get; set; }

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

        public ApplicationUser(string name, string surname, string address, string email, string password, float totalSpending, MembershipCustomer membershipCustomer)
        {
            Name = name;
            Surname = surname;
            Address = address;
            Email = email;
            Password = password;
            TotalSpending = totalSpending;
            MembershipCustomer = membershipCustomer;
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
                   Password == customer.Password &&
                   TotalSpending == customer.TotalSpending;

        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Email, Password, TotalSpending, MembershipCustomer);
        }
      

            

            
        }

    }

