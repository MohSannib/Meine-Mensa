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
    public class SchoolController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IStringLocalizer<SchoolController> _localizer;

        public SchoolController(
        IUnitOfWork unitOfWork,
        IWebHostEnvironment webHostEnvironment,
        IStringLocalizer<SchoolController> localizer)
            
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _localizer = localizer;
        }

        // GET: Index
        public IActionResult Index()
        {
            var schools = _unitOfWork.Schools.GetAll()
                .Select(s => new SchoolVM
                {
                    Id = s.Id,
                    Name = s.Name,
                    Address = s.Address,
                    SchoolLogo = s.SchoolLogo
                }).ToList();

            return View(schools);
        }

        // GET: Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new SchoolVM());
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SchoolVM schoolVM, IFormFile file)
        {
            ModelState.Remove("SchoolLogo");

            if (ModelState.IsValid)
            {
                string logoPath = null;

                if (file != null && file.Length > 0)
                {
                    string rootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString();
                    string uploadPath = Path.Combine(rootPath, "images", "schools");

                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    string extension = Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadPath, fileName + extension);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    logoPath = $"/images/schools/{fileName}{extension}";
                }

                var school = new School
                {
                    Name = schoolVM.Name,
                    Address = schoolVM.Address,
                    SchoolLogo = logoPath
                };

                _unitOfWork.Schools.Add(school);
                _unitOfWork.Complete();

                TempData["success"] = _localizer["SchoolCreated"];
                return RedirectToAction(nameof(Index));
            }

            return View(schoolVM);
        }

        // GET: Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var school = _unitOfWork.Schools.GetFirstOrDefault(s => s.Id == id);
            if (school == null) return NotFound();

            var schoolVM = new SchoolVM
            {
                Id = school.Id,
                Name = school.Name,
                Address = school.Address,
                SchoolLogo = school.SchoolLogo
            };

            return View(schoolVM);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(SchoolVM schoolVM, IFormFile file)
        {
            ModelState.Remove("SchoolLogo");

            if (ModelState.IsValid)
            {
                var school = _unitOfWork.Schools.GetFirstOrDefault(s => s.Id == schoolVM.Id);
                if (school == null) return NotFound();

                school.Name = schoolVM.Name;
                school.Address = schoolVM.Address;

                if (file != null && file.Length > 0)
                {
                    
                    if (!string.IsNullOrEmpty(school.SchoolLogo))
                    {
                        string oldPath = Path.Combine(_webHostEnvironment.WebRootPath, school.SchoolLogo.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    string rootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString();
                    string uploadPath = Path.Combine(rootPath, "images", "schools");

                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    string extension = Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadPath, fileName + extension);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    school.SchoolLogo = $"/images/schools/{fileName}{extension}";
                }

                _unitOfWork.Update(school);
                _unitOfWork.Complete();

                TempData["success"] = _localizer["SchoolUpdated"];
                return RedirectToAction(nameof(Index));
            }

            return View(schoolVM);
        }

        // GET: Delete
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var school = _unitOfWork.Schools.GetFirstOrDefault(s => s.Id == id);
            if (school == null) return NotFound();

            var schoolVM = new SchoolVM
            {
                Id = school.Id,
                Name = school.Name,
                Address = school.Address,
                SchoolLogo = school.SchoolLogo
            };

            return View(schoolVM);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var school = _unitOfWork.Schools.GetFirstOrDefault(s => s.Id == id);
            if (school == null) return NotFound();

            if (!string.IsNullOrEmpty(school.SchoolLogo))
            {
                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, school.SchoolLogo.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _unitOfWork.Schools.Remove(school);
            _unitOfWork.Complete();

            TempData["success"] = _localizer["SchoolDeleted"];
            return RedirectToAction(nameof(Index));
        }

        // GET: Details
        [HttpGet]
        public IActionResult Details(int id)
        {
            var school = _unitOfWork.Schools.GetFirstOrDefault(s => s.Id == id);
            if (school == null) return NotFound();

            var schoolVM = new SchoolVM
            {
                Id = school.Id,
                Name = school.Name,
                Address = school.Address,
                SchoolLogo = school.SchoolLogo
            };

            return View(schoolVM);
        }
    }
}
