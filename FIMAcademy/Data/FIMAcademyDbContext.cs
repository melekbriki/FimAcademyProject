using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FIMAcademy.Models;

namespace FIMAcademy.Data
{
    public class FIMAcademyDbContext : IdentityDbContext<User>
    {
        public FIMAcademyDbContext(DbContextOptions<FIMAcademyDbContext> options)
            : base(options) { }

        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Enrollment> Enrollments { get; set; } = null!;
        public DbSet<Grade> Grades { get; set; } = null!;
    }


}
