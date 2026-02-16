using System.ComponentModel.DataAnnotations;

namespace supersecuremvc.Models;

public class CommandInputModel
{
    [Required]
    public string Command { get; set; }
}