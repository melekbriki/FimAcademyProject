using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FIMAcademy.Data;
using FIMAcademy.Models;

namespace FIMAcademy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GradesController : ControllerBase
    {
        private readonly FIMAcademyDbContext _context;
        public GradesController(FIMAcademyDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Grade>> AddGrade(Grade grade)
        {
            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();
            return Ok(grade);
        }

        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<IEnumerable<Grade>>> GetStudentGrades(int studentId)
        {
            return await _context.Grades
                .Include(g => g.Enrollment)
                .Where(g => g.Enrollment != null && g.Enrollment.StudentId == studentId)
                .ToListAsync();
        }
    }
}
