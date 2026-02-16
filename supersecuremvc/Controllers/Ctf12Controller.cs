using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class Ctf12Controller: Controller
{
    public const string _ctf1Secret = "Hu^][&GDj}-U4n*YtB{f.75Q`p=d;yCN";
    // 32 char secret
    private string Ctf1Flag = "flag{rDSfKyGpHtEXPvQ97uaWbCncehjTw6Ax}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf12Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection, SecurityService securityService)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF12");
        _databaseConnection.GenerateCtf12Database("ctf12");
        securityService.SecuredFileDownload = true;
        securityService.SecuredMimeType = false;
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
    public IActionResult Index(Ctf12ViewModel model)
    {
        // if (Request.Cookies["ctf3"] == null || Request.Cookies["ctf3"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf3");
        // }
        if (model.LoginModel == null || model.LoginModel.Username == null || model.LoginModel.Password == null)
        {
            return View(model);
        }

        // clear errors from model (in case other form have errors
        ModelState.Clear();

        UserModel login = _databaseConnection.GetUserByUsername(model.LoginModel.Username);

        if(login == null || login.Password != model.LoginModel.Password)
        {
            ModelState.AddModelError("Username", "Invalid username or password");
            return View(model);
        }

        var token = SecurityUtils.GenerateToken(login, SecurityUtils.GetGenerateSecret(JwtSecretLocation.SecretString, _ctf1Secret));
        Response.Cookies.Append("Authorization", "Bearer " + token);

        // redirect to the secure page
        return RedirectToAction("SuperSecurePage");
    }

    [HttpPost]
    public IActionResult CommandIndex(Ctf12ViewModel command)
    {
        // if (Request.Cookies["ctf3"] == null || Request.Cookies["ctf3"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf3");
        // }

        CommandInputModel cmd = new CommandInputModel();
        cmd.Command = command.CommandModel.Command;

        if (command.CommandModel?.Command == null)
        {
            return View("Index", command);
        }

        // clear errors from model (in case other form have errors
        ModelState.Clear();

        // if the command contain ../ return an error
        if (command.CommandModel.Command.Contains("../") || command.CommandModel.Command.Contains("..") || command.CommandModel.Command.Contains("/"))
        {
            ModelState.AddModelError("CommandModel.Command", "Invalid command");
            return View("Index", command);
        }

        // executer la commande uname && echo cmd.Command
        ProcessStartInfo processStartInfo = new ProcessStartInfo
        {
            FileName = "/bin/bash",
            Arguments = $"-c \"cd Data/Pictures && uname && echo ' vous salue ' && echo {command.CommandModel.Command}\"",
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
            Response.Cookies.Append("ctf12", Ctf1Flag);
        }
        else
        {
            // remove admin from users
            viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();
        }

        return View(viewModel);
    }
}