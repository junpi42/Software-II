
namespace AppForClothes.API.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public float TotalSpending { get; set; }

        public Membership Membership { get; set; }

        public ICollection<Order> Orders
        {
            get;
            set
            {
            }
        }

        public Customer(int id, string name, string email, string password, float totalSpending, Membership membership)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
            TotalSpending = totalSpending;
            Membership = membership;
        }

        public Customer(string name, string email, string password, float totalSpending, Membership membership)
        {
            Name = name;
            Email = email;
            Password = password;
            TotalSpending = totalSpending;
            Membership = membership;
        }

        public Customer()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is Customer customer &&
                   Id == customer.Id &&
                   Name == customer.Name &&
                   Email == customer.Email &&
                   Password == customer.Password &&
                   TotalSpending == customer.TotalSpending;
                  
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Email, Password, TotalSpending, Membership);
        }
    }

}
