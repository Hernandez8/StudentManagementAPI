using Microsoft.AspNetCore.Mvc;

namespace StudentManagement.API.Controllers
{
    public class TeachersController : Controller
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new[]
            {
                new { Id = 1, Name = "Teacher 1", Subject = "Math" },
                new { Id = 2, Name = "Teacher 2", Subject = "Science" }
            });
        }
    }
}
