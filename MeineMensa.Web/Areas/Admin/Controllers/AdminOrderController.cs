using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace MeineMensa.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.AdminRole)]
    public class AdminOrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<AdminOrderController> _localizer;

        public AdminOrderController(IUnitOfWork unitOfWork, IStringLocalizer<AdminOrderController> localizer)
            

        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
        }

        // --- GET: All Orders ---
        public IActionResult Index(int page = 1)
        {
            int pageSize = 10;

            // Get all orders with related entities
            var orders = _unitOfWork.Orders
                .GetAll(null, "Student,Student.Guardian.User,OrderMeals.Meal,OrderDrinks.Drink")
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            // Pass page info to ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalOrders = orders.Count();

            return View(orders);
        }


        // --- GET: Order Details ---
        public IActionResult Details(int id)
        {
            var order = _unitOfWork.Orders.GetFirstOrDefault(o => o.Id == id,
                "Student,Student.Guardian.User,Student.School,OrderMeals.Meal,OrderDrinks.Drink,Student.TopUps");

            if (order == null)
                return NotFound();

            return View(order);
        }

        // --- POST: Update Order Status ---
        [HttpPost]
        public IActionResult UpdateStatus(int orderId, OrderStatus newStatus)
        {
            var order = _unitOfWork.Orders.GetFirstOrDefault(o => o.Id == orderId);

            if (order == null)
                return NotFound();

            order.Status = newStatus;
            _unitOfWork.Complete();

            TempData["SuccessMessage"] = _localizer["OrderStatusUpdated"];
            return RedirectToAction("Index");
        }

        // --- POST: Cancel Order and Refund ---
        [HttpPost]
        public IActionResult CancelOrder(int orderId)
        {
            // Get the order including student, top-ups, meals, and drinks
            var order = _unitOfWork.Orders.GetFirstOrDefault(o => o.Id == orderId, "Student.TopUps,OrderMeals.Meal,OrderDrinks.Drink");
            if (order == null)
                return NotFound();

            if (order.Status == OrderStatus.Abgebrochen)
            {
                TempData["ErrorMessage"] = _localizer["OrderAlreadyCancelled"];
                return RedirectToAction("Details", new { id = orderId });
            }

            // --- Refund total price to student's top-ups ---
            decimal totalPrice = order.OrderMeals.Sum(m => m.Price * m.Quantity)
                               + order.OrderDrinks.Sum(d => d.Price * d.Quantity);

            var lastTopUp = order.Student.TopUps
                            .OrderByDescending(t => t.Date)
                            .FirstOrDefault();

            if (lastTopUp != null)
            {
                lastTopUp.Amount += totalPrice;
                _unitOfWork.Update(lastTopUp);
            }
            else
            {
                var newTopUp = new TopUp
                {
                    StudentId = order.StudentId,
                    Amount = totalPrice,
                    Date = DateTime.Now
                };
                _unitOfWork.TopUps.Add(newTopUp);
            }

            // --- Restore quantities for meals ---
            foreach (var orderMeal in order.OrderMeals)
            {
                orderMeal.Meal.AvailableQuantity += orderMeal.Quantity;
                _unitOfWork.Update(orderMeal.Meal);
            }

            // --- Restore quantities for drinks ---
            foreach (var orderDrink in order.OrderDrinks)
            {
                orderDrink.Drink.AvailableQuantity += orderDrink.Quantity;
                _unitOfWork.Update(orderDrink.Drink);
            }

            // --- Change order status to Cancelled ---
            order.Status = OrderStatus.Abgebrochen;
            _unitOfWork.Update(order);

            // Commit all changes
            _unitOfWork.Complete();

            TempData["SuccessMessage"] = _localizer["OrderCancelledRefunded"];
            return RedirectToAction("Details", new { id = orderId });
        }

    }
}
