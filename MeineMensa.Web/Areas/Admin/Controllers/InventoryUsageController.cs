using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using MeineMensa.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace MeineMensa.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.AdminRole)]
    public class InventoryUsageController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<InventoryUsageController> _localizer;

        public InventoryUsageController(IUnitOfWork unitOfWork, IStringLocalizer<InventoryUsageController> localizer)
    
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
        }

        // GET: InventoryUsage
        public IActionResult Index()
        {
            var usages = _unitOfWork.InventoryUsages.GetUsagesWithDetails();

            var vmList = usages.Select(u => new InventoryUsageVM
            {
                Id = u.Id,
                InventoryId = u.InventoryId,
                InventoryName = u.Inventory?.Name,
                UsageDate = u.UsageDate,
                QuantityUsed = u.QuantityUsed
            }).ToList();

            return View(vmList);
        }

        // POST: Calculate Usage
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CalculateUsage()
        {
            _unitOfWork.InventoryUsages.CalculateAllUsages();
            return RedirectToAction(nameof(Index));
        }

        // GET: Delete InventoryUsage
        public IActionResult Delete(int id)
        {
            var usage = _unitOfWork.InventoryUsages.GetFirstOrDefault(u => u.Id == id, "Inventory");
            if (usage == null) return NotFound();

            var vm = new InventoryUsageVM
            {
                Id = usage.Id,
                InventoryId = usage.InventoryId,
                InventoryName = usage.Inventory?.Name,
                UsageDate = usage.UsageDate,
                QuantityUsed = usage.QuantityUsed
            };

            return View(vm);
        }

        // POST: Delete Confirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var usage = _unitOfWork.InventoryUsages.GetFirstOrDefault(u => u.Id == id);
            if (usage == null) return NotFound();

            _unitOfWork.InventoryUsages.Remove(usage);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }
    }
}
