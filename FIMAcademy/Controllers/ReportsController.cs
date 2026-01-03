using Microsoft.AspNetCore.Mvc;

namespace FIMAcademy.Controllers
{
 [ApiController]
 [Route("api/[controller]")]
 public class ReportsController : ControllerBase
 {
 [HttpGet]
 public IActionResult Get() => Ok(new { Message = "Reports controller" });
 }
}
