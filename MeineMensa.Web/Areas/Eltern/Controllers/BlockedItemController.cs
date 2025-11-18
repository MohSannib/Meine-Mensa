using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using MeineMensa.Utilities;
using MeineMensa.Web.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace MeineMensa.Web.Areas.Eltern.Controllers
{
    [Area("Eltern")]
    [Authorize(Roles = SD.ElternRole)]
    public class BlockedItemController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<BlockedItemController> _localizer;

        public BlockedItemController(
            IUnitOfWork unitOfWork,IStringLocalizer<BlockedItemController> localizer)
            
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
        }

        // GET: Index
        public IActionResult Index()
        {
            // Get the logged-in parent's ID
            var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Get all children of this parent
            var children = _unitOfWork.Students.GetAll(s => s.Guardian.UserId == parentId, Includeword: "School").ToList();

            // Prepare ViewModel list
            var blockedItemsVM = new List<BlockedItemVM>();

            foreach (var student in children)
            {
                // Get all blocked items for this student
                var blockedItems = _unitOfWork.BlockedItems
                    .GetAll(b => b.StudentId == student.Id, Includeword: "Meal,Drink")
                    .ToList();

                // Map blocked items to VM
                foreach (var item in blockedItems)
                {
                    blockedItemsVM.Add(new BlockedItemVM
                    {
                        Id = item.Id,
                        StudentId = student.Id,
                        StudentName = $"{student.FirstName} {student.LastName}",
                        MealId = item.MealId,
                        MealName = item.Meal != null ? item.Meal.Name : null,
                        DrinkId = item.DrinkId,
                        DrinkName = item.Drink != null ? item.Drink.Name : null,
                        School = student.School != null ? student.School.Name : string.Empty,
                        IsBlocked = true
                    });
                }
            }

            return View(blockedItemsVM);
        }

        // GET: BlockedItem/Create
        public IActionResult Create()
        {
            var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            
            var children = _unitOfWork.Students.GetAll(s => s.Guardian.UserId == parentId).ToList();
            ViewBag.Children = children.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = $"{c.FirstName} {c.LastName}"
            }).ToList();

           
            var meals = _unitOfWork.Meals.GetAll(m => m.IsAvailable).ToList();
            ViewBag.Meals = meals.Select(m => new SelectListItem
            {
                Value = m.Id.ToString(),
                Text = m.Name
            }).ToList();

            
            var drinks = _unitOfWork.Drinks.GetAll(d => d.IsAvailable).ToList();
            ViewBag.Drinks = drinks.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name
            }).ToList();

            return View();
        }

        // POST: BlockedItem/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BlockedItemVM model)
        {
            if (!ModelState.IsValid)
            {
                return Create(); 
            }

            var blockedItem = new BlockedItem
            {
                StudentId = model.StudentId,
                MealId = model.MealId,
                DrinkId = model.DrinkId
            };

            _unitOfWork.BlockedItems.Add(blockedItem);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        // GET: BlockedItem/Edit/5
        public IActionResult Edit(int id)
        {
            var blockedItem = _unitOfWork.BlockedItems.GetFirstOrDefault(b => b.Id == id);
            if (blockedItem == null) return NotFound();

            var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            
            var children = _unitOfWork.Students.GetAll(s => s.Guardian.UserId == parentId).ToList();
            ViewBag.Children = children.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = $"{c.FirstName} {c.LastName}"
            }).ToList();

            
            var meals = _unitOfWork.Meals.GetAll(m => m.IsAvailable).ToList();
            ViewBag.Meals = meals.Select(m => new SelectListItem
            {
                Value = m.Id.ToString(),
                Text = m.Name
            }).ToList();

            
            var drinks = _unitOfWork.Drinks.GetAll(d => d.IsAvailable).ToList();
            ViewBag.Drinks = drinks.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name
            }).ToList();

            var model = new BlockedItemVM
            {
                Id = blockedItem.Id,
                StudentId = blockedItem.StudentId,
                MealId = blockedItem.MealId,
                DrinkId = blockedItem.DrinkId
            };

            return View(model);
        }

        // POST: BlockedItem/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BlockedItemVM model)
        {
            if (!ModelState.IsValid)
            {
                return Edit(model.Id); 
            }

            var blockedItem = _unitOfWork.BlockedItems.GetFirstOrDefault(b => b.Id == model.Id);
            if (blockedItem == null) return NotFound();

            blockedItem.StudentId = model.StudentId;
            blockedItem.MealId = model.MealId;
            blockedItem.DrinkId = model.DrinkId;

            _unitOfWork.Update(blockedItem); 
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }


        // GET: Delete
        public IActionResult Delete(int id)
        {
            var blockedItem = _unitOfWork.BlockedItems.GetFirstOrDefault(
                b => b.Id == id,
                Includeword: "Student,Meal,Drink"
            );

            if (blockedItem == null)
                return NotFound();

            var model = new BlockedItemVM
            {
                Id = blockedItem.Id,
                StudentId = blockedItem.StudentId,
                StudentName = blockedItem.Student != null ? blockedItem.Student.FirstName + " " + blockedItem.Student.LastName : "Unknown",
                MealId = blockedItem.MealId,
                MealName = blockedItem.Meal != null ? blockedItem.Meal.Name : null,
                DrinkId = blockedItem.DrinkId,
                DrinkName = blockedItem.Drink != null ? blockedItem.Drink.Name : null,
                IsBlocked = true
            };

            return View(model);
        }


        // POST: BlockedItem/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var blockedItem = _unitOfWork.BlockedItems.GetFirstOrDefault(b => b.Id == id);
            if (blockedItem == null)
                return NotFound();

            _unitOfWork.BlockedItems.Remove(blockedItem); 
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

    }
}
