using MeineMensa.DataAccess.Data;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.DataAccess.Implementation
{
    public class ReportRepository : GenericRepository<Report>, IReportRepository
    {
        private readonly ApplicationDbContext _context;

        public ReportRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public Report GenerateDailyReport(DateTime reportDate)
        {
            // Total orders placed on the given date
            var totalOrders = _context.Orders
                                .Where(o => o.OrderDate.Date == reportDate.Date)
                                .Count();

            // Total revenue from meals and drinks
            var totalRevenue = _context.Orders
                                .Where(o => o.OrderDate.Date == reportDate.Date)
                                .Sum(o => (decimal?)o.OrderMeals.Sum(m => m.Price * m.Quantity)
                                           + o.OrderDrinks.Sum(d => d.Price * d.Quantity)) ?? 0;

            // Total students who ordered on that date
            var totalStudents = _context.Orders
                                .Where(o => o.OrderDate.Date == reportDate.Date)
                                .Select(o => o.StudentId)
                                .Distinct()
                                .Count();

            // Low stock items: remaining quantity < threshold (100 grams for example)
            var lowStockItems = _context.Inventories
                                .Where(i =>
                                    (i.InventoryPurchases.Sum(p => p.QuantityAdded * i.UnitToGramFactor)
                                     - i.InventoryUsages.Sum(u => u.QuantityUsed)) < 100
                                )
                                .Count();

            // Create new report
            var report = new Report
            {
                ReportDate = reportDate,
                ReportType = "Daily",
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                TotalStudents = totalStudents,
                LowStockItems = lowStockItems,
                Notes = "Auto-generated report"
            };

            _context.Reports.Add(report);
            _context.SaveChanges();

            return report;
        }

        public IEnumerable<Report> GetAllReports()
        {
            return _context.Reports
                           .OrderByDescending(r => r.ReportDate)
                           .ToList();
        }

        public Report GetReportById(int id)
        {
            return _context.Reports.FirstOrDefault(r => r.Id == id);
        }
    }
}
