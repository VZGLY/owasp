using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace supersecuremvc.Models;

public class Ctf14ViewModel
{
    [Required]
    [DisplayName("Username: ")]
    [DataType(DataType.Text)]
    public string Username { get; set; }
    [Required]
    [DisplayName("Password: ")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required]
    [DisplayName("Title: ")]
    [DataType(DataType.Text)]
    public string Title { get; set; } = "";
    [Required]
    [DisplayName("Message: ")]
    [DataType(DataType.MultilineText)]
    public string Message { get; set; } = "";

    public bool IsAdmin { get; set; } = false;
    public string Flag { get; set; } = "";
    public List<PostModel> Posts { get; set; } = new List<PostModel>();
}