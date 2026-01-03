using FIMAcademy.Data;
using FIMAcademy.Models;
using Microsoft.EntityFrameworkCore;

namespace FIMAcademy.Services
{
    public class StudentService : IStudentService
    {
        private readonly FIMAcademyDbContext _context;
        public StudentService(FIMAcademyDbContext context) { _context = context; }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync() => await _context.Students.ToListAsync();
        public async Task<Student?> GetStudentByIdAsync(int id) => await _context.Students.FindAsync(id);
        public async Task<Student> CreateStudentAsync(Student student) { _context.Students.Add(student); await _context.SaveChangesAsync(); return student; }
        public async Task<bool> UpdateStudentAsync(Student student) { _context.Entry(student).State = EntityState.Modified; await _context.SaveChangesAsync(); return true; }
        public async Task<bool> DeleteStudentAsync(int id) { var s = await _context.Students.FindAsync(id); if (s==null) return false; _context.Students.Remove(s); await _context.SaveChangesAsync(); return true; }
    }
}
