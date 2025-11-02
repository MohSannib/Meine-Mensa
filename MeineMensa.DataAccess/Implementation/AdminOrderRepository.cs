using MeineMensa.DataAccess.Data;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.DataAccess.Implementation
{
    public class AdminOrderRepository : GenericRepository<Order>, IAdminOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminOrderRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Get all orders with related entities
        public IEnumerable<Order> GetAllOrdersWithDetails()
        {
            return _context.Orders
                .Include(o => o.Student)
                    .ThenInclude(s => s.Guardian)
                        .ThenInclude(g => g.User)
                .Include(o => o.OrderMeals)
                    .ThenInclude(om => om.Meal)
                .Include(o => o.OrderDrinks)
                    .ThenInclude(od => od.Drink)
                .Include(o => o.KitchenStaff)
                .ToList();
        }

        // Get a single order with all related details
        public Order GetOrderDetails(int orderId)
        {
            return _context.Orders
                .Include(o => o.Student)
                    .ThenInclude(s => s.Guardian)
                        .ThenInclude(g => g.User)
                .Include(o => o.OrderMeals)
                    .ThenInclude(om => om.Meal)
                .Include(o => o.OrderDrinks)
                    .ThenInclude(od => od.Drink)
                .Include(o => o.KitchenStaff)
                .SingleOrDefault(o => o.Id == orderId);
        }

        // Update order status
        public void UpdateOrderStatus(Order order, OrderStatus newStatus)
        {
            order.Status = newStatus;
            _context.Orders.Update(order);
            _context.SaveChanges();
        }
    }
}
