namespace AppForClothes.API.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string MembershipStatus { get; set; }
        public float TotalSpending { get; set; }
    }

}
