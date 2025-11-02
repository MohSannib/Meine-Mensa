using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.ViewModels
{
    public class InventoryPurchaseVM
    {
        public int Id { get; set; }

        // Related Inventory
        public int InventoryId { get; set; }

        [ValidateNever]
        public string InventoryName { get; set; }
        public int? SupplierId { get; set; }

        [ValidateNever]
        public string SupplierName { get; set; }

        public decimal QuantityAdded { get; set; }
        public decimal PurchasePricePerUnit { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.Now;
    }
}
