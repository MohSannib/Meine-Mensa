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
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Get all students with their school information
        public IEnumerable<Student> GetAllWithSchool()
        {
            return _context.Students
                           .Include(s => s.School)
                           .ToList();
        }

        // Update student entity
        public void Update(Student student)
        {
            _context.Students.Update(student);
        }
    }
}
