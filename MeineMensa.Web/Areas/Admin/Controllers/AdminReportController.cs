using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using MeineMensa.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MeineMensa.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.AdminRole)]
    public class AdminReportController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminReportController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // --- Index: list all reports ---
        public IActionResult Index()
        {
            var reports = _unitOfWork.Reports.GetAll()
                .OrderByDescending(r => r.ReportDate)
                .Select(r => new ReportVM
                {
                    Id = r.Id,
                    ReportDate = r.ReportDate,
                    ReportType = r.ReportType,
                    TotalOrders = r.TotalOrders,
                    TotalRevenue = r.TotalRevenue,
                    TotalStudents = r.TotalStudents,
                    LowStockItems = r.LowStockItems,
                    Notes = r.Notes
                })
                .ToList();

            return View(reports);
        }

        // --- Create GET ---
        public IActionResult Create()
        {
            var vm = new ReportVM();
            return View(vm);
        }

        // --- Create POST ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ReportVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            // --- Determine report date range based on selected type ---
            DateTime start = DateTime.Today;
            DateTime end = start;

            switch (vm.ReportType)
            {
                case "Daily":
                    start = DateTime.Today;
                    end = start;
                    break;
                case "Weekly":
                    start = DateTime.Today; // or start of week if you prefer
                    end = start.AddDays(6);
                    break;
                case "Monthly":
                    start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); // first day of month
                    end = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month));
                    break;
                case "Yearly":
                    start = new DateTime(DateTime.Today.Year, 1, 1); // first day of year
                    end = new DateTime(DateTime.Today.Year, 12, 31);  // last day of year
                    break;
            }


            // --- Fetch orders that are completed or paid within date range ---
            var orders = _unitOfWork.Orders.GetAll(
                o => (o.Status == OrderStatus.Abgeschlossen || o.Status == OrderStatus.Bezahlt) &&
                     o.OrderDate.Date >= start.Date &&
                     o.OrderDate.Date <= end.Date,
                "OrderMeals,OrderDrinks,Student"
            );

            // --- Calculate total revenue from meals and drinks ---
            decimal totalRevenue = orders.Sum(o =>
                o.OrderMeals.Sum(m => m.Price * m.Quantity) +
                o.OrderDrinks.Sum(d => d.Price * d.Quantity)
            );

            // --- Count unique students who made orders ---
            int totalStudents = orders
                .Select(o => o.StudentId)
                .Distinct()
                .Count();

            // --- Calculate low stock items (remaining quantity < 50g) ---
            int lowStockItems = _unitOfWork.Inventories.GetAll(
                null,
                "InventoryPurchases,InventoryUsages"
            )
            .Count(i =>
            {
                // sum of purchased units in grams
                var totalPurchasedGrams = i.InventoryPurchases.Sum(p => p.QuantityAdded) * i.UnitToGramFactor;

                // sum of used quantity in grams
                var totalUsedGrams = i.InventoryUsages.Sum(u => u.QuantityUsed);

                // remaining quantity in grams
                var remainingGrams = totalPurchasedGrams - totalUsedGrams;

                return remainingGrams < 50;
            });


            // --- Create report entity ---
            var report = new Report
            {
                ReportDate = DateTime.Now,
                ReportType = vm.ReportType,
                TotalOrders = orders.Count(),
                TotalRevenue = totalRevenue,
                TotalStudents = totalStudents,
                LowStockItems = lowStockItems,
                Notes = $"Report from {start:dd.MM.yyyy} to {end:dd.MM.yyyy}"
            };

            // --- Save report to database ---
            _unitOfWork.Reports.Add(report);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        // --- Details of a report ---
        public IActionResult Details(int id)
        {
            var report = _unitOfWork.Reports.GetFirstOrDefault(r => r.Id == id);
            if (report == null) return NotFound();

            var vm = new ReportVM
            {
                Id = report.Id,
                ReportDate = report.ReportDate,
                ReportType = report.ReportType,
                TotalOrders = report.TotalOrders,
                TotalRevenue = report.TotalRevenue,
                TotalStudents = report.TotalStudents,
                LowStockItems = report.LowStockItems,
                Notes = report.Notes
            };

            return View(vm);
        }

        // --- Print view for report ---
        public IActionResult Print(int id)
        {
            // --- Get the report by ID ---
            var report = _unitOfWork.Reports.GetFirstOrDefault(r => r.Id == id);
            if (report == null) return NotFound();

            // --- Parse report period from Notes ---
            // Notes format: "Report from dd.MM.yyyy to dd.MM.yyyy"
            var dates = report.Notes.Split("from")[1].Split("to");
            DateTime start = DateTime.ParseExact(dates[0].Trim(), "dd.MM.yyyy", null);
            DateTime end = DateTime.ParseExact(dates[1].Trim(), "dd.MM.yyyy", null);

            // --- Fetch all orders in the period (Paid or Completed) with meals, drinks, and student info ---
            var orders = _unitOfWork.Orders.GetAll(
                o => (o.Status == OrderStatus.Bezahlt || o.Status == OrderStatus.Abgeschlossen) &&
                     o.OrderDate.Date >= start.Date &&
                     o.OrderDate.Date <= end.Date,
                "OrderMeals.Meal,OrderDrinks.Drink,Student"
            );

            // --- Build the ReportVM safely ---
            var vm = new ReportVM
            {
                Id = report.Id,
                ReportDate = report.ReportDate,
                ReportType = report.ReportType,
                TotalOrders = orders.Count(),
                TotalRevenue = orders.Sum(o =>
                    (o.OrderMeals?.Sum(m => m.Price * m.Quantity) ?? 0) +
                    (o.OrderDrinks?.Sum(d => d.Price * d.Quantity) ?? 0)
                ),
                TotalStudents = orders.Select(o => o.StudentId).Distinct().Count(),
                LowStockItems = _unitOfWork.Inventories.GetAll()
                                    .Count(i => i.InventoryPurchases.Sum(p => p.QuantityAdded * i.UnitToGramFactor)
                                              - i.InventoryUsages.Sum(u => u.QuantityUsed) < 50),
                Notes = report.Notes,
                OrderMeals = orders.SelectMany(o => o.OrderMeals ?? new List<OrderMeal>())
                                   .Where(m => m.Meal != null)
                                   .Select(m => new OrderMealVM
                                   {
                                       MealId = m.MealId,
                                       MealName = m.Meal.Name,
                                       Quantity = m.Quantity,
                                       Price = m.Price
                                   }).ToList(),
                OrderDrinks = orders.SelectMany(o => o.OrderDrinks ?? new List<OrderDrink>())
                                    .Where(d => d.Drink != null)
                                    .Select(d => new OrderDrinkVM
                                    {
                                        DrinkId = d.DrinkId,
                                        DrinkName = d.Drink.Name,
                                        Quantity = d.Quantity,
                                        Price = d.Price
                                    }).ToList()
            };

            return View(vm);
        }
        // --- GET: Delete confirmation page ---
        public IActionResult Delete(int id)
        {
            var report = _unitOfWork.Reports.GetFirstOrDefault(r => r.Id == id);
            if (report == null) return NotFound();

            var vm = new ReportVM
            {
                Id = report.Id,
                ReportDate = report.ReportDate,
                ReportType = report.ReportType,
                TotalOrders = report.TotalOrders,
                TotalRevenue = report.TotalRevenue,
                TotalStudents = report.TotalStudents,
                LowStockItems = report.LowStockItems,
                Notes = report.Notes
            };

            return View(vm);
        }

        // --- POST: Delete confirmed ---
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var report = _unitOfWork.Reports.GetFirstOrDefault(r => r.Id == id);
            if (report == null) return NotFound();

            _unitOfWork.Reports.Remove(report);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }


    }
}
