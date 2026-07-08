using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASPKnjizara.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UploadController : ControllerBase
{
    private static readonly IEnumerable<string> AllowedMimeTypes = ["image/png", "image/jpeg", "image/jpg", "image/webp"];
    private static readonly IEnumerable<string> AllowedFolders = ["books", "authors"];

    // POST api/upload/books
    // POST api/upload/authors
    [HttpPost("{folder}")]
    public IActionResult Post(string folder, [FromForm] IFormFile file)
    {
        if (!AllowedFolders.Contains(folder))
            return BadRequest(new { error = "Nepostojeci folder" });

        if (file == null)
            return BadRequest(new { error = "Greska pri upload-u" });

        if (!AllowedMimeTypes.Contains(file.ContentType))
            return new UnsupportedMediaTypeResult();

        var extension = "." + file.ContentType.Split("/")[1];
        var fileName = Guid.NewGuid().ToString() + extension;
        var path = Path.Combine("wwwroot", folder, fileName);

        using var stream = new FileStream(path, FileMode.CreateNew);
        file.CopyTo(stream);

        return Ok(new { fileName });
    }
}
