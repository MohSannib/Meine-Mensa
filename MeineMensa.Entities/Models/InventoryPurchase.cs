using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Models
{
    public class InventoryPurchase
    {
        public int Id { get; set; }

        public int InventoryId { get; set; }
        public Inventory Inventory { get; set; }

        public DateTime PurchaseDate { get; set; }
        public decimal QuantityAdded { get; set; }
        public decimal PurchasePricePerUnit { get; set; }

        public int? SupplierId { get; set; }
        public Supplier Supplier { get; set; }
    }
}
