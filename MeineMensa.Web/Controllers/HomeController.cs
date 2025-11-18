using MeineMensa.Entities.Models;
using MeineMensa.Utilities;
using MeineMensa.Web.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Diagnostics;

namespace MeineMensa.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IStringLocalizer<HomeController> _localizer;

        public HomeController(ILogger<HomeController> logger,
                              UserManager<ApplicationUser> userManager,
                              SignInManager<ApplicationUser> signInManager, IStringLocalizer<HomeController> localizer)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
            _localizer = localizer;
        }

        public IActionResult Index() => View();

        public IActionResult Privacy() => View();

        /// <summary>
        /// Redirect the user to the appropriate Area according to his role
        /// </summary>
        public async Task<IActionResult> GoToArea()
        {
            if (!_signInManager.IsSignedIn(User))
                return RedirectToPage("/Account/Login", new { area = "Identity" });

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Index");

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains(SD.AdminRole))
                return RedirectToAction("index", "Dashboard", new { area = "Admin" });

            if (roles.Contains(SD.ElternRole))
                return RedirectToAction("index", "Dashboard", new { area = "Eltern" });

            if (roles.Contains(SD.MitarbeiterRole))
                return RedirectToAction("Index", "MitarbeiterOrder", new { area = "Mitarbeiter" });

            if (roles.Contains(SD.SchuelerRole))
                return RedirectToAction("Index", "Order", new { area = "Eltern" });

            if (roles.Contains(SD.KitchenStaffRole))
                return RedirectToAction("Index", "Meal", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

        public IActionResult Error()
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return View(new ErrorViewModel { RequestId = requestId });
        }
    }
}
