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
    internal class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Order> GetOrdersByStudentId(int studentId)
        {
            return _context.Orders
                .Include(o => o.OrderMeals).ThenInclude(om => om.Meal)
                .Include(o => o.OrderDrinks).ThenInclude(od => od.Drink)
                .Where(o => o.StudentId == studentId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }
    }
}
