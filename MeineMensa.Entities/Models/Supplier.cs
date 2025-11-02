namespace MeineMensa.Entities.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }

        public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    }
}
