using System;
using System.Collections.Generic;

namespace AppForClothes.API.Models
{
    public class Membership
    {
        public Membership(int membershipId, string membershipName, enum status, string membershipDescription, decimal applicableDiscounts, DateTime startDate, DateTime endDate, int promotionId)
        {
            MembershipId = membershipId;
            MembershipName = membershipName;
            MembershipDescription = membershipDescription;
            ApplicableDiscounts = applicableDiscounts;
            StartDate = startDate;
            EndDate = endDate;
            Status = status;
           
            PromotionId = promotionId;
        }



        public Membership()
        {
        }

        public Membership(string membershipName, enum status, string membershipDescription, decimal applicableDiscounts, DateTime startDate, DateTime endDate, int promotionId)
        {
            MembershipName = membershipName;
            MembershipDescription = membershipDescription;
            ApplicableDiscounts = applicableDiscounts;
            StartDate = startDate;
            EndDate = endDate;
            Status = status;
            
            PromotionId = promotionId;
        }

        public int MembershipId { get; set; }

        public string MembershipName { get; set; }
        public string MembershipDescription { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ApplicableDiscounts { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public enum Status
        {
            Silver,
            Gold,
            Platinum
        }

        public class Membership
        {
            public int Id { get; set; }
            public MembershipType Type { get; set; }
        }



        public IList<MembershipCustomer> MembershipCustomer { get; set; }

        public int? PromotionId { get; set; }
        public IList<Promotion> Promotions { get; set; }



       

        public override bool Equals(object? obj)
        {
            return obj is Membership membership &&
                   MembershipId == membership.MembershipId &&
                   MembershipName == membership.MembershipName &&
                   MembershipDescription == membership.MembershipDescription &&
                   ApplicableDiscounts == membership.ApplicableDiscounts &&
                   StartDate == membership.StartDate &&
                   EndDate == membership.EndDate &&
                   MembershipCustomer == membership.MembershipCustomer &&
                   
                   PromotionId == membership.PromotionId;
        }

        public override int GetHashCode()
        {
            HashCode hash = new HashCode();
            hash.Add(MembershipId);
            hash.Add(MembershipName);
            hash.Add(MembershipDescription);
            hash.Add(ApplicableDiscounts);
            hash.Add(StartDate);
            hash.Add(EndDate);
            
            hash.Add(PromotionId);
            return hash.ToHashCode();
        }
    }
}
