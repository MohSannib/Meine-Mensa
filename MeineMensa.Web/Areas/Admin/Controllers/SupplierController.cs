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
    public class SupplierController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SupplierController> _localizer;

        public SupplierController(IUnitOfWork unitOfWork, IStringLocalizer<SupplierController> localizer)
        
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
        }

        public IActionResult Index()
        {
            var suppliers = _unitOfWork.Suppliers.GetAllSuppliersWithInventories(); // Get all suppliers with inventories
            return View(suppliers);
        }

        public IActionResult Create() // Display create supplier form
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Suppliers.Add(supplier); // Add new supplier
                _unitOfWork.Complete(); // Save changes
                TempData["success"] = _localizer["SupplierCreated"];
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }

        public IActionResult Edit(int id)
        {
            var supplier = _unitOfWork.Suppliers.GetFirstOrDefault(s => s.Id == id); // Get supplier by ID
            if (supplier == null)
            {
                return NotFound();
            }
            return View(supplier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Update(supplier); // Update supplier details
                _unitOfWork.Complete();
                TempData["success"] = _localizer["SupplierUpdated"];
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }

        public IActionResult Delete(int id)
        {
            var supplier = _unitOfWork.Suppliers.GetSupplierWithDetails(id); // Get supplier with inventories
            if (supplier == null)
            {
                return NotFound();
            }
            return View(supplier);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var supplier = _unitOfWork.Suppliers.GetFirstOrDefault(s => s.Id == id); // Get supplier by ID
            if (supplier == null)
            {
                return NotFound();
            }

            _unitOfWork.Suppliers.Remove(supplier); // Remove supplier
            _unitOfWork.Complete();
            TempData["success"] = _localizer["SupplierDeleted"];
            return RedirectToAction(nameof(Index));
        }
    }
}
