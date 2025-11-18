using MeineMensa.Entities.Repositories;
using MeineMensa.Utilities;
using MeineMensa.Web.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Dynamic;
using System.Security.Claims;

namespace MeineMensa.Web.Areas.Eltern.Controllers
{
    [Area("Eltern")]
    [Authorize(Roles = SD.ElternRole)]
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
            // Get logged-in guardian
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == userId, "Students");
            if (guardian == null) return Unauthorized();

            var studentIds = guardian.Students.Select(s => s.Id).ToList();

            // Get orders for all students under this guardian
            var orders = _unitOfWork.Orders
                .GetAll(o => studentIds.Contains(o.StudentId), "OrderMeals.Meal,OrderDrinks.Drink")
                .ToList();

            // --- Stats ---
            var studentCount = guardian.Students.Count();

            var totalBalance = _unitOfWork.TopUps
                .GetAll(t => studentIds.Contains(t.StudentId))
                .Sum(t => t.Amount);

            var totalOrders = orders.Count;

            // Top 3 meals (dynamic to avoid runtime error)
            var topMeals = orders
                .SelectMany(o => o.OrderMeals)
                .GroupBy(om => om.Meal.Name)
                .Select(g =>
                {
                    dynamic d = new ExpandoObject();
                    d.MealName = g.Key;
                    d.Count = g.Count();
                    return d;
                })
                .OrderByDescending(g => g.Count)
                .Take(3)
                .ToList();

            // Top 3 drinks (dynamic to avoid runtime error)
            var topDrinks = orders
                .SelectMany(o => o.OrderDrinks)
                .GroupBy(od => od.Drink.Name)
                .Select(g =>
                {
                    dynamic d = new ExpandoObject();
                    d.DrinkName = g.Key;
                    d.Count = g.Count();
                    return d;
                })
                .OrderByDescending(g => g.Count)
                .Take(3)
                .ToList();

            // --- Pass stats to ViewBag ---
            ViewBag.StudentCount = studentCount;
            ViewBag.TotalBalance = totalBalance;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.TopMeals = topMeals;
            ViewBag.TopDrinks = topDrinks;

            return View();
        }
    }
}
