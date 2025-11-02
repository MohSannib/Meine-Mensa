using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IUsersRepository : IGenericRepository<ApplicationUser>
    {

        // Get all users including related role tables
        Task<IEnumerable<ApplicationUser>> GetAllWithRolesAsync();

        // Add record in table corresponding to user role
        void AddRoleRelatedRecord(ApplicationUser user);

        // Delete record from table corresponding to user role
        void DeleteRoleRelatedRecord(ApplicationUser user);
    }
}
