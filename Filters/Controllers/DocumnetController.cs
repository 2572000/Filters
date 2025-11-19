using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Filters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumnetController : ControllerBase
    {
        [HttpGet("{docNumber}")]
        public IActionResult GetDocumentById(int docNumber)
        {
            string fileName = "someFile.pdf";
            var filePath=Path.Combine( "c:\\Files", fileName);

            if (!System.IO.File.Exists(filePath))
                throw new FileNotFoundException("File not found.", fileName);

            return PhysicalFile(filePath, "application/pdf", fileName);

        }
    }
}
