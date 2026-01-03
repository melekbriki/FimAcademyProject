using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using FIMAcademy.Models;

namespace FIMAcademy.Pages.Account
{
 public class LoginModel : PageModel
 {
 private readonly SignInManager<User> _signInManager;
 public LoginModel(SignInManager<User> signInManager) { _signInManager = signInManager; }

 [BindProperty]
 public InputModel Input { get; set; } = new InputModel();

 public string? ReturnUrl { get; set; }

 public class InputModel
 {
 [Required]
 [EmailAddress]
 public string Email { get; set; } = string.Empty;
 [Required]
 [DataType(DataType.Password)]
 public string Password { get; set; } = string.Empty;
 }

 public void OnGet(string? returnUrl = null) { ReturnUrl = returnUrl; }
 public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
 {
 ReturnUrl = returnUrl;
 if (!ModelState.IsValid) return Page();
 var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, isPersistent: false, lockoutOnFailure: false);
 if (result.Succeeded) return LocalRedirect(ReturnUrl ?? "/");
 ModelState.AddModelError(string.Empty, "Invalid login attempt.");
 return Page();
 }
 }
}
