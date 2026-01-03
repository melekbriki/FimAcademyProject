using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace FIMAcademy.Models
{
    public class User : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string? Role { get; set; } // "Admin" ou "Student"
        // Navigation
        [JsonIgnore]
        public Student? Student { get; set; }
    }
}
