using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class Ctf6Controller: Controller
{
    public const string _ctf1Secret = "LyWT!dj{Q`[s@H]5&<M.N:aB;K#g7e+3";
    // 32 char secret
    private string Ctf1Flag = "flag{EpCNJjc5f3bRY8nykLuU9adPegQtWVws}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf6Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF6");
        _databaseConnection.GenerateCtf6Database();
    }

    [HttpGet]
    public IActionResult Index()
    {
        // if (Request.Cookies["ctf5"] == null || Request.Cookies["ctf5"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf5");
        // }
        return View();
    }

    [HttpPost]
    public IActionResult Index(UserLoginModel user)
    {
        // if (Request.Cookies["ctf5"] == null || Request.Cookies["ctf5"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf5");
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
        // if (Request.Cookies["ctf5"] == null || Request.Cookies["ctf5"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf5");
        // }

        CommandModel command = new CommandModel();
        command.Command = cmd.Command;
        if (!ModelState.IsValid)
        {
            return View(command);
        }

        ViewBag.Output = _databaseConnection.GetUserInfo(cmd.Command);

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
            Response.Cookies.Append("ctf6", Ctf1Flag);
        }
        else
        {
            // remove admin from users
            viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();
        }

        return View(viewModel);
    }
}