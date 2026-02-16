using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace supersecuremvc.Models;

public class UserModel
{
    public int Id { get; set; }

    [Required]
    [DisplayName("Username: ")]
    [DataType(DataType.Text)]
    public string Username { get; set; }
    [Required]
    [DisplayName("Password: ")]
    [DataType(DataType.Password)]
    public string Password { get; set; }
    public string Roles { get; set; } = "ROLE_USER";
    public bool Active { get; set; } = false;
}