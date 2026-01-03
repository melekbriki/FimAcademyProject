using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FIMAcademy.Data;
using FIMAcademy.Models;

namespace FIMAcademy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly FIMAcademyDbContext _context;
        public EnrollmentsController(FIMAcademyDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Enrollment>> EnrollStudent(Enrollment enrollment)
        {
            // Ensure the Enrollment model has EnrollmentDate property or remove this line
            // enrollment.EnrollmentDate = DateTime.Now;
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return Ok(enrollment);
        }

        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<IEnumerable<Enrollment>>> GetStudentEnrollments(int studentId)
        {
            return await _context.Enrollments
                .Include(e => e.Course)
                .Where(e => e.StudentId == studentId)
                .ToListAsync();
        }
    }
}
