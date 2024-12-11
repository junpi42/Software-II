using System;
using System.Collections.Generic;


namespace AppForClothes.API.Models
{
    public class Membership
    {
        public Membership(string customerName, string CustomerUsername ,int membershipId, string membershipName, StatusTypes status, string membershipDescription, decimal applicableDiscounts, DateTime startDate, DateTime endDate, int promotionId)
        {
            MembershipId = membershipId;
            MembershipName = membershipName;
            MembershipDescription = membershipDescription;
            ApplicableDiscounts = applicableDiscounts;
            StartDate = startDate;
            EndDate = endDate;
            Status= status;
            
           
            PromotionId = promotionId;
        }



        public Membership()
        {
        }
        public Membership(string membershipName)
        {
            MembershipName = membershipName;
        }

        public Membership(string customerName, string customerUsername, string membershipName, string membershipDescription, StatusTypes status, decimal applicableDiscounts, DateTime startDate, DateTime endDate, int promotionId)
        {
            CustomerName = customerName;
            CustomerUsername = customerUsername;
            MembershipName = membershipName;
            MembershipDescription = membershipDescription;
            ApplicableDiscounts = applicableDiscounts;
            StartDate = startDate;
            EndDate = endDate;
            Status = status;


            PromotionId = promotionId;
        }

        public Membership( string membershipName, string membershipDescription, StatusTypes status, decimal applicableDiscounts, DateTime startDate, DateTime endDate, int promotionId)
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
        public string CustomerName { get; set; }
        public string CustomerUsername { get; set; }


        

  

        


        public IList<MembershipCustomer> MembershipCustomer { get; set; }

        public int? PromotionId { get; set; }
        public IList<Promotion> Promotions { get; set; }

        [Display(Name = "Status")]
        public StatusTypes Status { get; set; }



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
    public enum StatusTypes
            {
                Silver,
                Gold,
                Platinum
            }

}


