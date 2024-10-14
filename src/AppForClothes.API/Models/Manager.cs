namespace AppForClothes.API.Models
{
    public class Manager
    {
        [Key] public string Email { get; set; }
        [Display(Name = "Name and Surname")] public string Name { get; set; }
        public string TelephoneNumber { get; set; }
        [StringLength(9, ErrorMessage = "Telephone Number cannot be longer than 9 characters", MinimumLength = 9)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your address")] public string Address { get; set; }


    }
}
