using FIMAcademy.Data;
using FIMAcademy.Models;
using Microsoft.EntityFrameworkCore;

namespace FIMAcademy.Services
{
    public class CourseService : ICourseService
    {
        private readonly FIMAcademyDbContext _context;
        public CourseService(FIMAcademyDbContext context) { _context = context; }

        public async Task<IEnumerable<Course>> GetAllAsync() => await _context.Courses.ToListAsync();
        public async Task<Course?> GetByIdAsync(int id) => await _context.Courses.FindAsync(id);
        public async Task<Course> CreateAsync(Course course) { _context.Courses.Add(course); await _context.SaveChangesAsync(); return course; }
        public async Task<bool> UpdateAsync(Course course) { _context.Entry(course).State = EntityState.Modified; await _context.SaveChangesAsync(); return true; }
        public async Task<bool> DeleteAsync(int id) { var c = await _context.Courses.FindAsync(id); if (c==null) return false; _context.Courses.Remove(c); await _context.SaveChangesAsync(); return true; }
    }
}
