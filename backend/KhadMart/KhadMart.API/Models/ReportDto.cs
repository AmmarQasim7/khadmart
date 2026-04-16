namespace KhadMart.API.Models
{
    public class ReportDto
    {
        public int TotalFarmers { get; set; }
        public int VerifiedFarmers { get; set; }
        public int TotalBookings { get; set; }
        public int ApprovedBookings { get; set; }
        public int RejectedBookings { get; set; }
        public decimal TotalPayments { get; set; }
        public Dictionary<string, int> SeasonalDemand { get; set; } = new();
    }
}