using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FIMAcademy.Models;

namespace FIMAcademy.Pages.Account
{
 public class LogoutModel : PageModel
 {
 private readonly SignInManager<User> _signInManager;
 public LogoutModel(SignInManager<User> signInManager) { _signInManager = signInManager; }
 public async Task OnPostAsync()
 {
 await _signInManager.SignOutAsync();
 Response.Redirect("/");
 }
 }
}
