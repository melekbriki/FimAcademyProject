using Microsoft.AspNetCore.Mvc;

namespace FIMAcademy.Controllers
{
 [ApiController]
 [Route("api/[controller]")]
 public class UsersController : ControllerBase
 {
 [HttpGet]
 public IActionResult Get() => Ok(new { Message = "Users controller" });
 }
}
