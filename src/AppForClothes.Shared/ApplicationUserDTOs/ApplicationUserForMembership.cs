using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AppForClothes.API.ProductDTOs
{
    public class ApplicationUserForMembershipDTO
    {
        public ApplicationUserForMembershipDTO()
        {
        }

        public ApplicationUserForMembershipDTO(string id, string name, string surname, string email, float totalSpending, string personalizedMessage)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Surname = surname ?? throw new ArgumentNullException(nameof(surname));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            TotalSpending = totalSpending;
            PersonalizedMessage = personalizedMessage ?? string.Empty;

            // Provide defaults or leave them out if they are not needed
            MembershipName = string.Empty;
            ApplicableDiscounts = 0;
            StartDate = DateTime.MinValue;
            EndDate = DateTime.MinValue;
            Status = string.Empty;
        }

        public string Id { get; set; }

        [StringLength(50, ErrorMessage = "Name cannot be longer than 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Surname cannot be longer than 50 characters.")]
        public string Surname { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [DataType(DataType.Currency)]
        [Display(Name = "Total Spending")]
        [Range(0, double.MaxValue, ErrorMessage = "Total spending cannot be negative.")]
        public float TotalSpending { get; set; }

        [Display(Name = "Membership Name")]
        public string MembershipName { get; set; }

        [DataType(DataType.Currency)]
        [Display(Name = "Applicable Discounts")]
        public decimal ApplicableDiscounts { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Personalized Message")]
        public string PersonalizedMessage { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is ApplicationUserForMembershipDTO dto &&
                   Id == dto.Id &&
                   Name == dto.Name &&
                   Surname == dto.Surname &&
                   Email == dto.Email &&
                   TotalSpending == dto.TotalSpending &&
                   MembershipName == dto.MembershipName &&
                   ApplicableDiscounts == dto.ApplicableDiscounts &&
                   StartDate == dto.StartDate &&
                   EndDate == dto.EndDate &&
                   Status == dto.Status &&
                   PersonalizedMessage == dto.PersonalizedMessage;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Surname, Email);
        }
    }
}
