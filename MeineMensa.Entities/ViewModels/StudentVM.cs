using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace MeineMensa.Entities.ViewModels
{
    public class StudentVM
    {
        public int Id { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        [ValidateNever]
        public string FirstName { get; set; }
        [ValidateNever]
        public string LastName { get; set; }
        [ValidateNever]
        public DateTime DateOfBirth { get; set; }

        [ValidateNever]
        public string Grade { get; set; }
        // Klassenstufe
        [ValidateNever]
        public int SchoolId { get; set; }     // Name der Schule
        [ValidateNever]
        public string SchoolName { get; set; }
        [ValidateNever]
        public string SchoolAddress { get; set; }
        [ValidateNever]
        public string SchoolLogo { get; set; } // Logo der Schule //

        public int GuardianId { get; set; }

        public ICollection<OrderVM> Orders { get; set; } = new List<OrderVM>();

        [ValidateNever]
        public IEnumerable<SelectListItem> Schools { get; set; }

        // ApplicationUser required fields
        public string City { get; set; }
        public string Street { get; set; }
        public string HouseNumber { get; set; }
        public string ZipCode { get; set; }
        [Required]
        public string Role { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> AvailableRoles { get; set; }


        [ValidateNever]
        public string UserId { get; set; } // Link to ApplicationUser
        [ValidateNever]
        public string UserEmail { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password), Compare("Password")]
        public string ConfirmPassword { get; set; }

    }
}
