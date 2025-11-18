using MeineMensa.DataAccess.Data;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using MeineMensa.Utilities;
using MeineMensa.Web.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System.Linq;
using System.Security.Claims;

namespace MeineMensa.Web.Areas.Eltern.Controllers
{
    [Area("Eltern")]
    [Authorize(Roles = SD.ElternRole)]
    public class StudentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IStringLocalizer<StudentController> _localizer;

        public StudentController(
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IStringLocalizer<StudentController> localizer) 
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _roleManager = roleManager;
            _localizer = localizer;
        }

        // GET: Index
        public IActionResult Index()
        {
            var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var students = _unitOfWork.Students.GetAll(
                    s => s.Guardian.UserId == parentId,
                    Includeword: "School,User,Guardian"
                )
                .Select(s => new StudentVM
                {
                    Id = s.Id,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    DateOfBirth = s.DateOfBirth,
                    Grade = s.Grade,
                    SchoolName = s.School != null ? s.School.Name : string.Empty,
                    SchoolAddress = s.School != null ? s.School.Address : string.Empty,
                    SchoolLogo = s.School != null ? s.School.SchoolLogo : string.Empty,
                    UserEmail = s.User != null ? s.User.Email : string.Empty
                })
                .ToList();

            return View(students);
        }

        // GET: Create Student
        public IActionResult Create()
        {
            var schools = _unitOfWork.Schools.GetAll().Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            });

            var availableRoles = new List<SelectListItem>
            {
                new SelectListItem { Value = SD.ElternRole, Text = "Eltern" },
                new SelectListItem { Value = SD.SchuelerRole, Text = "Schüler" }
            };

            var model = new StudentVM
            {
                Schools = schools,
                AvailableRoles = availableRoles
            };

            return View(model);
        }

        // POST: Create Student
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentVM model)
        {
            if (!ModelState.IsValid)
            {
                model.Schools = _unitOfWork.Schools.GetAll().Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name
                });

                model.AvailableRoles = new List<SelectListItem>
                {
                    new SelectListItem { Value = SD.ElternRole, Text = "Eltern" },
                    new SelectListItem { Value = SD.SchuelerRole, Text = "Schüler" }
                };

                return View(model);
            }

            var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == parentId);
            if (guardian == null)
            {
                ModelState.AddModelError("", "Guardian not found.");
                return View(model);
            }

            var studentUser = new ApplicationUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                City = model.City,
                Street = model.Street,
                HouseNumber = model.HouseNumber,
                ZipCode = model.ZipCode,
                Email = model.UserEmail,
                UserName = model.UserEmail,
                Role = model.Role
            };

            var result = await _userManager.CreateAsync(studentUser, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                model.Schools = _unitOfWork.Schools.GetAll().Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name
                });

                model.AvailableRoles = new List<SelectListItem>
                {
                    new SelectListItem { Value = SD.ElternRole, Text = "Eltern" },
                    new SelectListItem { Value = SD.SchuelerRole, Text = "Schüler" }
                };

                return View(model);
            }

            if (!await _roleManager.RoleExistsAsync(model.Role))
                await _roleManager.CreateAsync(new IdentityRole(model.Role));

            await _userManager.AddToRoleAsync(studentUser, model.Role);
            studentUser.Role = model.Role;
            await _userManager.UpdateAsync(studentUser);

            // Create Student entity with DateOfBirth
            var student = new Student
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                DateOfBirth = model.DateOfBirth,
                Grade = model.Grade,
                SchoolId = model.SchoolId,
                GuardianId = guardian.Id,
                UserId = studentUser.Id
            };

            _unitOfWork.Students.Add(student);
            _unitOfWork.Complete();

            return RedirectToAction("Index");
        }

        // GET: Details Student
        public IActionResult Details(int id)
        {
            var student = _unitOfWork.Students.GetFirstOrDefault(
                s => s.Id == id,
                Includeword: "User,Guardian,School"
            );

            if (student == null)
                return NotFound();

            string schoolLogoPath = null;
            if (!string.IsNullOrEmpty(student.School?.SchoolLogo))
            {
                if (student.School.SchoolLogo.Contains("/images/schools/"))
                    schoolLogoPath = student.School.SchoolLogo;
                else
                    schoolLogoPath = $"/images/schools/{student.School.SchoolLogo}";
            }

            var vm = new StudentVM
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DateOfBirth = student.DateOfBirth,
                Grade = student.Grade,
                SchoolName = student.School?.Name,
                SchoolAddress = student.School?.Address,
                SchoolLogo = schoolLogoPath,
                UserEmail = student.User?.Email
            };

            return View(vm);
        }

        // GET: Edit Student
        public IActionResult Edit(int id)
        {
            var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = _unitOfWork.Students.GetFirstOrDefault(
                s => s.Id == id && s.Guardian.UserId == parentId,
                "User,School");

            if (student == null)
                return NotFound();

            var schools = _unitOfWork.Schools.GetAll()
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });

            var model = new StudentVM
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DateOfBirth = student.DateOfBirth,
                Grade = student.Grade,
                SchoolId = student.SchoolId,
                Schools = schools,
                City = student.User?.City,
                Street = student.User?.Street,
                HouseNumber = student.User?.HouseNumber,
                ZipCode = student.User?.ZipCode,
                UserEmail = student.User?.Email,
                Role = student.User?.Role
            };

            return View(model);
        }

        // POST: Edit Student
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(StudentVM model)
        {
            ModelState.Remove("Password");
            ModelState.Remove("ConfirmPassword");

            if (!ModelState.IsValid)
            {
                model.Schools = _unitOfWork.Schools.GetAll().Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name
                });
                return View(model);
            }

            var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = _unitOfWork.Students.GetFirstOrDefault(
                s => s.Id == model.Id && s.Guardian.UserId == parentId);

            if (student == null)
                return NotFound();

            // Update fields
            student.DateOfBirth = model.DateOfBirth;
            student.Grade = model.Grade;
            student.SchoolId = model.SchoolId;

            _unitOfWork.Update(student);
            _unitOfWork.Complete();

            return RedirectToAction("Index");
        }

        // GET: Delete Student Confirmation
        public IActionResult Delete(int id)
        {
            var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = _unitOfWork.Students.GetFirstOrDefault(
                s => s.Id == id && s.Guardian.UserId == parentId,
                Includeword: "User,School"
            );

            if (student == null)
                return NotFound();

            var model = new StudentVM
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                SchoolName = student.School?.Name,
                UserEmail = student.User?.Email
            };

            return View(model);
        }

        // POST: Delete Student
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = _unitOfWork.Students.GetFirstOrDefault(
                s => s.Id == id && s.Guardian.UserId == parentId,
                Includeword: "User"
            );

            if (student == null)
                return NotFound();

            _unitOfWork.Students.Remove(student);
            _unitOfWork.Complete();

            if (student.User != null)
            {
                var user = await _userManager.FindByIdAsync(student.UserId);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }
            }

            TempData["SuccessMessage"] = _localizer["StudentAndAccountDeleted"];
            return RedirectToAction("Index");
        }


    }
}

