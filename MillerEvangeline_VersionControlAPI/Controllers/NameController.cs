using Microsoft.AspNetCore.Mvc;

namespace MillerEvangeline_VersionControlAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NameController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var data = new { name = "Evangeline Miller" };
            return new JsonResult(data);
        }
    }
}
