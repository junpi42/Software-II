using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.MembershipDTOs
{
    public class MembershipForCreate
    {
        [Required]
        public string MembershipName { get; set; }

        [Required]
        public StatusTypes Status { get; set; }

        [Required]
        public string MembershipDescription { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal ApplicableDiscounts { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public int? PromotionId { get; set; }
        public List<MembershipCustomerForMembership> Customers { get; set; }
    }

    public enum StatusTypes
    {
        Silver,
        Gold,
        Platinum
    }
}