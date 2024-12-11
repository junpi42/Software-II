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

        public ApplicationUserForMembershipDTO(string id, string name, string surname, string email, decimal totalSpending,
            string membershipName, decimal applicableDiscounts, DateTime startDate, DateTime endDate,
            string status, string personalizedMessage)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Surname = surname ?? throw new ArgumentNullException(nameof(surname));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            TotalSpending = totalSpending;
            MembershipName = membershipName ?? throw new ArgumentNullException(nameof(membershipName));
            ApplicableDiscounts = applicableDiscounts;
            StartDate = startDate;
            EndDate = endDate;
            Status = status ?? throw new ArgumentNullException(nameof(status));
            PersonalizedMessage = personalizedMessage ?? throw new ArgumentNullException(nameof(personalizedMessage));
        }

        public string Id { get; set; }

        [StringLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "El apellido no puede tener más de 50 caracteres.")]
        public string Surname { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [DataType(DataType.Currency)]
        [Display(Name = "Gasto Total")]
        [Range(0, double.MaxValue, ErrorMessage = "El gasto total no puede ser negativo.")]
        public decimal TotalSpending { get; set; }

        [Display(Name = "Nombre de Membresía")]
        public string MembershipName { get; set; }

        [DataType(DataType.Currency)]
        [Precision(10, 2)]
        [Display(Name = "Descuentos Aplicables")]
        public decimal ApplicableDiscounts { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Inicio")]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Finalización")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Estado")]
        public string Status { get; set; }

        [Display(Name = "Mensaje Personalizado")]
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
