using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using MeineMensa.Utilities;
using MeineMensa.Web.Areas.Admin.Controllers;
using MeineMensa.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace MeineMensa.Web.Areas.Eltern.Controllers
{
    [Area("Eltern")]
    [Authorize(Roles = SD.ElternRole)]
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly OrderService _orderService;
        private readonly IStringLocalizer<OrderController> _localizer;

        public OrderController(
            IUnitOfWork unitOfWork,
            OrderService orderService,
            IStringLocalizer<OrderController> localizer)
            
        {
            _unitOfWork = unitOfWork;
            _orderService = orderService;
            _localizer = localizer;
        }

        // --- Orders overview ---
        public IActionResult Index()
        {
            var guardianUserId = User.Identity.Name;
            var children = _orderService.GetChildrenOfGuardian(guardianUserId);
            return View(children);
        }


        // --- GET: Create order page ---
        public IActionResult Create(int studentId)
        {
            var student = _unitOfWork.Students.GetFirstOrDefault(s => s.Id == studentId, "TopUps,BlockedItems");
            if (student == null) return NotFound();

            ViewBag.SelectedDate = DateTime.Today;
            ViewBag.AvailableMeals = _orderService.GetAvailableMealsForStudent(studentId, DateTime.Today);
            ViewBag.AvailableDrinks = _orderService.GetAvailableDrinksForStudent(studentId);
            ViewBag.CurrentBalance = _orderService.GetTotalBalance(studentId);

            return View(student);
        }

        // --- POST: Create order ---
        [HttpPost]
        public IActionResult Create(int studentId, DateTime orderDate, int mealId, int drinkId, bool allowDebt)
        {
            // --- Prevent past date selection ---
            if (orderDate.Date < DateTime.Today)
            {
                TempData["error"] = _localizer["OrderPastDateError"];
                return RedirectToAction("Create", new { studentId });
            }

            // --- Get student with TopUps ---
            var student = _unitOfWork.Students.GetFirstOrDefault(s => s.Id == studentId, "TopUps");
            if (student == null)
            {
                TempData["error"] = _localizer["StudentNotFound"];
                return RedirectToAction("Index");
            }

            // --- Get meal and drink ---
            var meal = _unitOfWork.Meals.GetFirstOrDefault(m => m.Id == mealId);
            var drink = _unitOfWork.Drinks.GetFirstOrDefault(d => d.Id == drinkId);

            if (meal == null || drink == null)
            {
                TempData["error"] = _localizer["InvalidMealOrDrink"];
                return RedirectToAction("Create", new { studentId });
            }

            // --- Check available quantities ---
            if (meal.AvailableQuantity < 1)
            {
                TempData["error"] = string.Format(_localizer["MealOutOfStock"], meal.Name);
                return RedirectToAction("Create", new { studentId });
            }
            if (drink.AvailableQuantity < 1)
            {
                TempData["error"] = string.Format(_localizer["DrinkOutOfStock"], drink.Name);
                return RedirectToAction("Create", new { studentId });
            }

            // --- Calculate total cost and balance ---
            decimal totalCost = meal.Price + drink.Price;
            decimal totalBalance = student.TopUps.Sum(t => t.Amount);

            // --- Determine order status ---
            var orderStatus = (totalBalance >= totalCost)
                ? OrderStatus.Bezahlt      // Paid if balance sufficient
                : (allowDebt ? OrderStatus.Offen : throw new Exception("Insufficient balance and debt not allowed."));

            // --- Create order ---
            var newOrder = new Order
            {
                StudentId = studentId,
                OrderDate = orderDate,
                Status = orderStatus
            };

            newOrder.OrderMeals.Add(new OrderMeal
            {
                MealId = meal.Id,
                Quantity = 1,
                Price = meal.Price
            });

            newOrder.OrderDrinks.Add(new OrderDrink
            {
                DrinkId = drink.Id,
                Quantity = 1,
                Price = drink.Price
            });

            _unitOfWork.Orders.Add(newOrder);

            // --- Deduct balance if paid ---
            if (orderStatus == OrderStatus.Bezahlt)
            {
                decimal remaining = totalCost;
                foreach (var topUp in student.TopUps.OrderBy(t => t.Date))
                {
                    if (remaining <= 0) break;

                    if (topUp.Amount >= remaining)
                    {
                        topUp.Amount -= remaining;
                        remaining = 0;
                        _unitOfWork.Update(topUp);
                    }
                    else
                    {
                        remaining -= topUp.Amount;
                        topUp.Amount = 0;
                        _unitOfWork.Update(topUp);
                    }
                }
            }
            else if (orderStatus == OrderStatus.Offen && allowDebt)
            {
                // --- Record negative top-up for debt ---
                var negativeTopUp = new TopUp
                {
                    StudentId = studentId,
                    Amount = -totalCost,
                    Date = DateTime.Now
                };
                _unitOfWork.TopUps.Add(negativeTopUp);
            }

            // --- Update available quantities ---
            meal.AvailableQuantity -= 1;
            drink.AvailableQuantity -= 1;
            _unitOfWork.Update(meal);
            _unitOfWork.Update(drink);

            _unitOfWork.Complete();

            TempData["success"] = _localizer["OrderSuccess"];
            return RedirectToAction("Index");
        }


        // --- Ajax endpoint to get meals for a specific date ---
        [HttpGet]
        public IActionResult GetMealsForDate(int studentId, DateTime date)
        {
            var student = _unitOfWork.Students.GetFirstOrDefault(s => s.Id == studentId, "BlockedItems");
            if (student == null) return NotFound();

            var meals = _orderService.GetAvailableMealsForStudent(studentId, date)
                .Select(mp => new { Id = mp.Meal.Id, Name = mp.Meal.Name, Price = mp.Meal.Price })
                .ToList();

            return Json(meals);
        }

        // --- Ajax endpoint to get drinks ---
        [HttpGet]
        public IActionResult GetDrinksForStudent(int studentId)
        {
            var drinks = _orderService.GetAvailableDrinksForStudent(studentId)
                .Select(d => new { Id = d.Id, Name = d.Name, Price = d.Price })
                .ToList();

            return Json(drinks);
        }

        public IActionResult TestMenuPlans()
        {           
            var plans = _unitOfWork.MenuPlans.GetAll(null, "Meal").ToList();
           
            var output = string.Join("<br/>", plans.Select(p =>
                $"ID: {p.Id} | Date: {p.Date:yyyy-MM-dd} | Meal: {p.Meal?.Name ?? "No Meal"} | Price: {p.Meal?.Price ?? 0} €"
            ));

            return Content(output, "text/html");
        }


    }
}