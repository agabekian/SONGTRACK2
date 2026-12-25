using System;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

public class MediaController : Controller
{
    private readonly IWebHostEnvironment _env;

    public MediaController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpGet("media/play/{fileName}")]
    public IActionResult GetFile(string fileName)
    {
        
        var path = Path.Combine(_env.ContentRootPath, "MediaUploads", fileName);
        Console.WriteLine("HOME CONTROLLER" + path);
        if (!System.IO.File.Exists(path))
            return NotFound();
       
        return PhysicalFile(path, "audio/mpeg");
    }
}