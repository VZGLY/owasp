using System.ComponentModel.DataAnnotations;

namespace supersecuremvc.Models;

public class FileUploadModel
{
    [Required(ErrorMessage = "Veuillez sélectionner un fichier.")]
    [Display(Name = "Choisir un fichier")]
    public IFormFile File { get; set; }
}