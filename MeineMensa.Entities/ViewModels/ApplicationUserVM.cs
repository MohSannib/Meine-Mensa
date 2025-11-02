using MeineMensa.Entities.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.ViewModels
{
    public class ApplicationUserVM
    {
        [ValidateNever]
        public string UserId { get; set; }

        [ValidateNever]
        public string Username { get; set; }

        public string Email { get; set; }
        public string Role { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string HouseNumber { get; set; }
        public string ZipCode { get; set; }

        public string Department { get; set; }
        public string Position { get; set; }

        public string Password { get; set; }
        public string ConfirmPassword { get; set; }

        public DateTimeOffset? LockoutEnd { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> AvailableRoles { get; set; } = new List<SelectListItem>();
    }
}
