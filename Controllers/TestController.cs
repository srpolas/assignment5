using Microsoft.AspNetCore.Mvc;
using assignment5.Exceptions;

namespace assignment5.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get([FromQuery] bool throwError = false)
        {
            if (throwError)
            {
                throw new CustomBadRequestException("Custom error occurred.");
            }
            return Ok(new { message = "Success" });
        }
    }
}
