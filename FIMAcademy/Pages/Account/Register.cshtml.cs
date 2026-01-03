using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using FIMAcademy.Models;
using FIMAcademy.Data;

namespace FIMAcademy.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly FIMAcademyDbContext _context;

        public RegisterModel(UserManager<User> userManager, SignInManager<User> signInManager, FIMAcademyDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public class InputModel
        {
            [Required]
            [Display(Name = "First name")]
            public string FirstName { get; set; } = string.Empty;

            [Required]
            [Display(Name = "Last name")]
            public string LastName { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Compare("Password")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var user = new User
            {
                UserName = Input.Email,
                Email = Input.Email,
                FullName = Input.FirstName + " " + Input.LastName,
                Role = "Student"
            };

            IdentityResult result;
            try
            {
                result = await _userManager.CreateAsync(user, Input.Password);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the user: " + ex.Message);
                return Page();
            }

            if (result.Succeeded)
            {
                // Reload user to ensure Id is populated
                var createdUser = await _userManager.FindByEmailAsync(user.Email);
                if (createdUser == null)
                {
                    ModelState.AddModelError(string.Empty, "User was created but could not be loaded.");
                    return Page();
                }

                // create Student entry linked to this user
                var student = new FIMAcademy.Models.Student
                {
                    FirstName = Input.FirstName,
                    LastName = Input.LastName,
                    UserId = createdUser.Id
                };

                try
                {
                    _context.Students.Add(student);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    // If student creation fails, delete the created user to avoid orphaned identity
                    await _userManager.DeleteAsync(createdUser);
                    ModelState.AddModelError(string.Empty, "An error occurred while creating the student record: " + ex.Message);
                    return Page();
                }

                await _signInManager.SignInAsync(createdUser, isPersistent: false);
                return LocalRedirect("/");
            }

            foreach (var err in result.Errors) ModelState.AddModelError(string.Empty, err.Description);
            return Page();
        }
    }
}
