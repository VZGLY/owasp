using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class Ctf8Controller: Controller
{
    public const string _ctf1Secret = "X;]$E2jf=Gk-mRb#g+Qa,?Ku5'Uc%NB[";
    // 32 char secret
    private string Ctf1Flag = "flag{mxX9U3bjqC8BygQ7uKca2AWJNG4tnRZ6}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf8Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF8");
        _databaseConnection.GenerateCtf8Database();
    }

    [HttpGet]
    public IActionResult Index()
    {
        // if (Request.Cookies["ctf7"] == null || Request.Cookies["ctf7"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf6");
        // }
        return View();
    }

    [HttpPost]
    public IActionResult Index(UserLoginModel user)
    {
        // if (Request.Cookies["ctf7"] == null || Request.Cookies["ctf7"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf6");
        // }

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
        // header supersecureadmin is set to false
        Response.Headers.Add("supersecureadmin", "false");

        // redirect to the secure page
        return RedirectToAction("SuperSecurePage");
    }

    [CustomJwtAuthorize(Location = TokenLocation.Cookie, Secret = _ctf1Secret, DontCheckSignature = true)]
    public IActionResult SuperSecurePage()
    {
        Ctf1ViewModel viewModel = new Ctf1ViewModel();
        viewModel.Users = _databaseConnection.GetUsers();

        UserSession session = (UserSession)HttpContext.Items["UserSession"];
        viewModel.Username = session.Username;

        if (session.Roles.Contains("ROLE_ADMIN"))
        {
            viewModel.IsAdmin = true;

            if (viewModel.IsAdmin)
            {
                viewModel.Flag = Ctf1Flag;
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true, // Prevent client-side scripts from accessing the cookie
                    Secure = true,   // Use Secure attribute (only transmitted over HTTPS)
                    Expires = DateTime.UtcNow.AddDays(7) // Set expiration date
                };
                // add the CtfFlag into the cookie
                Response.Cookies.Append("ctf8", Ctf1Flag, cookieOptions);
                return View(viewModel);
            }
        }

        // remove admin from users
        viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();

        return View(viewModel);
    }
}