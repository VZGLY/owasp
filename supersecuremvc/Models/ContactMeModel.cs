using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace supersecuremvc.Models;

public class ContactMeModel
{
    [Required]
    [DataType(DataType.Text)]
    [DisplayName("Subject: ")]
    public string Subject { get; set; }
    [Required]
    [DataType(DataType.Text)]
    [DisplayName("Email: ")]
    public string Email { get; set; }
    [Required]
    [DataType(DataType.Text)]
    [DisplayName("Message: ")]
    public string Message { get; set; }
}