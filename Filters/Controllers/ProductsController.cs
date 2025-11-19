using Filters.Filters;
using Filters.Filters.Action;
using Microsoft.AspNetCore.Mvc;

namespace Filters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[TrackActionTimeFilterV2]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        [TrackActionTimeFilterV3]
        public IActionResult Get()
        {
            return Ok(new[] { "Product01", "Product02" });
        }

        [CheckRequestTimeFilter]
        [HttpGet("secure-data")]
        public IActionResult GetSecureData()
        {
            return Ok("This data is only available during allowed hours.");
        }
    }
}
