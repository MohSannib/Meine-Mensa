using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using MeineMensa.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace MeineMensa.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.AdminRole)]
    public class MealController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IStringLocalizer<MealController> _localizer;

        public MealController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, IStringLocalizer<MealController> localizer)
    
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _localizer = localizer;
        }

        // GET: Meals List
        public IActionResult Index()
        {
            var meals = _unitOfWork.Meals.GetAll()
                .Select(m => new MealVM
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    Price = m.Price,
                    ImageUrl = m.ImageUrl,
                    IsAvailable = m.IsAvailable,
                    AvailableQuantity = m.AvailableQuantity // include available quantity
                }).ToList();

            return View(meals);
        }

        // GET: Create Meal
        [HttpGet]
        public IActionResult Create()
        {
            return View(new MealVM());
        }

        // POST: Create Meal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MealVM mealVM, IFormFile file)
        {
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                string imagePath = null;

                if (file != null && file.Length > 0)
                {
                    string rootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString();
                    string uploadPath = Path.Combine(rootPath, "images", "meals");

                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    string extension = Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadPath, fileName + extension);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    imagePath = $"/images/meals/{fileName}{extension}";
                }

                var meal = new Meal
                {
                    Name = mealVM.Name,
                    Description = mealVM.Description,
                    Price = mealVM.Price,
                    ImageUrl = imagePath,
                    IsAvailable = mealVM.IsAvailable,
                    AvailableQuantity = mealVM.AvailableQuantity // set available quantity
                };

                _unitOfWork.Meals.Add(meal);
                _unitOfWork.Complete();

                TempData["success"] = _localizer["MealCreated"];
                return RedirectToAction("Index", "Meal", new { area = "Admin" });
            }

            return View(mealVM);
        }

        // GET: Edit Meal
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var meal = _unitOfWork.Meals.GetFirstOrDefault(m => m.Id == id);
            if (meal == null) return NotFound();

            var mealVM = new MealVM
            {
                Id = meal.Id,
                Name = meal.Name,
                Description = meal.Description,
                Price = meal.Price,
                ImageUrl = meal.ImageUrl,
                IsAvailable = meal.IsAvailable,
                AvailableQuantity = meal.AvailableQuantity // include available quantity
            };

            return View(mealVM);
        }

        // POST: Edit Meal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(MealVM mealVM, IFormFile file)
        {
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                var meal = _unitOfWork.Meals.GetFirstOrDefault(m => m.Id == mealVM.Id);
                if (meal == null) return NotFound();

                meal.Name = mealVM.Name;
                meal.Description = mealVM.Description;
                meal.Price = mealVM.Price;
                meal.IsAvailable = mealVM.IsAvailable;
                meal.AvailableQuantity = mealVM.AvailableQuantity; // update available quantity

                if (file != null && file.Length > 0)
                {
                    string rootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString();
                    string uploadPath = Path.Combine(rootPath, "images", "meals");

                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    string extension = Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadPath, fileName + extension);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    meal.ImageUrl = $"/images/meals/{fileName}{extension}";
                }

                _unitOfWork.Update(meal);
                _unitOfWork.Complete();

                TempData["success"] = _localizer["MealUpdated"];
                return RedirectToAction("Index", "Meal", new { area = "Admin" });
            }

            return View(mealVM);
        }

        // GET: Admin/Meal/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            var meal = _unitOfWork.Meals.GetFirstOrDefault(m => m.Id == id);
            if (meal == null) return NotFound();

            var mealVM = new MealVM
            {
                Id = meal.Id,
                Name = meal.Name,
                Description = meal.Description,
                Price = meal.Price,
                ImageUrl = meal.ImageUrl,
                IsAvailable = meal.IsAvailable,
                AvailableQuantity = meal.AvailableQuantity 
            };

            return View(mealVM);
        }


        // GET: Delete Meal
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var meal = _unitOfWork.Meals.GetFirstOrDefault(m => m.Id == id);
            if (meal == null) return NotFound();

            var mealVM = new MealVM
            {
                Id = meal.Id,
                Name = meal.Name,
                Description = meal.Description,
                Price = meal.Price,
                ImageUrl = meal.ImageUrl,
                IsAvailable = meal.IsAvailable,
                AvailableQuantity = meal.AvailableQuantity
            };

            return View(mealVM);
        }

        // POST: Delete Meal
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var meal = _unitOfWork.Meals.GetFirstOrDefault(m => m.Id == id);
            if (meal == null) return NotFound();

            // Delete image file if exists
            if (!string.IsNullOrEmpty(meal.ImageUrl))
            {
                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, meal.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _unitOfWork.Meals.Remove(meal);
            _unitOfWork.Complete();

            TempData["success"] = _localizer["MealDeleted"];
            return RedirectToAction("Index", "Meal", new { area = "Admin" });
        }

    }
}
