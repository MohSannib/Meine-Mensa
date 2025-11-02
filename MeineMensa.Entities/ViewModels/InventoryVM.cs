using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MeineMensa.Entities.ViewModels
{
    public class InventoryVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal RemainingQuantity { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal UnitToGramFactor { get; set; }

        // For Supplier selection
        public int? SupplierId { get; set; }

        [ValidateNever]
        public string SupplierName { get; set; }

        [ValidateNever]
        public decimal CurrentQuantity { get; set; }
        [ValidateNever]
        public decimal RemainingUnits { get; set; }
    }
}
