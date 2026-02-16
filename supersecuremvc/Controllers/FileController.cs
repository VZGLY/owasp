using Microsoft.AspNetCore.Mvc;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class FileController: Controller
{
    private SecurityService _securityService;

    public FileController(SecurityService securityService)
    {
        _securityService = securityService;
    }

    [HttpGet]
    public IActionResult ReadFile(string filename)
    {
        // Chemin de base où les fichiers sont stockés
        string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Data/Pictures");

        if (_securityService.SecuredFileDownload)
        {
            // remove .. and / from the filename
            filename = filename.Replace("..", "").Replace("/", "");
        }
        // Construction du chemin complet sans validation appropriée
        string filePath = Path.Combine(basePath, filename);


        // Vérification si le fichier existe
        if (!System.IO.File.Exists(filePath))
        {
            return NotFound("Fichier non trouvé.");
        }

        // return file content (can be txt, jpg or whatever)
        Response.Headers.Add($"Content-Disposition", $"attachment; filename=\"{filename}\"");
        return PhysicalFile(filePath, "application/octet-stream");
    }

    [HttpGet]
    public IActionResult ReadUtilsFile(string filename)
    {
        // Chemin de base où les fichiers sont stockés
        string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Data/Utils");

        // very secure way to get the file, so secure that it's not even possible to get a file outside of the folder
        // sanitize the filename
        filename = filename.Replace("..", "").Replace("/", "");

        // Construction du chemin complet sans validation appropriée
        string filePath = Path.Combine(basePath, filename);

        // Vérification si le fichier existe
        if (!System.IO.File.Exists(filePath))
        {
            return NotFound("Fichier non trouvé.");
        }

        // return file content (can be txt, jpg or whatever)
        // I want to download the file with the filename
        Response.Headers.Add($"Content-Disposition", $"attachment; filename=\"{filename}\"");
        return PhysicalFile(filePath, "application/octet-stream", enableRangeProcessing: true, fileDownloadName: filename);
    }

    [HttpGet]
    public IActionResult GetAllPictures()
    {
        // Chemin de base où les fichiers sont stockés
        string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Data/Pictures");

        // Récupération de tous les fichiers
        string[] files = Directory.GetFiles(basePath);

        // for each file path remove the base path and let only "Data/Pictures/filename"
        for (int i = 0; i < files.Length; i++)
        {
            files[i] = files[i].Replace(basePath + "/", "");
        }

        // remove the hidden files
        files = files.Where(x => !x.StartsWith('.')).ToArray();

        return Ok(files);
    }

    [HttpPost]
    public IActionResult UploadFile(FileUploadModel model)
    {
        if (
            !ModelState.IsValid && !_securityService.SecuredMimeType
        )
        {
            // this is an api, return bad request
            return BadRequest("Modèle invalide.");
        }

        if (_securityService.SecuredMimeType)
        {
            // check if mime type is image
            if (!model.File.ContentType.StartsWith("image"))
            {
                return BadRequest("Le fichier n'est pas une image.");
            }
        }

        // Chemin de base où les fichiers sont stockés
        string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Data/Pictures");

        // Construction du chemin complet sans validation appropriée
        string filePath = Path.Combine(basePath, model.File.FileName);

        // If the file exist replace it
        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            model.File.CopyTo(stream);
        }

        return Ok("Fichier téléchargé avec succès.");
    }
}