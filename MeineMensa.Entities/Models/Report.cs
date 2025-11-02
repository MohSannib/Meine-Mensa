namespace MeineMensa.Entities.Models
{
    public class Report
    {
        public int Id { get; set; }
        public DateTime ReportDate { get; set; }
        public string ReportType { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalStudents { get; set; }
        public int LowStockItems { get; set; }
        public string Notes { get; set; }
    }
}
