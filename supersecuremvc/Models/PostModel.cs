using System.ComponentModel.DataAnnotations;

namespace supersecuremvc.Models;

public class PostModel
{
    [Required]
    public string Title { get; set; }
    [Required]
    public string Content { get; set; }
    public string Author { get; set; } = "Anonymous";
    public bool Checked { get; set; } = false;
    public List<PostModel> Posts { get; set; } = new List<PostModel>();
}