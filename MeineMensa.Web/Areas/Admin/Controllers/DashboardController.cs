using MeineMensa.Entities.Repositories;
using MeineMensa.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace MeineMensa.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.AdminRole)]
    public class DashboardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<DashboardController> _localizer;

        public DashboardController(IUnitOfWork unitOfWork, IStringLocalizer<DashboardController> localizer)
            
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;

        }

        public IActionResult Index()
        {
            // Summary statistics
            ViewBag.TotalMeals = _unitOfWork.Meals.GetAll().Count();
            ViewBag.TotalUsers = _unitOfWork.Users.GetAll().Count();
            ViewBag.TotalSchools = _unitOfWork.Schools.GetAll().Count();

            // Accurate low inventory calculation
            ViewBag.LowInventory = _unitOfWork.Inventories.GetAll(null, "InventoryPurchases,InventoryUsages")
                .Where(i =>
                {
                    var totalPurchasedGrams = i.InventoryPurchases.Sum(p => p.QuantityAdded * i.UnitToGramFactor);
                    var totalUsedGrams = i.InventoryUsages.Sum(u => u.QuantityUsed);
                    var remainingGrams = totalPurchasedGrams - totalUsedGrams;
                    return remainingGrams < 50;
                })
                .Count();

            // Doughnut chart for meal types
            var mealGroups = _unitOfWork.MenuPlans.GetAll(null, "Meal")
                .GroupBy(mp => mp.MealType)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToList();
            ViewBag.MealTypesLabels = mealGroups.Select(m => m.Type).ToList();
            ViewBag.MealTypesData = mealGroups.Select(m => m.Count).ToList();

            // Bar chart for inventory usage last 6 months
            var usages = _unitOfWork.InventoryUsages.GetAll(null, "Inventory").ToList();

            var last6Months = Enumerable.Range(0, 6)
                .Select(i => new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-i))
                .Reverse()
                .ToList();

            ViewBag.InventoryMonths = last6Months.Select(d => d.ToString("MMM yyyy")).ToList();

            ViewBag.InventoryQuantities = last6Months
                .Select(m => usages
                    .Where(u => u.UsageDate.Year == m.Year && u.UsageDate.Month == m.Month)
                    .Sum(u => u.QuantityUsed * u.Inventory.UnitToGramFactor)
                )
                .ToList();

            return View();
        }

    }
}
