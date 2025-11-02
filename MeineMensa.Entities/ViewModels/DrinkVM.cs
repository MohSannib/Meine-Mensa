using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MeineMensa.Entities.ViewModels
{
    public class DrinkVM
    {
        public int Id { get; set; }
        public string Name { get; set; }        
        public string Description { get; set; } 
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public int AvailableQuantity { get; set; }
    }
}
