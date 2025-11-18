using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using MeineMensa.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace MeineMensa.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.AdminRole)]
    public class UsersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IStringLocalizer<UsersController> _localizer;

        public UsersController(IUnitOfWork unitOfWork,
                           UserManager<ApplicationUser> userManager,
                           RoleManager<IdentityRole> roleManager,
                           IStringLocalizer<UsersController> localizer)
        
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _roleManager = roleManager;
            _localizer = localizer;
        }

        // GET: /Admin/Users
        public async Task<IActionResult> Index()
        {
            var users = await _unitOfWork.Users.GetAllWithRolesAsync();
            return View(users);
        }

        // GET: /Admin/Users/Create
        public IActionResult Create()
        {
            var model = new ApplicationUserVM
            {
                AvailableRoles = new List<SelectListItem>
                {
                    new SelectListItem { Value = SD.AdminRole, Text = "Admin" },
                    new SelectListItem { Value = SD.MitarbeiterRole, Text = "Mitarbeiter" },
                    new SelectListItem { Value = SD.ElternRole, Text = "Eltern" },
                    new SelectListItem { Value = SD.KitchenStaffRole, Text = "Kitchen Staff" }
                }
            };
            return View(model);
        }

        // POST: /Admin/Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ApplicationUserVM model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableRoles = new List<SelectListItem>
        {
            new SelectListItem { Value = SD.AdminRole, Text = "Admin" },
            new SelectListItem { Value = SD.MitarbeiterRole, Text = "Mitarbeiter" },
            new SelectListItem { Value = SD.ElternRole, Text = "Eltern" },
            new SelectListItem { Value = SD.KitchenStaffRole, Text = "Kitchen Staff" }
        };
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                City = model.City,
                Street = model.Street,
                HouseNumber = model.HouseNumber,
                ZipCode = model.ZipCode,
                Department = model.Department,
                Position = model.Position,
                Role = model.Role
            };

            // Create user using UserManager
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                model.AvailableRoles = new List<SelectListItem>
        {
            new SelectListItem { Value = SD.AdminRole, Text = "Admin" },
            new SelectListItem { Value = SD.MitarbeiterRole, Text = "Mitarbeiter" },
            new SelectListItem { Value = SD.ElternRole, Text = "Eltern" },
            new SelectListItem { Value = SD.KitchenStaffRole, Text = "Kitchen Staff" }
        };
                return View(model);
            }

            // Ensure role exists
            if (!await _roleManager.RoleExistsAsync(model.Role))
                await _roleManager.CreateAsync(new IdentityRole(model.Role));

            // Assign role
            await _userManager.AddToRoleAsync(user, model.Role);

            // Add related table record
            _unitOfWork.Users.AddRoleRelatedRecord(user);

            // Save changes using synchronous Complete()
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }



        // POST: /Admin/Users/Lock/{id}
        [HttpPost]
        public async Task<IActionResult> Lock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);
            await _userManager.UpdateAsync(user);

            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Users/Unlock/{id}
        [HttpPost]
        public async Task<IActionResult> Unlock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.LockoutEnd = null;
            await _userManager.UpdateAsync(user);

            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Users/Delete/{id}
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest();

            // Get user with related role tables
            var user = (await _unitOfWork.Users.GetAllWithRolesAsync())
                       .FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound();

            var model = new ApplicationUserVM
            {
                UserId = user.Id,
                Username = user.UserName,
                Email = user.Email,
                Role = user.Role,
                FirstName = user.FirstName,
                LastName = user.LastName
            };

            return View(model); // Show confirmation page
        }

        // POST: /Admin/Users/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest();

            // Get user
            var user = (await _unitOfWork.Users.GetAllWithRolesAsync())
                       .FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound();

            // Delete related role records first
            _unitOfWork.Users.DeleteRoleRelatedRecord(user);
            _unitOfWork.Complete();

            // Delete ApplicationUser account
            var identityUser = await _userManager.FindByIdAsync(id);
            if (identityUser != null)
            {
                await _userManager.DeleteAsync(identityUser);
            }

            TempData["Success"] = _localizer["UserDeleted"];
            return RedirectToAction(nameof(Index));
        }
    }
}
