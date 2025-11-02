using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MeineMensa.Entities.ViewModels
{
    public class ReportVM
    {
        public int Id { get; set; }                      
        public DateTime ReportDate { get; set; }         
        public string ReportType { get; set; }          
        public int TotalOrders { get; set; }            
        public decimal TotalRevenue { get; set; }        
        public int TotalStudents { get; set; }         
        public int LowStockItems { get; set; }

        [ValidateNever]
        public string Notes { get; set; }
        public DateTime StartDate { get; set; }

        public List<OrderMealVM> OrderMeals { get; set; } = new List<OrderMealVM>();
        public List<OrderDrinkVM> OrderDrinks { get; set; } = new List<OrderDrinkVM>();
    }
}
