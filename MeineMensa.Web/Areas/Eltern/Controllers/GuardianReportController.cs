using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using MeineMensa.Utilities;
using MeineMensa.Web.Areas.Admin.Controllers;
using MeineMensa.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace MeineMensa.Web.Areas.Eltern.Controllers
{
    [Area("Eltern")]
    [Authorize(Roles = SD.ElternRole)]
    public class GuardianReportController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GuardianReportService _reportService;
        private readonly IStringLocalizer<GuardianReportController> _localizer;

        public GuardianReportController(
            IUnitOfWork unitOfWork,
            GuardianReportService reportService,
            IStringLocalizer<GuardianReportController> localizer)
            
        {
            _unitOfWork = unitOfWork;
            _reportService = reportService;
            _localizer = localizer;
        }

        // GET: GuardianReport
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == userId);
            if (guardian == null)
                return Unauthorized();

            var reports = _unitOfWork.GuardianReports
                .GetAll(r => r.GuardianId == guardian.Id, "Student,Guardian");

            var vmList = reports.Select(r => new GuardianReportVM
            {
                Id = r.Id,
                GuardianId = r.GuardianId,
                GuardianName = r.Guardian?.User?.UserName ?? "",
                StudentName = r.Student != null ? $"{r.Student.FirstName} {r.Student.LastName}" : "—",
                ReportDate = r.ReportDate,
                PeriodType = r.PeriodType,
                TotalOrders = r.TotalOrders,
                TotalSpent = r.TotalSpent,
                TotalStudents = r.TotalStudents,
                FavoriteMeal = r.FavoriteMeal,
                Notes = r.Notes
            }).ToList();

            return View(vmList);
        }

        // GET: GuardianReport/Create
        public IActionResult Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == userId, "Students");
            if (guardian == null)
                return Unauthorized();

            var model = new GuardianReportVM
            {
                GuardianId = guardian.Id,
                StudentsSelectList = guardian.Students
                    .Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                    {
                        Value = s.Id.ToString(),
                        Text = $"{s.FirstName} {s.LastName}"
                    }).ToList(),
                PeriodTypesSelectList = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
                {
                    new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Weekly", Text = "Weekly" },
                    new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Monthly", Text = "Monthly" },
                    new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Yearly", Text = "Yearly" }
                }
            };

            return View(model);
        }

        // POST: GuardianReport/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GuardianReportVM model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == userId, "Students");
            if (guardian == null)
                return Unauthorized();

            if (!ModelState.IsValid)
            {
                // Reload dropdowns if invalid
                model.StudentsSelectList = guardian.Students
                    .Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                    {
                        Value = s.Id.ToString(),
                        Text = $"{s.FirstName} {s.LastName}"
                    }).ToList();

                model.PeriodTypesSelectList = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
                {
                    new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Weekly", Text = "Weekly" },
                    new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Monthly", Text = "Monthly" },
                    new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Yearly", Text = "Yearly" }
                };

                return View(model);
            }

            try
            {
                _reportService.GenerateReport(
                    guardian.Id,
                    model.StudentId ?? 0,
                    model.PeriodType
                );
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                // Reload dropdowns
                model.StudentsSelectList = guardian.Students
                    .Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                    {
                        Value = s.Id.ToString(),
                        Text = $"{s.FirstName} {s.LastName}"
                    }).ToList();

                model.PeriodTypesSelectList = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
                {
                    new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Weekly", Text = "Weekly" },
                    new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Monthly", Text = "Monthly" },
                    new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Yearly", Text = "Yearly" }
                };

                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: GuardianReport/Details/5
        public IActionResult Details(int id)
        {
            var report = _unitOfWork.GuardianReports
                .GetFirstOrDefault(r => r.Id == id, "Student,Guardian");

            if (report == null)
                return NotFound();

            return View(report); 
        }

        // GET: GuardianReport/Print/5
        public IActionResult Print(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == userId);
            if (guardian == null) return Unauthorized();

            var report = _unitOfWork.GuardianReports.GetFirstOrDefault(
                r => r.Id == id && r.GuardianId == guardian.Id,
                "Student,Guardian"
            );

            if (report == null) return NotFound();

            // --- Fetch completed orders in the report period ---
            var startDate = report.ReportDate.AddDays(-1); // adjust if needed
            var orders = _unitOfWork.Orders.GetAll(
                o => o.Status == OrderStatus.Abgeschlossen &&
                     o.Student.GuardianId == guardian.Id &&
                     (report.StudentId == null || o.StudentId == report.StudentId),
                "OrderMeals.Meal,OrderDrinks.Drink,Student"
            );

            // --- Build VM for printing ---
            var vm = new GuardianReportVM
            {
                Id = report.Id,
                GuardianId = report.GuardianId,
                GuardianName = report.Guardian?.User?.UserName ?? "",
                StudentName = report.Student != null ? $"{report.Student.FirstName} {report.Student.LastName}" : "—",
                ReportDate = report.ReportDate,
                PeriodType = report.PeriodType,
                TotalOrders = orders.Count(),
                TotalSpent = orders.Sum(o => o.OrderMeals.Sum(m => m.Price * m.Quantity) +
                                             o.OrderDrinks.Sum(d => d.Price * d.Quantity)),
                TotalStudents = orders.Select(o => o.StudentId).Distinct().Count(),
                FavoriteMeal = report.FavoriteMeal,
                Notes = report.Notes,
                OrderMeals = orders.SelectMany(o => o.OrderMeals)
                                   .Where(m => m.Meal != null)
                                   .Select(m => new OrderMealVM
                                   {
                                       MealId = m.MealId,
                                       MealName = m.Meal.Name,
                                       Quantity = m.Quantity,
                                       Price = m.Price
                                   }).ToList(),
                OrderDrinks = orders.SelectMany(o => o.OrderDrinks)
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

        // --- GET: GuardianReport/Delete/5
        public IActionResult Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == userId);
            if (guardian == null)
                return Unauthorized();

            var report = _unitOfWork.GuardianReports
                .GetFirstOrDefault(r => r.Id == id && r.GuardianId == guardian.Id, "Student");
            if (report == null)
                return NotFound();

            
            var vm = new GuardianReportVM
            {
                Id = report.Id,
                GuardianId = report.GuardianId,
                GuardianName = report.Guardian?.User?.UserName ?? "",
                StudentId = report.StudentId,
                StudentName = report.Student != null ? $"{report.Student.FirstName} {report.Student.LastName}" : "—",
                ReportDate = report.ReportDate,
                PeriodType = report.PeriodType,
                TotalOrders = report.TotalOrders,
                TotalSpent = report.TotalSpent,
                TotalStudents = report.TotalStudents,
                FavoriteMeal = report.FavoriteMeal,
                Notes = report.Notes
            };

            return View(vm);
        }

        // --- POST: GuardianReport/DeleteConfirmed/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == userId);
            if (guardian == null)
                return Unauthorized();

            var report = _unitOfWork.GuardianReports
                .GetFirstOrDefault(r => r.Id == id && r.GuardianId == guardian.Id);
            if (report == null)
                return NotFound();

            _unitOfWork.GuardianReports.Remove(report);
            _unitOfWork.Complete();

            TempData["success"] = _localizer["GuardianReportDeleted"];
            return RedirectToAction(nameof(Index));
        }

    }
}
