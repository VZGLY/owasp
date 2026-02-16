using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using supersecuremvc.Models;
using supersecuremvc.Setup;

using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;

namespace supersecuremvc.Controllers;

public class Ctf1Controller : Controller
{
    public const string _ctf1Secret = "J24TD~9XK^](;d)MRW%H<`{jzY:&7wQ#";
    // 32 char secret
    private string Ctf1Flag = "flag{DkKx8p4tPwBcVgLZrmeAfCFHJdTQ2G6M}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf1Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF1");
        _databaseConnection.GenerateCtf1Database();
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Index(UserLoginModel user)
    {

        if (!ModelState.IsValid)
        {
            return View(user);
        }

        UserModel login = _databaseConnection.GetUserByUsername(user.Username);

        if(login == null || login.Password != user.Password)
        {
            ModelState.AddModelError("Username", "Invalid username or password");
            return View(user);
        }

        var token = SecurityUtils.GenerateToken(login, SecurityUtils.GetGenerateSecret(JwtSecretLocation.SecretString, _ctf1Secret));
        Response.Cookies.Append("Authorization", "Bearer " + token);

        // redirect to the secure page
        return RedirectToAction("SuperSecurePage");
    }

    [CustomJwtAuthorize(Location = TokenLocation.Cookie, Secret = _ctf1Secret)]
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
        }
        else
        {
            // remove admin from users
            viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();
        }

        return View(viewModel);
    }
}