using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Utilities;
using MeineMensa.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MeineMensa.Web.Areas.Mitarbeiter.Controllers
{
    [Area("Mitarbeiter")]
    [Authorize(Roles = SD.MitarbeiterRole)]
    public class MitarbeiterOrderController : Controller
    {
        private readonly MitarbeiterOrderService _orderService;

        public MitarbeiterOrderController(MitarbeiterOrderService orderService)
        {
            _orderService = orderService;
        }

        public IActionResult Index(string? studentName, string? barcode, int page = 1)
        {
            int pageSize = 10; // 10 orders per page

            var ordersQuery = _orderService.GetOrders(studentName, barcode).AsQueryable();

            // --- Order by newest first ---
            ordersQuery = ordersQuery.OrderByDescending(o => o.OrderDate);

            int totalOrders = ordersQuery.Count();

            var orders = ordersQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalOrders / pageSize);

            return View(orders);
        }


        public IActionResult Details(int orderId)
        {
            var order = _orderService.GetOrderDetails(orderId);
            if (order == null)
                return NotFound();

            return View(order);
        }

        [HttpPost]
        public IActionResult CompleteOrder(int orderId)
        {
            _orderService.MarkOrderAsCompleted(orderId);
            return RedirectToAction("Details", new { orderId });
        }
    }
}
