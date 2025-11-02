using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;

namespace MeineMensa.Web.Services
{
    public class GuardianReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GuardianReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public GuardianReport GenerateReport(int guardianId, int studentId, string periodType)
        {
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.Id == guardianId, "Students");
            if (guardian == null) throw new Exception("Guardian not found.");

            Student student = null;
            if (studentId > 0)
            {
                student = _unitOfWork.Students.GetFirstOrDefault(s => s.Id == studentId && s.GuardianId == guardianId);
                if (student == null) throw new Exception("Student not found.");
            }

            DateTime startDate = periodType switch
            {
                "Weekly" => DateTime.Now.AddDays(-7),
                "Monthly" => DateTime.Now.AddMonths(-1),
                "Yearly" => DateTime.Now.AddYears(-1),
                _ => throw new Exception("Invalid period type.")
            };

            // --- Fetch only completed orders ---
            var orders = _unitOfWork.Orders.GetAll(o =>
                o.OrderDate >= startDate &&
                o.Student.GuardianId == guardianId &&
                (student == null || o.StudentId == studentId) &&
                o.Status == OrderStatus.Abgeschlossen,  // Only completed
                "OrderMeals.Meal,OrderDrinks.Drink,Student"
            );

            int totalOrders = orders.Count();
            decimal totalSpent = orders.Sum(o =>
                o.OrderMeals.Sum(m => m.Price * m.Quantity) +
                o.OrderDrinks.Sum(d => d.Price * d.Quantity));

            int totalStudents = student == null ? guardian.Students.Count() : 1;

            var favoriteMeal = orders
                .SelectMany(o => o.OrderMeals)
                .Where(m => m.Meal != null)
                .GroupBy(m => m.Meal.Name)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? "No favorite meal";

            var report = new GuardianReport
            {
                GuardianId = guardianId,
                StudentId = studentId > 0 ? studentId : null,
                ReportDate = DateTime.Now,
                PeriodType = periodType,
                TotalOrders = totalOrders,
                TotalSpent = totalSpent,
                TotalStudents = totalStudents,
                FavoriteMeal = favoriteMeal,
                Notes = "Automatically generated report"
            };

            _unitOfWork.GuardianReports.Add(report);
            _unitOfWork.Complete();

            return report;
        }


    }
}
