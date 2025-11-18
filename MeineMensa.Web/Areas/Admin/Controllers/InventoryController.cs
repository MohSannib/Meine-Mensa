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
    public class InventoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<InventoryController> _localizer;

        public InventoryController(IUnitOfWork unitOfWork, IStringLocalizer<InventoryController> localizer)
    
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
        }

        // GET: Inventory/Index
        public IActionResult Index()
        {
            // Fetch only necessary data for display
            var inventoryVMs = _unitOfWork.Inventories
                .GetAll(null, "Supplier") // Only include Supplier
                .Select(i => new InventoryVM
                {
                    Id = i.Id,
                    Name = i.Name,
                    Unit = i.Unit,
                    PricePerUnit = i.PurchasePrice,
                    UnitToGramFactor = i.UnitToGramFactor,
                    SupplierName = i.Supplier?.Name,
                    RemainingQuantity = i.CurrentQuantity,
                    RemainingUnits = i.RemainingUnits
                })
                .ToList();

            return View(inventoryVMs);
        }

        // POST: Inventory/UpdateCurrentQuantities
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCurrentQuantities()
        {
            // Fetch all inventories with necessary relations for calculation
            var inventories = _unitOfWork.Inventories
                .GetAll(null, "InventoryPurchases,InventoryUsages")
                .ToList();

            foreach (var inv in inventories)
            {
                // Calculate total purchased grams
                var totalPurchasedGrams = inv.InventoryPurchases.Sum(p => p.QuantityAdded) * inv.UnitToGramFactor;

                // Calculate total used grams
                var totalUsedGrams = inv.InventoryUsages.Sum(u => u.QuantityUsed);

                // Remaining quantity in grams
                var calculatedRemaining = totalPurchasedGrams - totalUsedGrams;

                // Update CurrentQuantity and RemainingUnits
                inv.CurrentQuantity = calculatedRemaining;
                inv.RemainingUnits = inv.UnitToGramFactor > 0
                    ? Math.Round(calculatedRemaining / inv.UnitToGramFactor, 2)
                    : 0;
            }

            // Save all changes to DB
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        // GET: Inventory/Create
        public IActionResult Create()
        {
            ViewBag.Suppliers = _unitOfWork.Suppliers.GetAll()
                                    .Select(s => new { s.Id, s.Name })
                                    .ToList();
            return View();
        }

        // POST: Inventory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(InventoryVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Suppliers = _unitOfWork.Suppliers.GetAll()
                                        .Select(s => new { s.Id, s.Name })
                                        .ToList();
                return View(vm);
            }

            var inventory = new Inventory
            {
                Name = vm.Name,
                Unit = vm.Unit,
                PurchasePrice = vm.PricePerUnit,
                UnitToGramFactor = vm.UnitToGramFactor,
                SupplierId = vm.SupplierId
            };

            _unitOfWork.Inventories.Add(inventory);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        // GET: Inventory/Edit/{id}
        public IActionResult Edit(int id)
        {
            var inventory = _unitOfWork.Inventories.GetFirstOrDefault(
                i => i.Id == id,
                "Supplier"
            );

            if (inventory == null) return NotFound();

            var vm = new InventoryVM
            {
                Id = inventory.Id,
                Name = inventory.Name,
                Unit = inventory.Unit,
                PricePerUnit = inventory.PurchasePrice,
                UnitToGramFactor = inventory.UnitToGramFactor,
                SupplierId = inventory.SupplierId
            };

            ViewBag.Suppliers = _unitOfWork.Suppliers.GetAll()
                                    .Select(s => new { s.Id, s.Name })
                                    .ToList();

            return View(vm);
        }

        // POST: Inventory/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, InventoryVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Suppliers = _unitOfWork.Suppliers.GetAll()
                                        .Select(s => new { s.Id, s.Name })
                                        .ToList();
                return View(vm);
            }

            var inventory = _unitOfWork.Inventories.GetFirstOrDefault(i => i.Id == id);
            if (inventory == null) return NotFound();

            inventory.Name = vm.Name;
            inventory.Unit = vm.Unit;
            inventory.PurchasePrice = vm.PricePerUnit;
            inventory.UnitToGramFactor = vm.UnitToGramFactor;
            inventory.SupplierId = vm.SupplierId;

            _unitOfWork.Update(inventory);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        // GET: Inventory/Delete/{id}
        public IActionResult Delete(int id)
        {
            var inventory = _unitOfWork.Inventories.GetFirstOrDefault(
                i => i.Id == id,
                "Supplier"
            );
            if (inventory == null) return NotFound();

            var vm = new InventoryVM
            {
                Id = inventory.Id,
                Name = inventory.Name,
                Unit = inventory.Unit,
                PricePerUnit = inventory.PurchasePrice,
                UnitToGramFactor = inventory.UnitToGramFactor,
                SupplierName = inventory.Supplier?.Name
            };

            return View(vm);
        }

        // POST: Inventory/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var inventory = _unitOfWork.Inventories.GetFirstOrDefault(i => i.Id == id);
            if (inventory == null) return NotFound();

            _unitOfWork.Inventories.Remove(inventory);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }
    }
}
