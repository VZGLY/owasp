using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class Ctf4Controller: Controller
{
    public const string _ctf1Secret = "FKk9Yc6s4_gEtGpCf'Qe7r#~jvbW,/!y";
    // 32 char secret
    private string Ctf1Flag = "flag{RVXhe2HafGrtcEqAymJN7P8LC9KU6xpn}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf4Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection, SecurityService securityService)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF4");
        _databaseConnection.GenerateCtf4Database();
        securityService.SecuredFileDownload = false;
    }

    [HttpGet]
    public IActionResult Index()
    {
        // if (Request.Cookies["ctf3"] == null || Request.Cookies["ctf3"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf3");
        // }
        return View();
    }

    [HttpPost]
    public IActionResult Index(UserLoginModel user)
    {
        // if (Request.Cookies["ctf3"] == null || Request.Cookies["ctf3"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf3");
        // }

        CommandModel command = new CommandModel();
        command.Username = user.Username;
        command.Password = user.Password;
        if (!ModelState.IsValid)
        {
            return View(command);
        }

        UserModel login = _databaseConnection.GetUserByUsername(user.Username);

        if(login == null || login.Password != user.Password)
        {
            ModelState.AddModelError("Username", "Invalid username or password");
            return View(command);
        }

        var token = SecurityUtils.GenerateToken(login, SecurityUtils.GetGenerateSecret(JwtSecretLocation.SecretString, _ctf1Secret));
        Response.Cookies.Append("Authorization", "Bearer " + token);

        // redirect to the secure page
        return RedirectToAction("SuperSecurePage");
    }

    [HttpPost]
    public IActionResult CommandIndex(CommandInputModel cmd)
    {
        // if (Request.Cookies["ctf3"] == null || Request.Cookies["ctf3"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf3");
        // }

        CommandModel command = new CommandModel();
        command.Command = cmd.Command;
        if (!ModelState.IsValid)
        {
            return View(command);
        }

        // executer la commande uname && echo cmd.Command
        ProcessStartInfo processStartInfo = new ProcessStartInfo
        {
            FileName = "/bin/bash",
            Arguments = $"-c \"uname && echo ' vous salue ' && echo {cmd.Command}\"",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        Process process = new Process
        {
            StartInfo = processStartInfo
        };

        process.Start();

        ViewBag.Output = process.StandardOutput.ReadToEnd();

        // return view Index with the command
        return View("Index", command);
    }

    [CustomJwtAuthorize(Location = TokenLocation.Cookie, Secret = _ctf1Secret, Roles = "ROLE_ADMIN")]
    public IActionResult SuperSecurePage()
    {
        Ctf1ViewModel viewModel = new Ctf1ViewModel();
        viewModel.Users = _databaseConnection.GetUsers();

        UserSession session = (UserSession)HttpContext.Items["UserSession"];
        viewModel.Username = session.Username;

        if (session.Roles.Contains("ROLE_ADMIN"))
        {
            viewModel.IsAdmin = true;
            viewModel.Flag = Ctf1Flag;
            // add the CtfFlag into the cookie
            Response.Cookies.Append("ctf4", Ctf1Flag);
        }
        else
        {
            // remove admin from users
            viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();
        }

        return View(viewModel);
    }
}