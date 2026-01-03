using System.ComponentModel.DataAnnotations;

namespace FIMAcademy.Models
{
    public class Grade
    {
        [Key]
        public int Id { get; set; }
        public int EnrollmentId { get; set; }
        public Enrollment? Enrollment { get; set; }
        public double Value { get; set; }
    }
}
