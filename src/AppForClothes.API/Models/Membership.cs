using System;
using System.Collections.Generic;

namespace AppForClothes.API.Models
{
    public class Membership
    {
        public Membership(int membershipId, string membershipName, string membershipDescription, decimal applicableDiscounts, DateTime startDate, DateTime endDate, string personalizedMessage, int promotionId)
        {
            MembershipId = membershipId;
            MembershipName = membershipName;
            MembershipDescription = membershipDescription;
            ApplicableDiscounts = applicableDiscounts;
            StartDate = startDate;
            EndDate = endDate;
            PersonalizedMessage = personalizedMessage;
            PromotionId = promotionId;
        }



        public Membership()
        {
        }

        public Membership(string membershipName, string membershipDescription, decimal applicableDiscounts, DateTime startDate, DateTime endDate, string personalizedMessage, int promotionId)
        {
            MembershipName = membershipName;
            MembershipDescription = membershipDescription;
            ApplicableDiscounts = applicableDiscounts;
            StartDate = startDate;
            EndDate = endDate;
            PersonalizedMessage = personalizedMessage;
            PromotionId = promotionId;
        }

        public int MembershipId { get; set; }

        public string MembershipName { get; set; }
        public string MembershipDescription { get; set; }
        public decimal ApplicableDiscounts { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string PersonalizedMessage { get; set; }

        public MembershipCustomer MembershipCustomer { get; set; }

        public int? PromotionId { get; set; }
        public ICollection<Promotion> Promotions { get; set; }



       

        public override bool Equals(object? obj)
        {
            return obj is Membership membership &&
                   MembershipId == membership.MembershipId &&
                   MembershipName == membership.MembershipName &&
                   MembershipDescription == membership.MembershipDescription &&
                   ApplicableDiscounts == membership.ApplicableDiscounts &&
                   StartDate == membership.StartDate &&
                   EndDate == membership.EndDate &&
                   PersonalizedMessage == membership.PersonalizedMessage &&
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
            hash.Add(PersonalizedMessage);
            hash.Add(PromotionId);
            return hash.ToHashCode();
        }
    }
}
