using MeineMensa.DataAccess.Data;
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
    public class MenuPlanController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<MenuPlanController> _localizer;

        public MenuPlanController(IUnitOfWork unitOfWork, IStringLocalizer<MenuPlanController> localizer)
        
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
        }

        // Helper to load available meals into ViewBag
        private void LoadAvailableMeals()
        {
            ViewBag.Meals = new SelectList(_unitOfWork.Meals.GetAll(m => m.IsAvailable), "Id", "Name");
        }

        // GET: Admin/MenuPlan
        public IActionResult Index()
        {
            var menuPlans = _unitOfWork.MenuPlans.GetAll(null, "Meal") // <-- Include Meal
                .Select(mp => new MenuPlanVM
                {
                    Id = mp.Id,
                    MealId = mp.MealId,
                    MealName = mp.Meal?.Name,
                    Date = mp.Date,
                    MealType = mp.MealType,
                    Notes = mp.Notes,
                    IsActive = mp.IsActive,
                    AvailableQuantity = mp.Meal != null ? mp.Meal.AvailableQuantity : 0
                })
                .OrderByDescending(mp => mp.Date)
                .ThenBy(mp => mp.MealType)
                .ToList();

            return View(menuPlans);
        }


        // GET: Admin/MenuPlan/Create
        public IActionResult Create()
        {
            LoadAvailableMeals();
            return View();
        }

        // POST: Admin/MenuPlan/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MenuPlanVM model)
        {
            if (ModelState.IsValid)
            {
                var menuPlan = new MenuPlan
                {
                    MealId = model.MealId,
                    Date = model.Date,
                    MealType = model.MealType,
                    Notes = model.Notes,
                    IsActive = model.IsActive
                };

                _unitOfWork.MenuPlans.Add(menuPlan);
                _unitOfWork.Complete();
                return RedirectToAction(nameof(Index));
            }

            LoadAvailableMeals();
            return View(model);
        }

        // GET: Admin/MenuPlan/Edit/5
        public IActionResult Edit(int id)
        {
            var menuPlan = _unitOfWork.MenuPlans.GetFirstOrDefault(mp => mp.Id == id);
            if (menuPlan == null) return NotFound();

            var model = new MenuPlanVM
            {
                Id = menuPlan.Id,
                MealId = menuPlan.MealId,
                MealName = menuPlan.Meal?.Name,
                Date = menuPlan.Date,
                MealType = menuPlan.MealType,
                Notes = menuPlan.Notes,
                IsActive = menuPlan.IsActive
            };

            LoadAvailableMeals();
            return View(model);
        }

        // POST: Admin/MenuPlan/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(MenuPlanVM model)
        {
            if (ModelState.IsValid)
            {
                var menuPlan = _unitOfWork.MenuPlans.GetFirstOrDefault(mp => mp.Id == model.Id);
                if (menuPlan == null) return NotFound();

                menuPlan.MealId = model.MealId;
                menuPlan.Date = model.Date;
                menuPlan.MealType = model.MealType;
                menuPlan.Notes = model.Notes;
                menuPlan.IsActive = model.IsActive;

                _unitOfWork.Complete();
                return RedirectToAction(nameof(Index));
            }

            LoadAvailableMeals();
            return View(model);
        }

        // GET: Admin/MenuPlan/Delete/5
        public IActionResult Delete(int id)
        {
            var menuPlan = _unitOfWork.MenuPlans.GetFirstOrDefault(mp => mp.Id == id);
            if (menuPlan == null) return NotFound();

            var model = new MenuPlanVM
            {
                Id = menuPlan.Id,
                MealId = menuPlan.MealId,
                MealName = menuPlan.Meal?.Name,
                Date = menuPlan.Date,
                MealType = menuPlan.MealType,
                Notes = menuPlan.Notes,
                IsActive = menuPlan.IsActive
            };

            return View(model);
        }

        // POST: Admin/MenuPlan/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var menuPlan = _unitOfWork.MenuPlans.GetFirstOrDefault(mp => mp.Id == id);
            if (menuPlan == null) return NotFound();

            _unitOfWork.MenuPlans.Remove(menuPlan);
            _unitOfWork.Complete();
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/MenuPlan/Details/5
        public IActionResult Details(int id)
        {
            var menuPlan = _unitOfWork.MenuPlans.GetFirstOrDefault(mp => mp.Id == id);
            if (menuPlan == null) return NotFound();

            var model = new MenuPlanVM
            {
                Id = menuPlan.Id,
                MealId = menuPlan.MealId,
                MealName = menuPlan.Meal?.Name,
                Date = menuPlan.Date,
                MealType = menuPlan.MealType,
                Notes = menuPlan.Notes,
                IsActive = menuPlan.IsActive
            };

            return View(model);
        }
    }
}

