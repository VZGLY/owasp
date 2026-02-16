using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
        // make sure that admin.txt is not in the wwwroot folder
        // if it is, delete it
        if (System.IO.File.Exists("wwwroot/admin.txt"))
        {
            System.IO.File.Delete("wwwroot/admin.txt");
        }
        // check if there the certificates are presents in Data/config if so, delete them
        if (System.IO.File.Exists("Data/config/private_key.pem"))
        {
            System.IO.File.Delete("Data/config/private_key.pem");
        }
        if (System.IO.File.Exists("Data/config/public_key.pem"))
        {
            System.IO.File.Delete("Data/config/public_key.pem");
        }
        string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Data/Pictures");

        // Récupération de tous les fichiers
        string[] files = Directory.GetFiles(basePath);

        // for each file path remove the base path and let only "Data/Pictures/filename"
        for (int i = 0; i < files.Length; i++)
        {
            if(!files[i].Contains("sudo.jpg"))
            {
                System.IO.File.Delete(files[i]);
            }
        }
    }

    public IActionResult Index()
    {
        _logger.LogDebug("test hot reload");
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}