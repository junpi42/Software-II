using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using System.Text;

namespace AppForClothes.API.Models
{
    public class Campaign
    {
        public Campaign() { }

        public Campaign(int campaignId, string name, DateTime startDate, DateTime endDate, ICollection<Promotion> promotions)
        {
            CampaignId = campaignId;
            Name = name;
            StartDate = startDate;
            EndDate = endDate;
            Promotions = promotions;
        }

        public Campaign(string name, DateTime startDate, DateTime endDate, ICollection<Promotion> promotions)
        {
            Name = name;
            StartDate = startDate;
            EndDate = endDate;
            Promotions = promotions;
        }
        public int CampaignId { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ICollection<Promotion> Promotions { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Campaign campaign &&
                   CampaignId == campaign.CampaignId &&
                   Name == campaign.Name &&
                   StartDate == campaign.StartDate &&
                   EndDate == campaign.EndDate;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CampaignId, Name, StartDate, EndDate);
        }
    }
}
