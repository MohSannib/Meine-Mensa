using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MeineMensa.Entities.ViewModels
{
    public class BlockedItemVM
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        [ValidateNever]
        public string StudentName { get; set; }

        public int? MealId { get; set; }

        [ValidateNever]
        public string MealName { get; set; }

        public int? DrinkId { get; set; }

        [ValidateNever]
        public string DrinkName { get; set; }

        [ValidateNever]
        public string School { get; set; }

        public bool IsBlocked { get; set; }
    }
}
