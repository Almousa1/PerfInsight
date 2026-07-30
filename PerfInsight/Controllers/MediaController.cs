using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace PerfInsight.Controllers;

[Authorize]
public class MediaController : Controller
{
    [EnableRateLimiting("logoPolicy")]
    public IActionResult Logo(string file)
    {
        if (string.IsNullOrWhiteSpace(file) || file.Contains(".."))
            return BadRequest();

        var path = Path.Combine(Directory.GetCurrentDirectory(), "CompanyUploads", "Logos", file);
        if (!System.IO.File.Exists(path))
            return NotFound();

        var ext = Path.GetExtension(file).ToLower();
        var mime = ext switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };

        Response.Headers["Cache-Control"] = "public,max-age=604800";
        return PhysicalFile(path, mime, enableRangeProcessing: true);
    }
}
