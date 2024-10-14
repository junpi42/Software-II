namespace AppForClothes.API.Models
{
    public class Supplier
    {

        [Key] public string Email { get; set; }
        [Display(Name = "Name and Surname")] public string Name { get; set; }
        public string TelephoneNumber { get; set; }

    }
}
