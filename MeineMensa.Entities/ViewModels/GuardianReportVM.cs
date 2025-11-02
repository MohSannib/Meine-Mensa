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
    public class GuardianReportVM
    {
        public int Id { get; set; }

        public int GuardianId { get; set; }

        [ValidateNever]
        public string GuardianName { get; set; }

        [ValidateNever]
        public string GuardianEmail { get; set; }
        public int? StudentId { get; set; }

        [ValidateNever]
        public string StudentName { get; set; }
        public DateTime ReportDate { get; set; }
        public string PeriodType { get; set; }        

        public int TotalOrders { get; set; }          
        public decimal TotalSpent { get; set; }      
        public int TotalStudents { get; set; }

        [ValidateNever]
        public string FavoriteMeal { get; set; }

        [ValidateNever]
        public string Notes { get; set; }
        public List<SelectListItem> StudentsSelectList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> PeriodTypesSelectList { get; set; } = new List<SelectListItem>();
        public List<OrderMealVM> OrderMeals { get; set; } = new List<OrderMealVM>();
        public List<OrderDrinkVM> OrderDrinks { get; set; } = new List<OrderDrinkVM>();
    }
}
