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
    public class MealIngredientController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<MealIngredientController> _localizer;

        public MealIngredientController(IUnitOfWork unitOfWork, IStringLocalizer<MealIngredientController> localizer)
            
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
        }


        // GET: MealIngredient/Index
        public IActionResult Index()
        {
            var ingredients = _unitOfWork.MealIngredients.GetAll(null, "Meal,Inventory")
                .Select(mi => new MealIngredientVM
                {
                    Id = mi.Id,
                    MealName = mi.Meal.Name,
                    InventoryName = mi.Inventory.Name,
                    QuantityRequired = mi.QuantityRequired
                })
                .ToList();

            return View(ingredients);
        }

        // GET: MealIngredient/Create
        public IActionResult Create()
        {
            ViewBag.Meals = _unitOfWork.Meals.GetAll().Select(m => new { m.Id, m.Name }).ToList();
            ViewBag.Inventories = _unitOfWork.Inventories.GetAll().Select(i => new { i.Id, i.Name }).ToList();

            return View();
        }

        // POST: MealIngredient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MealIngredientVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Meals = _unitOfWork.Meals.GetAll().Select(m => new { m.Id, m.Name }).ToList();
                ViewBag.Inventories = _unitOfWork.Inventories.GetAll().Select(i => new { i.Id, i.Name }).ToList();
                return View(vm);
            }

            var mealIngredient = new MealIngredient
            {
                MealId = vm.MealId,
                InventoryId = vm.InventoryId,
                QuantityRequired = vm.QuantityRequired
            };

            _unitOfWork.MealIngredients.Add(mealIngredient);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        // GET: MealIngredient/Edit/{id}
        public IActionResult Edit(int id)
        {
            var ingredient = _unitOfWork.MealIngredients.GetWithDetails(id);
            if (ingredient == null)
                return NotFound();

            var vm = new MealIngredientVM
            {
                Id = ingredient.Id,
                MealId = ingredient.MealId,
                InventoryId = ingredient.InventoryId,
                QuantityRequired = ingredient.QuantityRequired
            };

            ViewBag.Meals = _unitOfWork.Meals.GetAll().Select(m => new { m.Id, m.Name }).ToList();
            ViewBag.Inventories = _unitOfWork.Inventories.GetAll().Select(i => new { i.Id, i.Name }).ToList();

            return View(vm);
        }

        // POST: MealIngredient/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, MealIngredientVM vm)
        {
            if (id != vm.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Meals = _unitOfWork.Meals.GetAll().Select(m => new { m.Id, m.Name }).ToList();
                ViewBag.Inventories = _unitOfWork.Inventories.GetAll().Select(i => new { i.Id, i.Name }).ToList();
                return View(vm);
            }

            var ingredient = _unitOfWork.MealIngredients.GetFirstOrDefault(mi => mi.Id == id);
            if (ingredient == null)
                return NotFound();

            ingredient.MealId = vm.MealId;
            ingredient.InventoryId = vm.InventoryId;
            ingredient.QuantityRequired = vm.QuantityRequired;

            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        // GET: MealIngredient/Delete/{id}
        public IActionResult Delete(int id)
        {
            var ingredient = _unitOfWork.MealIngredients.GetWithDetails(id);
            if (ingredient == null)
                return NotFound();

            var vm = new MealIngredientVM
            {
                Id = ingredient.Id,
                MealName = ingredient.Meal.Name,
                InventoryName = ingredient.Inventory.Name,
                QuantityRequired = ingredient.QuantityRequired
            };

            return View(vm);
        }

        // POST: MealIngredient/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var ingredient = _unitOfWork.MealIngredients.GetFirstOrDefault(mi => mi.Id == id);
            if (ingredient == null)
                return NotFound();

            _unitOfWork.MealIngredients.Remove(ingredient);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }
        
    }
}
