using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using MeineMensa.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace MeineMensa.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.AdminRole)]
    public class InventoryPurchaseController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<InventoryPurchaseController> _localizer;

        public InventoryPurchaseController(IUnitOfWork unitOfWork, IStringLocalizer<InventoryPurchaseController> localizer)
            
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
        }


        // GET: InventoryPurchase/Index
        public IActionResult Index()
        {
            var purchases = _unitOfWork.InventoryPurchases.GetAll(
                null,
                "Inventory,Inventory.Supplier"
            );

            var vmList = purchases.Select(p => new InventoryPurchaseVM
            {
                Id = p.Id,
                InventoryId = p.InventoryId,
                InventoryName = p.Inventory.Name,
                SupplierName = p.Inventory.Supplier?.Name,
                QuantityAdded = p.QuantityAdded,
                PurchasePricePerUnit = p.PurchasePricePerUnit,
                PurchaseDate = p.PurchaseDate
            }).ToList();

            return View(vmList);
        }

        // GET: InventoryPurchase/Create
        public IActionResult Create()
        {
            
            var inventories = _unitOfWork.Inventories.GetAll(
                null,
                "Supplier"
            )
            .Select(i => new
            {
                i.Id,
                i.Name,
                SupplierName = i.Supplier != null ? i.Supplier.Name : "—",
                SupplierId = i.SupplierId
            })
            .ToList();

            ViewBag.Inventories = inventories;
            return View();
        }

        // POST: InventoryPurchase/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(InventoryPurchaseVM vm)
        {
            if (!ModelState.IsValid)
            {
                var inventories = _unitOfWork.Inventories.GetAll(
                    null,
                    "Supplier"
                )
                .Select(i => new
                {
                    i.Id,
                    i.Name,
                    SupplierName = i.Supplier != null ? i.Supplier.Name : "—",
                    SupplierId = i.SupplierId
                })
                .ToList();

                ViewBag.Inventories = inventories;
                return View(vm);
            }

            
            var inventory = _unitOfWork.Inventories.GetFirstOrDefault(
                i => i.Id == vm.InventoryId,
                "Supplier"
            );

            if (inventory == null)
                return BadRequest("Selected inventory does not exist.");

            
            var purchase = new InventoryPurchase
            {
                InventoryId = vm.InventoryId,
                QuantityAdded = vm.QuantityAdded,
                PurchasePricePerUnit = vm.PurchasePricePerUnit,
                PurchaseDate = vm.PurchaseDate,
                SupplierId = inventory.SupplierId 
            };

            _unitOfWork.InventoryPurchases.Add(purchase);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        // GET: InventoryPurchase/Edit/{id}
        public IActionResult Edit(int id)
        {
            var purchase = _unitOfWork.InventoryPurchases.GetFirstOrDefault(
                p => p.Id == id,
                "Inventory,Supplier"
            );

            if (purchase == null)
                return NotFound();

            var vm = new InventoryPurchaseVM
            {
                Id = purchase.Id,
                InventoryId = purchase.InventoryId,
                InventoryName = purchase.Inventory?.Name,
                SupplierId = purchase.SupplierId,
                SupplierName = purchase.Supplier?.Name,
                QuantityAdded = purchase.QuantityAdded,
                PurchasePricePerUnit = purchase.PurchasePricePerUnit,
                PurchaseDate = purchase.PurchaseDate
            };

            ViewBag.Inventories = _unitOfWork.Inventories.GetAll(null, "Supplier")
                .Select(i => new
                {
                    i.Id,
                    i.Name,
                    SupplierName = i.Supplier != null ? i.Supplier.Name : "—",
                    SupplierId = i.SupplierId
                })
                .ToList();

            return View(vm);
        }

        // POST: InventoryPurchase/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, InventoryPurchaseVM vm)
        {
            if (id != vm.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Inventories = _unitOfWork.Inventories.GetAll(null, "Supplier")
                    .Select(i => new
                    {
                        i.Id,
                        i.Name,
                        SupplierName = i.Supplier != null ? i.Supplier.Name : "—",
                        SupplierId = i.SupplierId
                    })
                    .ToList();

                return View(vm);
            }

            var purchase = _unitOfWork.InventoryPurchases.GetFirstOrDefault(p => p.Id == id);
            if (purchase == null)
                return NotFound();

            
            var inventory = _unitOfWork.Inventories.GetFirstOrDefault(
                i => i.Id == vm.InventoryId,
                "Supplier"
            );

            if (inventory == null)
                return BadRequest("Selected inventory does not exist.");

            purchase.InventoryId = vm.InventoryId;
            purchase.SupplierId = inventory.SupplierId; 
            purchase.QuantityAdded = vm.QuantityAdded;
            purchase.PurchasePricePerUnit = vm.PurchasePricePerUnit;
            purchase.PurchaseDate = vm.PurchaseDate;

            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        // GET: InventoryPurchase/Delete/{id}
        public IActionResult Delete(int id)
        {
            var purchase = _unitOfWork.InventoryPurchases.GetFirstOrDefault(
                p => p.Id == id,
                "Inventory,Inventory.Supplier"
            );

            if (purchase == null) return NotFound();

            var vm = new InventoryPurchaseVM
            {
                Id = purchase.Id,
                InventoryId = purchase.InventoryId,
                InventoryName = purchase.Inventory.Name,
                SupplierName = purchase.Inventory.Supplier?.Name,
                QuantityAdded = purchase.QuantityAdded,
                PurchasePricePerUnit = purchase.PurchasePricePerUnit,
                PurchaseDate = purchase.PurchaseDate
            };

            return View(vm);
        }

        // POST: InventoryPurchase/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var purchase = _unitOfWork.InventoryPurchases.GetFirstOrDefault(p => p.Id == id);
            if (purchase == null) return NotFound();

            _unitOfWork.InventoryPurchases.Remove(purchase);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }
    }
}
