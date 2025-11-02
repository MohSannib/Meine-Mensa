// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using MeineMensa.DataAccess.Data;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Utilities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;

namespace MeineMensa.Web.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserStore<ApplicationUser> _userStore;
        private readonly IUserEmailStore<ApplicationUser> _emailStore;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<RegisterModel> _logger;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            RoleManager<IdentityRole> roleManager,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }
        public List<SelectListItem> AvailableRoles { get; set; }

        public class InputModel
        {
            [Required, EmailAddress] public string Email { get; set; }
            [Required, DataType(DataType.Password)] public string Password { get; set; }
            [DataType(DataType.Password), Compare("Password")] public string ConfirmPassword { get; set; }
            [Required] public string FirstName { get; set; }
            [Required] public string LastName { get; set; }
            public string City { get; set; }
            public string Street { get; set; }
            public string HouseNumber { get; set; }
            public string ZipCode { get; set; }
            [Required] public string Role { get; set; } // Eltern / Schueler
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            AvailableRoles = new List<SelectListItem>
            {
                new SelectListItem { Value = SD.ElternRole, Text = "Eltern" },
                new SelectListItem { Value = SD.SchuelerRole, Text = "Schuler" }
            };
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (!ModelState.IsValid)
                return Page();

            var user = Activator.CreateInstance<ApplicationUser>();
            user.FirstName = Input.FirstName;
            user.LastName = Input.LastName;
            user.City = Input.City;
            user.Street = Input.Street;
            user.HouseNumber = Input.HouseNumber;
            user.ZipCode = Input.ZipCode;
            user.Role = Input.Role;

            await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
            await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);

            var result = await _userManager.CreateAsync(user, Input.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return Page();
            }

            _logger.LogInformation("New user created.");

            // Assign role
            if (!await _roleManager.RoleExistsAsync(Input.Role))
                await _roleManager.CreateAsync(new IdentityRole(Input.Role));
            await _userManager.AddToRoleAsync(user, Input.Role);
            


            // Create Guardian if role is Eltern
            if (Input.Role == SD.ElternRole)
            {
                var guardian = new Guardian { UserId = user.Id };
                _unitOfWork.Guardians.Add(guardian);
                _unitOfWork.Complete();
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect(returnUrl);
        }

        private IUserEmailStore<ApplicationUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
                throw new NotSupportedException("User store must support email.");
            return (IUserEmailStore<ApplicationUser>)_userStore;
        }
    }
}
