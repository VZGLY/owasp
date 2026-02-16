namespace supersecuremvc.Models;

public class Ctf12ViewModel
{
    public UserLoginModel LoginModel { get; set; }
    public CommandInputModel CommandModel { get; set; }
    public FileUploadModel FileUploadModel { get; set; }

    public Ctf12ViewModel()
    {
        LoginModel = new UserLoginModel();
        CommandModel = new CommandInputModel();
        FileUploadModel = new FileUploadModel();
    }
}