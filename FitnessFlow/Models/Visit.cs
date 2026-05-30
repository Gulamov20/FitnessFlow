using System;

namespace FitnessFlow.Models
{
    public class Visit
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = "";
        public int MembershipId { get; set; }
        public string MembershipName { get; set; } = "";
        public DateTime VisitDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsValid { get; set; }
    }
}