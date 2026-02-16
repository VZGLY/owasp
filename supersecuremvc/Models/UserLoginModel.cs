using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace supersecuremvc.Models;

public class UserLoginModel
{
    [Required]
    [DisplayName("Username: ")]
    [DataType(DataType.Text)]
    public string Username { get; set; }
    [Required]
    [DisplayName("Password: ")]
    [DataType(DataType.Password)]
    public string Password { get; set; }
}