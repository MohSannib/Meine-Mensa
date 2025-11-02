using MeineMensa.DataAccess.Data;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.DataAccess.Implementation
{
    public class UsersRepository : GenericRepository<ApplicationUser>, IUsersRepository
    {
        private readonly ApplicationDbContext _context;

        public UsersRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Get all users including related role tables
        public async Task<IEnumerable<ApplicationUser>> GetAllWithRolesAsync()
        {
            return await _context.Users
                .Include(u => u.Guardian)
                .Include(u => u.Mitarbeiter)
                .Include(u => u.KitchenStaff)
                .Include(u => u.Admin)
                .ToListAsync();
        }

        // Add record in table corresponding to user role
        public void AddRoleRelatedRecord(ApplicationUser user)
        {
            switch (user.Role)
            {
                case SD.ElternRole:
                    _context.Guardians.Add(new Guardian { UserId = user.Id });
                    break;
                case SD.MitarbeiterRole:
                    _context.Mitarbeiters.Add(new Mitarbeiter { UserId = user.Id, Position = user.Position });
                    break;
                case SD.KitchenStaffRole:
                    _context.KitchenStaffs.Add(new KitchenStaff { UserId = user.Id, Name = $"{user.FirstName} {user.LastName}", Role = user.Role });
                    break;
                case SD.AdminRole:
                    _context.Admins.Add(new Admin { UserId = user.Id, Department = user.Department });
                    break;
            }
        }

        // Delete record from table corresponding to user role
        public void DeleteRoleRelatedRecord(ApplicationUser user)
        {
            if (user.Guardian != null) _context.Guardians.Remove(user.Guardian);
            if (user.Mitarbeiter != null) _context.Mitarbeiters.Remove(user.Mitarbeiter);
            if (user.KitchenStaff != null) _context.KitchenStaffs.Remove(user.KitchenStaff);
            if (user.Admin != null) _context.Admins.Remove(user.Admin);
        }
    }
}
