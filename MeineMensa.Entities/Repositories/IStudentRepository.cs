using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        IEnumerable<Student> GetAllWithSchool(); // Get all students including school
        void Update(Student student); // Update student entity
        
    }
}
