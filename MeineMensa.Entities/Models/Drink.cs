namespace MeineMensa.Entities.Models
{
    public class Drink
    {
        public int Id { get; set; }
        public string Name { get; set; }        
        public string Description { get; set; } 
        public decimal Price { get; set; }      
        public string ImageUrl { get; set; }    
        public bool IsAvailable { get; set; }
        public int AvailableQuantity { get; set; }

        public ICollection<OrderDrink> OrderDrinks { get; set; } = new List<OrderDrink>();
        public ICollection<BlockedItem> BlockedItems { get; set; } = new List<BlockedItem>();
        public ICollection<InventoryUsage> InventoryUsages { get; set; } = new List<InventoryUsage>();
    }
}
