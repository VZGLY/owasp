namespace supersecuremvc.Models;

public class Ctf1ViewModel
{
    public string Username { get; set; }
    public string Flag { get; set; }
    public bool IsAdmin { get; set; }

    public List<UserModel> Users { get; set; }
}