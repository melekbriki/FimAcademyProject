using System.ComponentModel.DataAnnotations;

namespace FIMAcademy.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        public Grade? Grade { get; set; }
        // Optional enrollment date if desired
        // public DateTime EnrollmentDate { get; set; }
    }
}
