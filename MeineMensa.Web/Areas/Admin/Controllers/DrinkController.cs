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
    [Authorize(Roles =SD.AdminRole)]
    public class DrinkController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IStringLocalizer<DrinkController> _localizer;

        public DrinkController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, IStringLocalizer<DrinkController> localizer)
           
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _localizer = localizer;
        }

        // GET: Drinks List
        public IActionResult Index()
        {
            var drinks = _unitOfWork.Drinks.GetAll()
                .Select(d => new DrinkVM
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    Price = d.Price,
                    ImageUrl = d.ImageUrl,
                    IsAvailable = d.IsAvailable,
                    AvailableQuantity = d.AvailableQuantity // include available quantity
                }).ToList();

            return View(drinks);
        }

        // GET: Create Drink
        [HttpGet]
        public IActionResult Create()
        {
            return View(new DrinkVM());
        }

        // POST: Create Drink
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DrinkVM drinkVM, IFormFile file)
        {
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                string imagePath = null;

                if (file != null && file.Length > 0)
                {
                    string rootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString();
                    string uploadPath = Path.Combine(rootPath, "images", "drinks");

                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    string extension = Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadPath, fileName + extension);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    imagePath = $"/images/drinks/{fileName}{extension}";
                }

                var drink = new Drink
                {
                    Name = drinkVM.Name,
                    Description = drinkVM.Description,
                    Price = drinkVM.Price,
                    ImageUrl = imagePath,
                    IsAvailable = drinkVM.IsAvailable,
                    AvailableQuantity = drinkVM.AvailableQuantity // set available quantity
                };

                _unitOfWork.Drinks.Add(drink);
                _unitOfWork.Complete();

                TempData["success"] = _localizer["DrinkCreated"];
                return RedirectToAction("Index", "Drink", new { area = "Admin" });
            }

            return View(drinkVM);
        }

        // GET: Edit Drink
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var drink = _unitOfWork.Drinks.GetFirstOrDefault(d => d.Id == id);
            if (drink == null) return NotFound();

            var vm = new DrinkVM
            {
                Id = drink.Id,
                Name = drink.Name,
                Description = drink.Description,
                Price = drink.Price,
                ImageUrl = drink.ImageUrl,
                IsAvailable = drink.IsAvailable,
                AvailableQuantity = drink.AvailableQuantity // include available quantity
            };

            return View(vm);
        }

        // POST: Edit Drink
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DrinkVM drinkVM, IFormFile file)
        {
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                var drink = _unitOfWork.Drinks.GetFirstOrDefault(d => d.Id == drinkVM.Id);
                if (drink == null) return NotFound();

                drink.Name = drinkVM.Name;
                drink.Description = drinkVM.Description;
                drink.Price = drinkVM.Price;
                drink.IsAvailable = drinkVM.IsAvailable;
                drink.AvailableQuantity = drinkVM.AvailableQuantity; // update available quantity

                if (file != null && file.Length > 0)
                {
                    string rootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString();
                    string uploadPath = Path.Combine(rootPath, "images", "drinks");

                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    string extension = Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadPath, fileName + extension);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    drink.ImageUrl = $"/images/drinks/{fileName}{extension}";
                }

                _unitOfWork.Update(drink);
                _unitOfWork.Complete();

                TempData["success"] = _localizer["DrinkUpdated"];
                return RedirectToAction("Index", "Drink", new { area = "Admin" });
            }

            return View(drinkVM);
        }

        // GET: Admin/Drink/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            // Get the drink from the database
            var drink = _unitOfWork.Drinks.GetFirstOrDefault(d => d.Id == id);
            if (drink == null) return NotFound();

            // Map to DrinkVM
            var drinkVM = new DrinkVM
            {
                Id = drink.Id,
                Name = drink.Name,
                Description = drink.Description,
                Price = drink.Price,
                ImageUrl = drink.ImageUrl,
                IsAvailable = drink.IsAvailable,
                AvailableQuantity = drink.AvailableQuantity // <-- Include available quantity
            };

            return View(drinkVM);
        }


        // GET: Delete Drink
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var drink = _unitOfWork.Drinks.GetFirstOrDefault(d => d.Id == id);
            if (drink == null) return NotFound();

            var vm = new DrinkVM
            {
                Id = drink.Id,
                Name = drink.Name,
                Description = drink.Description,
                Price = drink.Price,
                ImageUrl = drink.ImageUrl,
                IsAvailable = drink.IsAvailable,
                AvailableQuantity = drink.AvailableQuantity
            };

            return View(vm);
        }

        // POST: Delete Drink
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var drink = _unitOfWork.Drinks.GetFirstOrDefault(d => d.Id == id);
            if (drink == null) return NotFound();

            // Delete image file if exists
            if (!string.IsNullOrEmpty(drink.ImageUrl))
            {
                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, drink.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _unitOfWork.Drinks.Remove(drink);
            _unitOfWork.Complete();

            TempData["success"] = _localizer["DrinkDeleted"];
            return RedirectToAction("Index", "Drink", new { area = "Admin" });
        }
    }
}
