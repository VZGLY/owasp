using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class Ctf2Controller: Controller
{
    public const string _ctf1Secret = "DX4c)Yhz#9C;-f{p.Em4ZSqn/6uUP,M7d";
    // 32 char secret
    private string Ctf1Flag = "flag{NmrHnvM24pBVfhutqCsE5RKJyx3SwD7d}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf2Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF2");
        _databaseConnection.GenerateCtf2Database();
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
            // add the CtfFlag into the cookie
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true, // Prevent client-side scripts from accessing the cookie
                Secure = true,   // Use Secure attribute (only transmitted over HTTPS)
                Expires = DateTime.UtcNow.AddDays(7) // Set expiration date
            };
            // add the CtfFlag into the cookie
            Response.Cookies.Append("ctf2", Ctf1Flag, cookieOptions);
        }
        else
        {
            // remove admin from users
            viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();
        }

        return View(viewModel);
    }
}